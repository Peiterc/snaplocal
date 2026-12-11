using System.Drawing.Drawing2D;

namespace SnapLocal;

/// <summary>O que um clique escolhe na tela congelada.</summary>
enum CaptureMode
{
    /// <summary>Arrastar um retângulo — o jeito de sempre.</summary>
    Area,

    /// <summary>Clicar numa janela, que vem inteira. Arrastar ainda funciona.</summary>
    Window,

    /// <summary>Clicar num monitor, que vem inteiro.</summary>
    Screen
}

/// <summary>
/// A seleção de área: uma janela sem bordas, por cima de tudo, mostrando a
/// tela já congelada. A pessoa arrasta sobre a imagem parada, então nada se
/// mexe embaixo do mouse enquanto ela escolhe — que é o motivo de capturar
/// primeiro e só depois mostrar a seleção.
///
/// Nos modos Janela e Tela, o que está sob o ponteiro aparece destacado e um
/// clique o escolhe. Os limites das janelas foram lidos no mesmo instante em
/// que a tela foi congelada, então o destaque corresponde à imagem, não ao que
/// estiver se mexendo por trás.
/// </summary>
sealed class SelectionOverlay : Form
{
    // Abaixo disto um arraste é só a mão tremendo no clique.
    private const int DragThreshold = 5;

    private readonly Bitmap frozen;
    private readonly Rectangle desktop;
    private readonly CaptureMode mode;
    private readonly List<Rectangle> targets;
    private Point origin;
    private Point current;
    private bool dragging;
    private Rectangle hover = Rectangle.Empty;
    private CrossCursor? cross;

    /// <summary>A área escolhida, em coordenadas da imagem congelada.</summary>
    public Rectangle Selection { get; private set; } = Rectangle.Empty;

    /// <summary>
    /// Seleção já pronta, usada só para gerar as imagens da loja: sem ela, a
    /// foto do overlay teria que ser tirada com alguém arrastando o mouse no
    /// instante exato.
    /// </summary>
    public SelectionOverlay(Bitmap screenshot, Rectangle screenBounds, Rectangle? preset = null,
                            CaptureMode mode = CaptureMode.Area, IEnumerable<Rectangle>? windows = null)
    {
        frozen = screenshot;
        desktop = screenBounds;
        this.mode = mode;
        if (preset is { } area) Selection = area;

        // Tudo em coordenadas da imagem: a janela cobre a área de trabalho
        // inteira em pixels reais, então basta descontar a origem dela.
        IEnumerable<Rectangle> inScreen = mode switch
        {
            CaptureMode.Window => windows ?? Enumerable.Empty<Rectangle>(),
            CaptureMode.Screen => System.Windows.Forms.Screen.AllScreens.Select(s => s.Bounds),
            _ => Enumerable.Empty<Rectangle>()
        };
        var image = new Rectangle(Point.Empty, screenBounds.Size);
        targets = inScreen
            .Select(r => Rectangle.Intersect(image, r with { X = r.X - desktop.X, Y = r.Y - desktop.Y }))
            .Where(r => r.Width > 0 && r.Height > 0)
            .ToList();

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        Bounds = screenBounds;

        // O app é PerMonitorV2, e com monitores de escalas diferentes o
        // WinForms redimensiona a janela sozinho ao atravessar a fronteira
        // entre eles. Numa janela que cobre a área de trabalho inteira isso
        // esticaria a imagem congelada e a seleção deixaria de cair onde o
        // ponteiro está. Esta janela não é escalada: ela é um espelho da tela,
        // em pixels de verdade.
        AutoScaleMode = AutoScaleMode.None;
        TopMost = true;
        ShowInTaskbar = false;
        Cursor = Cursors.Cross;
        DoubleBuffered = true;
        KeyPreview = true;
        BackColor = Color.Black;
    }

    /// <summary>
    /// Reafirma os limites depois de a janela aparecer: ao ser mostrada sobre
    /// monitores de escalas diferentes, o Windows pede um redimensionamento, e
    /// sem isto a janela encolheria para a escala de um dos dois.
    /// </summary>
    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (Bounds != desktop) Bounds = desktop;

        // Só agora o DeviceDpi é o do monitor onde a janela ficou.
        cross = new CrossCursor(DeviceDpi);
        if (cross.Cursor is { } cursor) Cursor = cursor;

        // O destaque tem que aparecer antes do primeiro movimento do mouse:
        // quem clicou em "Janela" com o ponteiro já sobre a janela certa não
        // deveria precisar mexê-lo para ver o que vai sair.
        UpdateHover(PointToClient(Cursor.Position));
    }

    protected override void Dispose(bool disposing)
    {
        // A janela primeiro: o cursor não pode sumir enquanto ela o usa.
        base.Dispose(disposing);
        if (disposing) cross?.Dispose();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.InterpolationMode = InterpolationMode.NearestNeighbor;
        g.PixelOffsetMode = PixelOffsetMode.Half;
        g.DrawImage(frozen, new Rectangle(0, 0, ClientSize.Width, ClientSize.Height));

        // Escurece tudo, menos o que está selecionado: é o que faz a área
        // escolhida saltar aos olhos.
        using var shade = new SolidBrush(Color.FromArgb(120, 0, 0, 0));
        Rectangle area = Normalized();
        bool target = area.IsEmpty && !hover.IsEmpty;
        if (target) area = hover;

        if (area.Width > 0 && area.Height > 0)
        {
            using var outside = new Region(ClientRectangle);
            outside.Exclude(area);
            g.FillRegion(shade, outside);

            // Uma janela ou um monitor destacado ganha borda mais grossa que o
            // retângulo arrastado: é um alvo a confirmar com o clique, não uma
            // área já desenhada.
            float width = target ? 3f : 1.5f;
            using var border = new Pen(Color.FromArgb(230, 37, 99, 235), width) { Alignment = PenAlignment.Inset };
            g.DrawRectangle(border, area);
            DrawSizeTag(g, area);
            if (target) DrawHint(g, atTop: true);
        }
        else
        {
            g.FillRectangle(shade, ClientRectangle);
            DrawHint(g, atTop: false);
        }
    }

    private string HintText()
    {
        string action = Strings.Get(mode switch
        {
            CaptureMode.Window => "hint_window",
            CaptureMode.Screen => "hint_screen",
            _ => "hint_area"
        });
        return $"{action}    ·    {Strings.Get("hint_cancel")}";
    }

    /// <summary>
    /// A instrução. Sem alvo, no meio da tela onde está o ponteiro; com um
    /// alvo destacado, no alto dessa tela, para não cobrir o que vai ser
    /// capturado.
    /// </summary>
    private void DrawHint(Graphics g, bool atTop)
    {
        string hint = HintText();
        using var font = new Font(SystemFonts.MessageBoxFont!.FontFamily, 12f);
        SizeF size = g.MeasureString(hint, font);

        Rectangle screen = System.Windows.Forms.Screen.FromPoint(Cursor.Position).Bounds;
        screen.Offset(-desktop.X, -desktop.Y);
        float y = atTop ? screen.Top + 24 : screen.Top + screen.Height / 2f - size.Height / 2 - 8;
        var box = new RectangleF(
            screen.Left + (screen.Width - size.Width) / 2 - 14, y,
            size.Width + 28, size.Height + 16);

        using var background = new SolidBrush(Color.FromArgb(200, 17, 24, 39));
        g.FillRectangle(background, box);
        g.DrawString(hint, font, Brushes.White, box.X + 14, box.Y + 8);
    }

    private void DrawSizeTag(Graphics g, Rectangle area)
    {
        string label = $"{area.Width} × {area.Height}";
        using var font = new Font(SystemFonts.MessageBoxFont!.FontFamily, 9f);
        SizeF size = g.MeasureString(label, font);

        // Acima da seleção, ou dentro dela quando não há espaço em cima.
        float y = area.Top - size.Height - 6;
        if (y < 2) y = area.Top + 4;

        var box = new RectangleF(area.Left, y, size.Width + 10, size.Height + 4);
        using var background = new SolidBrush(Color.FromArgb(220, 17, 24, 39));
        g.FillRectangle(background, box);
        g.DrawString(label, font, Brushes.White, box.X + 5, box.Y + 2);
    }

    /// <summary>
    /// A área entre onde o arraste começou e onde o ponteiro está. Fora do
    /// arraste vale o que já foi escolhido — e nada, antes do primeiro
    /// arraste, senão apareceria um retângulo fantasma do canto da tela até o
    /// ponteiro. Um arraste curto demais também não conta: nos modos de clique
    /// ele é só o clique, e o destaque do alvo continua valendo.
    /// </summary>
    private Rectangle Normalized() => dragging
        ? (Dragged ? Between(origin, current) : Rectangle.Empty)
        : Selection;

    private bool Dragged =>
        Math.Abs(current.X - origin.X) > DragThreshold || Math.Abs(current.Y - origin.Y) > DragThreshold;

    private static Rectangle Between(Point a, Point b) => Rectangle.FromLTRB(
        Math.Min(a.X, b.X), Math.Min(a.Y, b.Y),
        Math.Max(a.X, b.X), Math.Max(a.Y, b.Y));

    /// <summary>
    /// O alvo sob o ponteiro: a janela mais à frente que o contém (a lista já
    /// vem da frente para trás) ou o monitor.
    /// </summary>
    private void UpdateHover(Point point)
    {
        if (mode == CaptureMode.Area) return;
        Rectangle found = targets.FirstOrDefault(r => r.Contains(point));
        if (found == hover) return;
        hover = found;
        Invalidate();
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        dragging = true;
        origin = current = e.Location;
        Selection = Rectangle.Empty;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (!dragging)
        {
            UpdateHover(e.Location);
            return;
        }
        current = e.Location;
        Invalidate();
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left || !dragging) return;

        // A área tem que ser lida antes de encerrar o arraste: fora dele,
        // Normalized() devolve a seleção guardada, que ainda está vazia. Era
        // isto que fazia toda seleção terminar em cancelamento.
        current = e.Location;
        Rectangle area = Normalized();
        dragging = false;

        // Um clique sem arrastar escolhe o alvo destacado, nos modos que têm
        // alvo. No modo Área, não é uma seleção de 1 pixel, é desistência.
        if (area.IsEmpty && mode != CaptureMode.Area) area = hover;

        if (area.Width < 8 || area.Height < 8)
        {
            Selection = Rectangle.Empty;
            DialogResult = DialogResult.Cancel;
        }
        else
        {
            Selection = area;
            DialogResult = DialogResult.OK;
        }
        Close();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            Selection = Rectangle.Empty;
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}

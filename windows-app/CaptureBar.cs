using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;
using System.Text.Json.Nodes;
using Microsoft.Win32;

namespace SnapLocal;

/// <summary>
/// A barra de captura, no jeito da Ferramenta de Captura do Windows: uma
/// janela pequena com um botão por modo. Existe para quem não alcança a
/// bandeja — ela só aparece na barra de tarefas do monitor principal — nem o
/// atalho de teclado, que o cliente de Área de Trabalho Remota em tela cheia
/// manda para o computador remoto. A barra fica num canto do outro monitor, o
/// dia todo, e um clique começa a captura.
///
/// Janela nativa e não uma página: abre na hora e não carrega os ~190 MB de
/// um WebView2. Fechar a barra não encerra o app, que continua na bandeja.
/// </summary>
sealed class CaptureBar : Form
{
    public event Action<CaptureMode>? CaptureRequested;
    public event Action? PasteRequested;
    public event Action? OptionsRequested;

    /// <summary>Os atrasos oferecidos, em segundos. Zero é captura imediata.</summary>
    public static readonly int[] Delays = { 0, 3, 5, 10 };

    // Os glifos da fonte de ícones do próprio Windows: Segoe Fluent Icons no
    // 11, Segoe MDL2 Assets no 10, com os mesmos códigos para estes.
    private const char GlyphArea = '';
    private const char GlyphWindow = '';
    private const char GlyphScreen = '';
    private const char GlyphDelay = '';
    private const char GlyphPaste = '';
    private const char GlyphOptions = '';
    private const char GlyphPin = '';
    private const char GlyphPinned = '';

    private readonly Palette colors = Palette.Current();
    private readonly ToolTip tips = new() { ShowAlways = true };
    private readonly FlowLayoutPanel row;
    private readonly Button area, window, screen, delay, paste, options;
    private readonly CheckBox pin;
    private readonly ContextMenuStrip delayMenu;

    public int DelaySeconds { get; private set; }

    public CaptureBar()
    {
        Text = "SnapLocal";
        Icon = AppAssets.Icon();
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        MinimizeBox = true;
        ShowInTaskbar = true;
        StartPosition = FormStartPosition.Manual;
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScaleDimensions = new SizeF(96f, 96f);
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Font = SystemFonts.MessageBoxFont ?? Font;
        BackColor = colors.Back;
        ForeColor = colors.Text;

        row = new FlowLayoutPanel
        {
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            WrapContents = false,
            Padding = new Padding(6),
            Margin = Padding.Empty,
            BackColor = colors.Back
        };

        area = Big(GlyphArea, "bar_area", "hint_area", () => CaptureRequested?.Invoke(CaptureMode.Area));
        window = Big(GlyphWindow, "bar_window", "hint_window", () => CaptureRequested?.Invoke(CaptureMode.Window));
        screen = Big(GlyphScreen, "bar_screen", "hint_screen", () => CaptureRequested?.Invoke(CaptureMode.Screen));

        delayMenu = BuildDelayMenu();
        delay = Big(GlyphDelay, "", "bar_delay", () =>
            delayMenu.Show(delay!, new Point(0, delay!.Height)));

        paste = Small(GlyphPaste, "mode_paste", () => PasteRequested?.Invoke());
        options = Small(GlyphOptions, "options_title", () => OptionsRequested?.Invoke());

        pin = new CheckBox
        {
            Appearance = Appearance.Button,
            FlatStyle = FlatStyle.Flat,
            AutoSize = false,
            Margin = new Padding(2),
            Size = new Size(36, 36),
            Font = IconFont(12f),
            TextAlign = ContentAlignment.MiddleCenter,
            UseMnemonic = false
        };
        Style(pin.FlatAppearance);
        pin.FlatAppearance.CheckedBackColor = colors.Accent;
        tips.SetToolTip(pin, Strings.Get("bar_pin"));
        pin.CheckedChanged += (_, _) =>
        {
            TopMost = pin.Checked;
            pin.Text = (pin.Checked ? GlyphPinned : GlyphPin).ToString();
            pin.ForeColor = pin.Checked ? Color.White : colors.Text;
            Settings.Merge(new JsonObject { ["barTopMost"] = pin.Checked });
        };

        row.Controls.AddRange(new Control[] { area, window, screen, Separator(), delay, Separator(), paste, options, pin });
        Controls.Add(row);

        JsonObject saved = Settings.All();
        int savedDelay = saved["barDelay"]?.GetValue<int>() ?? 0;
        SetDelay(Delays.Contains(savedDelay) ? savedDelay : 0, persist: false);
        pin.Checked = saved["barTopMost"]?.GetValue<bool>() ?? false;
        pin.Text = (pin.Checked ? GlyphPinned : GlyphPin).ToString();
        pin.ForeColor = pin.Checked ? Color.White : colors.Text;

        // Arrastar a barra para outro lugar é escolher onde ela mora.
        ResizeEnd += (_, _) => SavePosition();
    }

    /* ---------------- posição ---------------- */

    /// <summary>
    /// Onde a barra estava da última vez, se ainda couber num monitor; senão,
    /// no alto e ao centro do monitor onde está o ponteiro — quem clicou no
    /// ícone do segundo monitor quer a barra no segundo monitor.
    /// </summary>
    private void PlaceOnScreen()
    {
        JsonObject saved = Settings.All();
        if (saved["barX"] is JsonNode x && saved["barY"] is JsonNode y)
        {
            var spot = new Rectangle(x.GetValue<int>(), y.GetValue<int>(), Width, Height);
            // Inteira dentro de uma área de trabalho útil: um monitor
            // desconectado desde a última vez não pode esconder a barra.
            if (System.Windows.Forms.Screen.AllScreens.Any(s => s.WorkingArea.Contains(spot)))
            {
                Location = spot.Location;
                return;
            }
        }

        Rectangle work = System.Windows.Forms.Screen.FromPoint(Cursor.Position).WorkingArea;
        Location = new Point(work.Left + (work.Width - Width) / 2, work.Top + LogicalToDeviceUnits(16));
    }

    private void SavePosition()
    {
        if (WindowState != FormWindowState.Normal) return;
        Settings.Merge(new JsonObject { ["barX"] = Left, ["barY"] = Top });
    }

    /// <summary>Um aviso curto na própria barra, embaixo do botão de colar.</summary>
    public void Notify(string message) =>
        tips.Show(message, paste, 0, paste.Height + LogicalToDeviceUnits(4), 5000);

    /// <summary>Mostra e traz para a frente, desfazendo uma minimização.</summary>
    public void Present()
    {
        if (!Visible) Show();
        if (WindowState == FormWindowState.Minimized) WindowState = FormWindowState.Normal;
        Activate();
        BringToFront();
    }

    /// <summary>
    /// A posição é decidida aqui, e não ao criar a barra: só agora o Windows
    /// já ajustou o tamanho dela à escala do monitor, e é com esse tamanho que
    /// se calcula o centro e se confere se ela cabe.
    /// </summary>
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        PlaceOnScreen();
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Settings.Merge(new JsonObject { ["barOpen"] = true });
    }

    /// <summary>
    /// A barra some durante a captura, e o aviso de colar some junto: o balão
    /// é outra janela e, sem isto, sairia no print.
    /// </summary>
    protected override void OnVisibleChanged(EventArgs e)
    {
        base.OnVisibleChanged(e);
        if (!Visible) tips.Hide(paste);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        Log.Write($"barra: fechando ({e.CloseReason})");
        SavePosition();
        // Quem fecha a barra diz que não a quer na próxima vez. Desligar o
        // Windows com ela aberta é o contrário: ela volta no próximo início.
        // A regra vai pela exceção, e não por UserClosing: um fechamento vindo
        // de fora (o "Fechar janela" de algumas barras de tarefas) chega como
        // CloseReason.None, e também é a pessoa fechando.
        if (e.CloseReason is not (CloseReason.WindowsShutDown or CloseReason.TaskManagerClosing
                                  or CloseReason.ApplicationExitCall))
            Settings.Merge(new JsonObject { ["barOpen"] = false });
        base.OnFormClosing(e);
    }

    /* ---------------- atraso ---------------- */

    private ContextMenuStrip BuildDelayMenu()
    {
        var menu = new ContextMenuStrip { Renderer = new ToolStripProfessionalRenderer(new MenuColors(colors)) };
        foreach (int seconds in Delays)
        {
            int value = seconds;
            var item = new ToolStripMenuItem(DelayLabel(seconds), null, (_, _) => SetDelay(value))
            {
                Tag = seconds,
                ForeColor = colors.Text
            };
            menu.Items.Add(item);
        }
        return menu;
    }

    private static string DelayLabel(int seconds) =>
        seconds == 0 ? Strings.Get("bar_delay_none") : $"{seconds} s";

    private void SetDelay(int seconds, bool persist = true)
    {
        DelaySeconds = seconds;
        delay.Text = " " + DelayLabel(seconds);
        foreach (ToolStripMenuItem item in delayMenu.Items)
            item.Checked = (int)item.Tag! == seconds;
        if (persist) Settings.Merge(new JsonObject { ["barDelay"] = seconds });
    }

    /* ---------------- controles ---------------- */

    private Button Big(char glyph, string label, string tip, Action click)
    {
        var button = new Button
        {
            Text = label.Length > 0 ? " " + Strings.Get(label) : "",
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(0, 36),
            Padding = new Padding(6, 0, 8, 0),
            Margin = new Padding(2),
            FlatStyle = FlatStyle.Flat,
            TextImageRelation = TextImageRelation.ImageBeforeText,
            ImageAlign = ContentAlignment.MiddleLeft,
            TextAlign = ContentAlignment.MiddleLeft,
            ForeColor = colors.Text,
            UseMnemonic = false,
            Tag = glyph
        };
        Style(button.FlatAppearance);
        button.Image = GlyphImage(glyph, 18);
        tips.SetToolTip(button, Strings.Get(tip));
        button.Click += (_, _) => click();
        return button;
    }

    private Button Small(char glyph, string tip, Action click)
    {
        var button = new Button
        {
            Text = glyph.ToString(),
            Font = IconFont(12f),
            AutoSize = false,
            Size = new Size(36, 36),
            Margin = new Padding(2),
            FlatStyle = FlatStyle.Flat,
            ForeColor = colors.Text,
            UseMnemonic = false
        };
        Style(button.FlatAppearance);
        tips.SetToolTip(button, Strings.Get(tip));
        button.Click += (_, _) => click();
        return button;
    }

    private Control Separator() => new Panel
    {
        Width = 1,
        Height = 24,
        Margin = new Padding(5, 8, 5, 8),
        BackColor = colors.Border
    };

    private void Style(FlatButtonAppearance look)
    {
        look.BorderSize = 0;
        look.MouseOverBackColor = colors.Hover;
        look.MouseDownBackColor = colors.Pressed;
    }

    private static Font IconFont(float size)
    {
        foreach (string family in new[] { "Segoe Fluent Icons", "Segoe MDL2 Assets" })
        {
            using var probe = new Font(family, size);
            if (probe.Name == family) return new Font(family, size);
        }
        return new Font(FontFamily.GenericSansSerif, size);
    }

    /// <summary>
    /// O glifo como imagem, no tamanho certo para o DPI do monitor: o botão
    /// precisa de imagem e texto em fontes diferentes, e um Button só tem uma.
    /// </summary>
    private Bitmap GlyphImage(char glyph, int logicalSize)
    {
        int size = LogicalToDeviceUnits(logicalSize);
        var image = new Bitmap(size, size);
        using Graphics g = Graphics.FromImage(image);
        g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using Font font = IconFont(size * 0.62f);
        using var brush = new SolidBrush(colors.Text);
        using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        g.DrawString(glyph.ToString(), font, brush, new RectangleF(0, 0, size, size), format);
        return image;
    }

    /// <summary>Ao mudar de monitor com escala diferente, os ícones são redesenhados.</summary>
    protected override void OnDpiChanged(DpiChangedEventArgs e)
    {
        base.OnDpiChanged(e);
        foreach (Button button in new[] { area, window, screen, delay })
        {
            Image? old = button.Image;
            button.Image = GlyphImage((char)button.Tag!, 18);
            old?.Dispose();
        }
    }

    /* ---------------- tema ---------------- */

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hWnd, int attribute, ref int value, int size);

    private const int DWMWA_USE_IMMERSIVE_DARK_MODE = 20;

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        // A barra de título acompanha o tema do Windows; sem isto ela sairia
        // branca sobre uma barra escura.
        int dark = colors.Dark ? 1 : 0;
        DwmSetWindowAttribute(Handle, DWMWA_USE_IMMERSIVE_DARK_MODE, ref dark, sizeof(int));
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            tips.Dispose();
            delayMenu.Dispose();
            foreach (Button button in new[] { area, window, screen, delay })
                button.Image?.Dispose();
        }
        base.Dispose(disposing);
    }

    /// <summary>As cores claras ou escuras, conforme o tema de apps do Windows.</summary>
    private sealed record Palette(bool Dark, Color Back, Color Text, Color Hover, Color Pressed, Color Border, Color Accent)
    {
        public static Palette Current()
        {
            object? light = Registry.CurrentUser
                .OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize")
                ?.GetValue("AppsUseLightTheme");
            bool dark = light is int value && value == 0;
            Color accent = Color.FromArgb(37, 99, 235);
            return dark
                ? new Palette(true, Color.FromArgb(32, 32, 32), Color.FromArgb(240, 240, 240),
                              Color.FromArgb(55, 55, 55), Color.FromArgb(70, 70, 70), Color.FromArgb(70, 70, 70), accent)
                : new Palette(false, Color.FromArgb(243, 243, 243), Color.FromArgb(26, 26, 26),
                              Color.FromArgb(229, 229, 229), Color.FromArgb(214, 214, 214), Color.FromArgb(208, 208, 208), accent);
        }
    }

    /// <summary>O menu de atraso nas mesmas cores da barra.</summary>
    private sealed class MenuColors : ProfessionalColorTable
    {
        private readonly Palette palette;
        public MenuColors(Palette palette) => this.palette = palette;
        public override Color ToolStripDropDownBackground => palette.Back;
        public override Color ImageMarginGradientBegin => palette.Back;
        public override Color ImageMarginGradientMiddle => palette.Back;
        public override Color ImageMarginGradientEnd => palette.Back;
        public override Color MenuBorder => palette.Border;
        public override Color MenuItemBorder => palette.Hover;
        public override Color MenuItemSelected => palette.Hover;
        public override Color CheckBackground => palette.Hover;
        public override Color CheckSelectedBackground => palette.Pressed;
        public override Color CheckPressedBackground => palette.Pressed;
    }
}

using System.Text.Json.Nodes;

namespace SnapLocal;

/// <summary>
/// O app vive na bandeja: não tem janela principal, só o ícone, o atalho
/// global, a barra de captura (quando aberta) e as janelas que forem abrindo.
/// </summary>
sealed class TrayContext : ApplicationContext
{
    private readonly NotifyIcon tray;
    private readonly HotkeyWindow hotkey = new();
    private OptionsWindow? options;
    private CaptureBar? bar;

    /// <param name="showBar">
    /// Abrir a barra já na partida: sempre que alguém clicou no ícone, e no
    /// início com o Windows só se ela estava aberta quando o Windows desligou.
    /// </param>
    public TrayContext(bool showBar = false)
    {
        hotkey.Pressed += (_, _) => _ = CaptureAsync(CaptureMode.Area);

        tray = new NotifyIcon
        {
            Icon = AppAssets.Icon(),
            Text = "SnapLocal",
            Visible = true
        };
        // Clique simples captura, como fazia o Lightshot: é o que a pessoa
        // tenta primeiro. O botão direito abre o menu.
        tray.MouseUp += (_, e) =>
        {
            if (e.Button == MouseButtons.Left) _ = CaptureAsync(CaptureMode.Area);
        };

        BuildMenu();

        // Trocar o idioma nas Opções tem que trocar o menu junto, senão fica
        // metade do app num idioma e metade no outro.
        AppSettings.ApplyHotkeyMode = mode => { BuildMenu(); return ApplyHotkey(mode); };

        coolDown.Tick += (_, _) => Cool();

        bool usePrintScreen = Settings.All()["usePrintScreen"]?.GetValue<bool>() ?? false;
        ApplyHotkey(usePrintScreen);

        if (showBar) ShowBar();
    }

    /// <summary>
    /// Abre a barra de captura, ou traz para a frente a que já está aberta.
    /// É o que acontece quando alguém clica no ícone do SnapLocal com o app já
    /// rodando: o segundo processo avisa este e sai.
    /// </summary>
    public void ShowBar()
    {
        if (bar is null or { IsDisposed: true })
        {
            var created = new CaptureBar();
            created.CaptureRequested += mode => _ = CaptureAsync(mode, delaySeconds: created.DelaySeconds);
            created.PasteRequested += EditFromClipboard;
            created.OptionsRequested += ShowOptions;
            created.FormClosed += (_, _) => bar = null;
            bar = created;
        }
        bar.Present();
    }

    private void BuildMenu()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add(Strings.Get("tray_bar"), null, (_, _) => ShowBar());
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(Strings.Get("ctx_area"), null, (_, _) => _ = CaptureAsync(CaptureMode.Area));
        menu.Items.Add(Strings.Get("tray_screen"), null, (_, _) => _ = CaptureAsync(CaptureMode.Area, wholeScreen: true));

        // Ativo só com imagem copiada: um item que existe sempre, mas cinza
        // quando não há o que colar, ensina que o recurso existe sem prometer
        // o que não pode cumprir.
        var colar = new ToolStripMenuItem(Strings.Get("tray_clipboard"), null, (_, _) => EditFromClipboard());
        menu.Items.Add(colar);
        menu.Opening += (_, _) => colar.Enabled = Clipboard.ContainsImage();

        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(Strings.Get("options_title"), null, (_, _) => ShowOptions());
        menu.Items.Add(Strings.Get("tray_exit"), null, (_, _) => ExitThread());

        tray.ContextMenuStrip?.Dispose();
        tray.ContextMenuStrip = menu;
    }

    /// <summary>
    /// Registra o atalho e avisa se não conseguiu. Falha silenciosa aqui seria
    /// o pior dos mundos: a pessoa aperta, nada acontece, e conclui que o app
    /// está quebrado.
    /// </summary>
    private bool ApplyHotkey(bool usePrintScreen)
    {
        if (hotkey.Register(usePrintScreen)) return true;

        Log.Write($"atalho recusado (printScreen={usePrintScreen})");
        tray.ShowBalloonTip(
            8000,
            "SnapLocal",
            Strings.Get(usePrintScreen ? "opt_printscreen_busy" : "tray_hotkey_busy"),
            ToolTipIcon.Warning);

        // Sem a tecla pedida, volta para a combinação que costuma estar livre:
        // ficar sem atalho nenhum seria pior do que ficar com o padrão.
        if (usePrintScreen) hotkey.Register(false);
        return false;
    }

    private void ShowOptions()
    {
        if (options is { IsDisposed: false })
        {
            options.Activate();
            return;
        }
        options = new OptionsWindow();
        options.FormClosed += (_, _) => options = null;
        options.Show();
        options.Activate();
    }

    // Um clique duplo no ícone chega como dois cliques simples, e sem isto
    // abriria dois editores.
    private DateTime lastCapture = DateTime.MinValue;

    // A janela que já está subindo o WebView2. Sobrevive a uma desistência:
    // quem apertou Esc costuma tentar de novo em seguida, e o trabalho já
    // estaria feito.
    private EditorWindow? warming;

    // Um editor pronto custa por volta de 190 MB, medido. Vale a pena
    // enquanto a pessoa está usando o app — a captura seguinte abre em
    // milissegundos —, e não vale nada num programa parado na bandeja desde
    // ontem. Por isso a janela quente se desfaz sozinha depois de um tempo sem
    // uso, e é refeita na próxima captura.
    // SNAPLOCAL_KEEP_WARM_SECONDS encurta a espera: sem isso, conferir o
    // descarte custaria cinco minutos parado a cada tentativa.
    private static int KeepWarmMs =>
        int.TryParse(Environment.GetEnvironmentVariable("SNAPLOCAL_KEEP_WARM_SECONDS"), out int seconds)
            ? seconds * 1000
            : 5 * 60 * 1000;

    private readonly System.Windows.Forms.Timer coolDown = new() { Interval = KeepWarmMs };

    // Uma captura por vez: um clique na barra durante a contagem do atraso
    // não pode começar outra por cima.
    private bool capturing;

    /// <param name="mode">O que o clique escolhe na tela congelada.</param>
    /// <param name="wholeScreen">
    /// O item "Esta tela" da bandeja: o monitor sob o ponteiro, sem seleção.
    /// </param>
    /// <param name="delaySeconds">O atraso escolhido na barra.</param>
    private async Task CaptureAsync(CaptureMode mode, bool wholeScreen = false, int delaySeconds = 0)
    {
        if (capturing) return;
        if (DateTime.Now - lastCapture < TimeSpan.FromMilliseconds(600)) return;
        capturing = true;

        // A barra nunca sai no print: some antes de a tela ser congelada, seja
        // qual for o caminho da captura, e volta depois da seleção.
        bool barWasShown = bar is { IsDisposed: false, Visible: true }
                           && bar.WindowState != FormWindowState.Minimized;
        Point barCenter = bar is { IsDisposed: false }
            ? new Point(bar.Left + bar.Width / 2, bar.Top + bar.Height / 2)
            : Cursor.Position;
        try
        {
            if (barWasShown)
            {
                bar!.Hide();
                // O Windows anima o sumiço da janela; sem esperar, ela sai
                // pela metade na imagem.
                await Task.Delay(250);
            }

            // O navegador embutido leva segundos para existir, e esses
            // segundos são exatamente os que a pessoa gasta escolhendo a área
            // (ou esperando o atraso). Subir os dois ao mesmo tempo é de graça.
            Warm();

            if (delaySeconds > 0)
            {
                if (!await Countdown.RunAsync(delaySeconds, barCenter))
                {
                    Log.Write("captura com atraso cancelada");
                    return;
                }
                await Task.Delay(150);
            }

            lastCapture = DateTime.Now;

            // A seleção cobre todos os monitores, para a área escolhida poder
            // estar em qualquer um deles ou atravessar os dois. "Esta tela"
            // continua sendo a tela onde está o ponteiro: uma imagem de
            // 3840x1080 com dois monitores colados raramente é o que alguém
            // quer ao pedir "a tela".
            Rectangle bounds = wholeScreen ? ScreenCapture.CurrentBounds() : ScreenCapture.AllScreens();

            // As janelas são lidas no mesmo instante do congelamento, para o
            // destaque bater com a imagem e não com o que se mexeu depois.
            List<Rectangle>? windows = mode == CaptureMode.Window ? WindowList.Visible() : null;
            using Bitmap shot = ScreenCapture.Capture(bounds);
            Log.Write($"captura {shot.Width}x{shot.Height} de {bounds}, modo {mode}, atraso {delaySeconds}s"
                      + (windows is null ? "" : $", {windows.Count} janelas"));

            Bitmap? chosen = wholeScreen ? shot : Choose(shot, bounds, mode, windows);
            if (barWasShown) Restore();
            if (chosen is null)
            {
                Log.Write("selecao cancelada");
                return;
            }

            string dataUrl = ScreenCapture.ToDataUrl(chosen);
            Log.Write($"recorte {chosen.Width}x{chosen.Height}, dataUrl {dataUrl.Length} chars");
            if (!ReferenceEquals(chosen, shot)) chosen.Dispose();

            Open(dataUrl);
        }
        finally
        {
            capturing = false;
            if (barWasShown) Restore();
        }
    }

    /// <summary>A barra de volta, sem roubar o foco do editor que vem logo depois.</summary>
    private void Restore()
    {
        if (bar is { IsDisposed: false, Visible: false }) bar.Show();
    }

    /// <summary>
    /// O "Colar imagem" do app: a imagem que já está na área de transferência —
    /// um recorte da Ferramenta de Captura, por exemplo — direto no editor.
    /// </summary>
    private void EditFromClipboard()
    {
        using Bitmap? imagem = ScreenCapture.FromClipboard();
        if (imagem is null)
        {
            // Pela bandeja o item fica cinza sem imagem, e isto só acontece se a
            // área de transferência mudou entre abrir o menu e clicar. Pela
            // barra o botão está sempre ativo, e o aviso aparece nela mesma:
            // um balão no canto do monitor principal passaria despercebido por
            // quem está no outro.
            string message = Strings.Get("err_no_clipboard_image");
            if (bar is { IsDisposed: false, Visible: true }) bar.Notify(message);
            else tray.ShowBalloonTip(5000, "SnapLocal", message, ToolTipIcon.Info);
            return;
        }
        Log.Write($"area de transferencia {imagem.Width}x{imagem.Height}");
        Warm();
        Open(ScreenCapture.ToDataUrl(imagem), Strings.Get("editor_clipboard_title"));
    }

    /// <summary>Entrega a imagem à janela quente e deixa outra aquecendo.</summary>
    private void Open(string dataUrl, string title = "")
    {
        EditorWindow editor = warming!;
        warming = null;
        coolDown.Stop();

        // Quando esta janela fechar, deixa outra pronta: a captura seguinte
        // costuma vir logo depois, e aí ela abre instantaneamente.
        editor.FormClosed += (_, _) => { Warm(); coolDown.Start(); };
        _ = editor.OpenAsync(dataUrl, title);
    }

    private void Warm()
    {
        if (warming is null or { IsDisposed: true }) warming = EditorWindow.StartWarm();
    }

    private void Cool()
    {
        coolDown.Stop();
        if (warming is null or { IsDisposed: true }) return;
        Log.Write("janela quente descartada por falta de uso");
        warming.Dispose();
        warming = null;
    }

    /// <summary>
    /// Mostra a seleção sobre a tela congelada e devolve o recorte, ou null se
    /// a pessoa apertou Esc ou só clicou sem arrastar.
    /// </summary>
    private static Bitmap? Choose(Bitmap shot, Rectangle bounds, CaptureMode mode, List<Rectangle>? windows)
    {
        using var overlay = new SelectionOverlay(shot, bounds, mode: mode, windows: windows);
        DialogResult answer = overlay.ShowDialog();
        Log.Write($"selecao: {answer}, area {overlay.Selection}");
        if (answer != DialogResult.OK) return null;

        try
        {
            return shot.Clone(overlay.Selection, shot.PixelFormat);
        }
        catch (Exception error)
        {
            // Clone com retângulo fora da imagem estoura aqui, e o GDI+ chama
            // isso de falta de memória, o que confunde quem lê o erro.
            Log.Write($"recorte falhou em {overlay.Selection}: {error.GetType().Name} {error.Message}");
            return null;
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            tray.Visible = false;   // sem isto o ícone fica fantasma na bandeja
            tray.Dispose();
            hotkey.Dispose();
            coolDown.Dispose();
            bar?.Dispose();
            warming?.Dispose();
        }
        base.Dispose(disposing);
    }
}

using System.Drawing.Imaging;
using System.Linq;

namespace SnapLocal;

static class Program
{
    [STAThread]
    static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        // Modo de conferência, sem interface: captura a tela, grava o PNG e
        // sai. Existe para a captura poder ser verificada sem alguém no
        // teclado — inclusive por quem estiver construindo o projeto.
        if (args.Length >= 2 && args[0] == "--selftest")
        {
            using var shot = ScreenCapture.CaptureCurrentScreen();
            shot.Save(args[1], ImageFormat.Png);
            return;
        }

        // Abre o editor direto com um PNG do disco, sem passar pelo atalho.
        // É o que torna a Fase 1 verificável de fora: quem estiver construindo
        // o projeto consegue ver o editor carregar sem ter as mãos no teclado.
        if (args.Length >= 2 && args[0] == "--open-editor")
        {
            using var image = new Bitmap(args[1]);
            Application.Run(Abrir(ScreenCapture.ToDataUrl(image), saveAndExit: false));
            return;
        }

        // Mesma coisa, mas clicando em Salvar sozinho: confere a ponte inteira,
        // do botão da página até o arquivo no disco.
        if (args.Length >= 2 && args[0] == "--selftest-save")
        {
            using var image = new Bitmap(args[1]);
            Application.Run(Abrir(ScreenCapture.ToDataUrl(image), saveAndExit: true));
            return;
        }

        // Abre só a seleção, sobre a tela de verdade, e fecha sozinha. Serve
        // para conferir o desenho do overlay sem alguém no mouse.
        // O caminho do item "Editar imagem da área de transferência", sem
        // precisar clicar na bandeja: lê a área de transferência como o item lê
        // e abre o editor, que fica aberto até ser fechado de fora.
        if (args.Length >= 1 && args[0] == "--open-clipboard")
        {
            using Bitmap? imagem = ScreenCapture.FromClipboard();
            Log.Write(imagem is null ? "area de transferencia: sem imagem"
                                     : $"area de transferencia: {imagem.Width}x{imagem.Height}");
            if (imagem is null) return;
            EditorWindow editor = EditorWindow.StartWarm();
            _ = editor.OpenAsync(ScreenCapture.ToDataUrl(imagem), Strings.Get("editor_clipboard_title"));
            Application.Run(editor);
            return;
        }

        // Prova a decisao sobre a tecla Print Screen com valores na mao. A
        // maquina de build nao tem a opcao ligada, e ligar configuracao de
        // sistema so para testar nao e opcao: assim o ramo que importa sai do
        // "confie em mim".
        if (args.Length >= 1 && args[0] == "--selftest-printscreen")
        {
            (object? valor, bool esperado)[] casos =
            {
                (null, false), (0, false), (1, true), (2, true),
                ("0", false), ("1", true), ("", false)
            };
            bool tudoCerto = true;
            foreach ((object? valor, bool esperado) in casos)
            {
                bool obtido = HotkeyWindow.Ligado(valor);
                tudoCerto &= obtido == esperado;
                Log.Write($"Ligado({valor?.ToString() ?? "null"}) = {obtido}"
                          + (obtido == esperado ? "" : $"  ERRADO, esperava {esperado}"));
            }
            Log.Write(tudoCerto ? "decisao do Print Screen: OK" : "decisao do Print Screen: FALHOU");
            return;
        }

        // Relata a geometria dos monitores. Existe porque "abriu so no monitor
        // principal" nao da para diagnosticar de longe: aqui quem tem dois
        // monitores roda uma linha e manda o resultado.
        if (args.Length >= 1 && args[0] == "--selftest-screens")
        {
            foreach (Screen tela in Screen.AllScreens)
                Log.Write($"monitor {tela.DeviceName} bounds={tela.Bounds} "
                          + $"trabalho={tela.WorkingArea} principal={tela.Primary}");
            Log.Write($"area de trabalho inteira: {ScreenCapture.AllScreens()}");
            Log.Write($"tela sob o ponteiro: {ScreenCapture.CurrentBounds()}");
            return;
        }

        if (args.Length >= 1 && args[0] == "--selftest-area")
        {
            Rectangle bounds = ScreenCapture.AllScreens();
            using Bitmap shot = ScreenCapture.Capture(bounds);
            using var overlay = new SelectionOverlay(shot, bounds);
            var closer = new System.Windows.Forms.Timer { Interval = 6000 };
            closer.Tick += (_, _) => { closer.Stop(); overlay.Close(); };
            closer.Start();
            overlay.ShowDialog();
            return;
        }

        // Recorta uma área fixa e abre o editor: confere tudo o que acontece
        // depois da seleção, sem depender de alguém arrastando o mouse.
        if (args.Length >= 1 && args[0] == "--selftest-crop")
        {
            Rectangle bounds = ScreenCapture.CurrentBounds();
            using Bitmap shot = ScreenCapture.Capture(bounds);
            var area = new Rectangle(80, 80, 640, 400);
            using Bitmap crop = shot.Clone(area, shot.PixelFormat);
            Application.Run(Abrir(ScreenCapture.ToDataUrl(crop), saveAndExit: true));
            return;
        }

        // Abre só as Opções, para conferir o desenho e as linhas que somem
        // fora do navegador.
        if (args.Length >= 1 && args[0] == "--selftest-options")
        {
            Application.Run(new OptionsWindow(dumpAndExit: true));
            return;
        }

        // Tenta registrar os dois atalhos e relata quem o Windows entregou.
        // A tecla Print Screen costuma ser recusada, e saber disso sem abrir
        // interface nenhuma vale mais que supor.
        if (args.Length >= 1 && args[0] == "--selftest-hotkey")
        {
            using var probe = new HotkeyWindow();
            Log.Write($"Alt+Shift+S: {probe.Register(false)}");
            Log.Write($"Print Screen: {probe.Register(true)}");

            // O valor cru vai junto: quando o Print Screen sai como False, é
            // isto que diz se a culpa é da Ferramenta de Captura ou de outro
            // programa qualquer segurando a tecla.
            object? bruto = Microsoft.Win32.Registry.CurrentUser
                .OpenSubKey(@"Control Panel\Keyboard")?.GetValue("PrintScreenKeyForSnippingEnabled");
            Log.Write($"PrintScreenKeyForSnippingEnabled: {bruto ?? "(ausente)"}"
                      + $"  -> ferramenta de captura dona da tecla: {HotkeyWindow.SnippingToolOwnsPrintScreen()}");
            return;
        }

        // Relata os textos do menu da bandeja no idioma configurado.
        if (args.Length >= 1 && args[0] == "--selftest-tray")
        {
            foreach (string key in new[] { "tray_bar", "ctx_area", "tray_screen", "tray_clipboard", "options_title", "tray_exit",
                                           "bar_area", "bar_window", "bar_screen", "bar_delay_none", "bar_pin",
                                           "hint_area", "hint_window", "hint_screen", "hint_cancel" })
                Log.Write($"{key}: {Strings.Get(key)}");
            return;
        }

        // Duas capturas seguidas no mesmo processo. Responde a pergunta que
        // decide se vale manter uma janela viva: a segunda é barata porque o
        // WebView2 já existe, ou custa o mesmo da primeira?
        if (args.Length >= 2 && args[0] == "--selftest-perf")
        {
            using var image = new Bitmap(args[1]);
            Application.Run(new PerfRun(ScreenCapture.ToDataUrl(image)));
            return;
        }

        // Compara uma página mínima com a página do editor, para separar o
        // custo do WebView2 do custo do nosso código.
        if (args.Length >= 1 && args[0] == "--selftest-probe")
        {
            Application.Run(new ProbeWindow());
            return;
        }

        // Liga e desliga o "iniciar com o Windows" e conta o que aconteceu num
        // arquivo. Existe porque, empacotado em MSIX, o registro do usuário
        // pode ser virtualizado dentro do pacote — e aí a opção não teria
        // efeito nenhum, sem avisar ninguém.
        if (args.Length >= 2 && args[0] == "--selftest-startup")
        {
            bool ligou = Startup.Set(true);
            string relato = $"Set(true)={ligou} Enabled={Startup.Enabled}";

            // Com "manter", a opção fica ligada para poder ser conferida de
            // fora: o app dizer que deu certo não prova que o Windows viu.
            if (args.Length < 3 || args[2] != "manter")
            {
                bool desligou = Startup.Set(false);
                relato += System.Environment.NewLine + $"Set(false)={desligou} Enabled={Startup.Enabled}";
            }
            File.WriteAllText(args[1], relato);
            return;
        }

        // Modos usados por tools/make-app-shots.py para fotografar as telas
        // do app para a loja. Ficam abertos até serem encerrados de fora.
        if (args.Length >= 3 && args[0] == "--shot-area")
        {
            using var fundo = new Bitmap(args[1]);
            int[] r = args[2].Split(',').Select(int.Parse).ToArray();
            var overlay = new SelectionOverlay(
                fundo, new Rectangle(0, 0, fundo.Width, fundo.Height),
                new Rectangle(r[0], r[1], r[2], r[3]));
            overlay.StartPosition = FormStartPosition.CenterScreen;
            Application.Run(overlay);
            return;
        }

        if (args.Length >= 3 && args[0] == "--shot-editor")
        {
            using var image = new Bitmap(args[1]);
            // args[2]: as duas formas da demo, em frações da imagem, montadas
            // por tools/make-app-shots.py a partir do documento que ele desenha.
            EditorWindow editor = EditorWindow.StartWarm(demoAnnotations: args[2]);
            _ = editor.OpenAsync(ScreenCapture.ToDataUrl(image));
            Application.Run(editor);
            return;
        }

        if (args.Length >= 1 && args[0] == "--shot-options")
        {
            Application.Run(new OptionsWindow());
            return;
        }

        // A barra sozinha, sem bandeja nem atalho: para fotografar e conferir o
        // desenho. Os botões não fazem nada aqui.
        if (args.Length >= 1 && args[0] == "--shot-bar")
        {
            Application.Run(new CaptureBar());
            return;
        }

        // Um SnapLocal por usuário. O segundo processo — um clique no ícone
        // com o app já rodando — só pede ao primeiro que mostre a barra, e sai.
        bool atLogon = Startup.LaunchedAtLogon(args);
        using var instance = new SingleInstance();
        if (!instance.IsFirst)
        {
            Log.Write($"instancia: ja aberta; {(atLogon ? "inicio com o Windows, nada a fazer" : "pedindo a barra")}");
            if (!atLogon) SingleInstance.SignalShowBar();
            return;
        }

        bool barWasOpen = Settings.All()["barOpen"]?.GetValue<bool>() ?? false;
        Log.Write($"inicio: {(atLogon ? "com o Windows" : "pelo icone")}, barra aberta antes: {barWasOpen}");

        // A escuta do segundo processo entrega o pedido na thread da
        // interface, e para isso precisa do contexto do WinForms já instalado:
        // a bandeja não cria nenhum Control, que é quem o instalaria sozinho.
        SynchronizationContext.SetSynchronizationContext(new WindowsFormsSynchronizationContext());
        var tray = new TrayContext(showBar: !atLogon || barWasOpen);
        instance.Listen(tray.ShowBar);
        Application.Run(tray);
    }

    /// <summary>
    /// Mede o que a pessoa sente: o editor aquece enquanto ela escolhe a área,
    /// e o cronômetro começa quando ela solta o mouse. Duas rodadas, porque a
    /// segunda captura do mesmo processo não paga o que a primeira pagou.
    /// </summary>
    private sealed class PerfRun : ApplicationContext
    {
        public PerfRun(string dataUrl) => _ = RunAsync(dataUrl);

        private async Task RunAsync(string dataUrl)
        {
            // Quanto tempo a pessoa levou escolhendo a área é o que o
            // aquecimento consegue aproveitar. Zero = como era antes.
            foreach (int selecao in new[] { 0, 1500, 4000 })
            {
                EditorWindow editor = EditorWindow.StartWarm();
                if (selecao > 0) await Task.Delay(selecao);
                long ms = await editor.DeliverAndWaitAsync(dataUrl);
                Log.Write($"selecao de {selecao} ms -> da entrega ate a imagem: {ms} ms");
                editor.Close();
                await Task.Delay(700);
            }
            ExitThread();
        }
    }

    /// <summary>
    /// A mesma sequência que a bandeja usa — aquecer e depois entregar a
    /// imagem — para os modos de conferência medirem o caminho real.
    /// </summary>
    private static EditorWindow Abrir(string dataUrl, bool saveAndExit)
    {
        EditorWindow editor = EditorWindow.StartWarm(saveAndExit);
        _ = editor.OpenAsync(dataUrl);
        return editor;
    }
}

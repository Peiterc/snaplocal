using System.Runtime.InteropServices;
using System.Text;

namespace SnapLocal;

/// <summary>
/// As janelas visíveis no instante da captura, da frente para trás, para o
/// modo Janela saber o que fica sob o ponteiro na imagem congelada.
///
/// Os limites vêm do DWM (a moldura de verdade), não do GetWindowRect: no
/// Windows 10 e 11 o GetWindowRect inclui uma borda invisível de uns 7 px de
/// cada lado, usada para redimensionar, e o recorte sairia com uma faixa do que
/// está atrás da janela.
/// </summary>
static class WindowList
{
    private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool EnumWindows(EnumWindowsProc callback, IntPtr lParam);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool IsWindowVisible(IntPtr hWnd);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool IsIconic(IntPtr hWnd);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetClassName(IntPtr hWnd, StringBuilder name, int max);

    [DllImport("user32.dll")]
    private static extern int GetWindowTextLength(IntPtr hWnd);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtrW")]
    private static extern IntPtr GetWindowLongPtr(IntPtr hWnd, int index);

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint processId);

    [StructLayout(LayoutKind.Sequential)]
    private struct Rect { public int Left, Top, Right, Bottom; }

    [DllImport("dwmapi.dll")]
    private static extern int DwmGetWindowAttribute(IntPtr hWnd, int attribute, out Rect value, int size);

    [DllImport("dwmapi.dll")]
    private static extern int DwmGetWindowAttribute(IntPtr hWnd, int attribute, out int value, int size);

    private const int GWL_EXSTYLE = -20;
    private const long WS_EX_TRANSPARENT = 0x20;
    private const long WS_EX_TOOLWINDOW = 0x80;
    private const int DWMWA_EXTENDED_FRAME_BOUNDS = 9;
    private const int DWMWA_CLOAKED = 14;

    // A área de trabalho em si (o papel de parede e os ícones) cobre a tela
    // toda; se entrasse, qualquer clique fora de uma janela capturaria a tela
    // inteira por engano. As barras de tarefas entram: são janelas que alguém
    // pode querer mostrar.
    private static readonly HashSet<string> Ignored = new(StringComparer.Ordinal)
    {
        "Progman", "WorkerW"
    };

    private static readonly HashSet<string> Taskbars = new(StringComparer.Ordinal)
    {
        "Shell_TrayWnd", "Shell_SecondaryTrayWnd"
    };

    /// <summary>
    /// Os retângulos, em pixels de tela, da janela mais à frente para a mais
    /// ao fundo. As do próprio SnapLocal ficam de fora.
    /// </summary>
    public static List<Rectangle> Visible()
    {
        var found = new List<Rectangle>();
        uint self = (uint)Environment.ProcessId;
        var name = new StringBuilder(256);

        EnumWindows((hWnd, _) =>
        {
            if (!IsWindowVisible(hWnd) || IsIconic(hWnd)) return true;

            GetWindowThreadProcessId(hWnd, out uint owner);
            if (owner == self) return true;

            // Janelas "escondidas" pelo DWM: apps da Store suspensos e as de
            // outras áreas de trabalho virtuais. Visíveis para o EnumWindows,
            // invisíveis na tela.
            if (DwmGetWindowAttribute(hWnd, DWMWA_CLOAKED, out int cloaked, sizeof(int)) == 0 && cloaked != 0)
                return true;

            name.Clear();
            GetClassName(hWnd, name, name.Capacity);
            string className = name.ToString();
            if (Ignored.Contains(className)) return true;

            long exStyle = (long)GetWindowLongPtr(hWnd, GWL_EXSTYLE);
            // Camadas que deixam o clique passar são sobreposições (de placa de
            // vídeo, de compartilhamento de tela): ninguém as vê como janela.
            if ((exStyle & WS_EX_TRANSPARENT) != 0) return true;

            // Sem título e de ferramenta costuma ser peça interna de algum
            // programa; a barra de tarefas é a exceção que importa.
            bool taskbar = Taskbars.Contains(className);
            if (!taskbar && GetWindowTextLength(hWnd) == 0) return true;
            if (!taskbar && (exStyle & WS_EX_TOOLWINDOW) != 0) return true;

            if (DwmGetWindowAttribute(hWnd, DWMWA_EXTENDED_FRAME_BOUNDS, out Rect r, Marshal.SizeOf<Rect>()) != 0)
                return true;

            var bounds = Rectangle.FromLTRB(r.Left, r.Top, r.Right, r.Bottom);
            if (bounds.Width >= 40 && bounds.Height >= 40) found.Add(bounds);
            return true;
        }, IntPtr.Zero);

        return found;
    }
}

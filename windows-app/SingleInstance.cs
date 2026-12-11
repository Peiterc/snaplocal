using System.IO.Pipes;
using System.Runtime.InteropServices;

namespace SnapLocal;

/// <summary>
/// Um SnapLocal por usuário. Um pacote MSIX abre um processo novo a cada
/// clique no ícone, e sem esta trava o segundo subia outra bandeja, perdia o
/// atalho de teclado para o primeiro e não capturava nada. Agora o segundo só
/// avisa o primeiro — "mostre a barra" — e sai.
///
/// O aviso vai por um pipe nomeado aberto só para o próprio usuário
/// (CurrentUserOnly): outro usuário da mesma máquina não consegue nem
/// conectar, e o servidor confere que o cliente é da mesma conta.
/// </summary>
sealed class SingleInstance : IDisposable
{
    private const string ShowBarMessage = "show-bar";

    // Local\ já separa por sessão do Windows; o nome do usuário entra para
    // duas contas na mesma sessão (executar como outro usuário) não se
    // bloquearem uma à outra.
    private static string Name =>
        $"SnapLocal.Instance.{Environment.UserDomainName}.{Environment.UserName}";

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool AllowSetForegroundWindow(int processId);

    private const int ASFW_ANY = -1;

    private readonly Mutex mutex;
    private readonly CancellationTokenSource stop = new();

    public bool IsFirst { get; }

    public SingleInstance()
    {
        mutex = new Mutex(initiallyOwned: true, @"Local\" + Name, out bool createdNew);
        IsFirst = createdNew;
    }

    /// <summary>
    /// Do segundo processo para o primeiro. Quem clicou no ícone é este
    /// processo, e é ele que tem o direito de trazer uma janela para a frente;
    /// AllowSetForegroundWindow passa esse direito adiante, senão a barra
    /// abriria piscando na barra de tarefas em vez de aparecer.
    /// </summary>
    public static bool SignalShowBar()
    {
        AllowSetForegroundWindow(ASFW_ANY);
        try
        {
            using var client = new NamedPipeClientStream(
                ".", Name, PipeDirection.Out, PipeOptions.CurrentUserOnly);
            // O primeiro pode estar acabando de subir e ainda não escutar.
            client.Connect(3000);
            using var writer = new StreamWriter(client);
            writer.WriteLine(ShowBarMessage);
            writer.Flush();
            return true;
        }
        catch (Exception error)
        {
            Log.Write($"instancia: aviso ao primeiro processo falhou: {error.Message}");
            return false;
        }
    }

    /// <summary>
    /// Escuta os avisos e chama <paramref name="showBar"/> na thread da
    /// interface. Uma conexão por vez: o pedido é sempre o mesmo, e dois
    /// cliques seguidos só precisam mostrar a barra uma vez.
    /// </summary>
    public void Listen(Action showBar)
    {
        SynchronizationContext ui = SynchronizationContext.Current
            ?? throw new InvalidOperationException("Listen precisa da thread da interface");

        _ = Task.Run(async () =>
        {
            while (!stop.IsCancellationRequested)
            {
                try
                {
                    using var server = new NamedPipeServerStream(
                        Name, PipeDirection.In, 1, PipeTransmissionMode.Byte,
                        PipeOptions.Asynchronous | PipeOptions.CurrentUserOnly);
                    await server.WaitForConnectionAsync(stop.Token);
                    using var reader = new StreamReader(server);
                    string? message = await reader.ReadLineAsync(stop.Token);
                    Log.Write($"instancia: aviso recebido: {message}");
                    if (message == ShowBarMessage) ui.Post(_ => showBar(), null);
                }
                catch (OperationCanceledException)
                {
                    return;
                }
                catch (Exception error)
                {
                    // Um cliente que desconecta no meio não pode derrubar a
                    // escuta: o próximo clique no ícone tem que funcionar.
                    Log.Write($"instancia: escuta falhou: {error.Message}");
                    await Task.Delay(500);
                }
            }
        });
    }

    public void Dispose()
    {
        stop.Cancel();
        if (IsFirst)
        {
            try { mutex.ReleaseMutex(); } catch (ApplicationException) { }
        }
        mutex.Dispose();
    }
}

using System.Net.Sockets;
using System.Text;

namespace ChatClient;

public class ChatConnection
{
    private TcpClient? tcp;
    private StreamReader? reader;
    private StreamWriter? writer;
    private CancellationTokenSource? cts;

    public event Action<ChatMessage>? MessageReceived;
    public event Action? Disconnected;

    public bool IsConnected { get; private set; }

    public async Task ConnectAsync(string host, int port, string username)
    {
        tcp = new TcpClient();
        using (var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5)))
        {
            await tcp.ConnectAsync(host, port, timeout.Token);
        }

        var stream = tcp.GetStream();
        reader = new StreamReader(stream, Encoding.UTF8);
        writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };
        await writer.WriteLineAsync("JOIN|" + username);

        IsConnected = true;
        cts = new CancellationTokenSource();
        _ = ReceiveLoopAsync(cts.Token);
    }

    public async Task SendAsync(string text)
    {
        if (!IsConnected || writer == null)
            throw new InvalidOperationException("Sunucuya bağlı değilsiniz.");
        text = text.Replace("\r", " ").Replace("\n", " ");
        await writer.WriteLineAsync("MSG|" + text);
    }

    public void Disconnect()
    {
        cts?.Cancel();
        IsConnected = false;
        try { tcp?.Close(); } catch { }
    }

    private async Task ReceiveLoopAsync(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                string? line = await reader!.ReadLineAsync(token);
                if (line == null) break;
                var msg = ChatMessage.Parse(line);
                if (msg != null) MessageReceived?.Invoke(msg);
            }
        }
        catch (OperationCanceledException) { }
        catch (IOException) { }
        catch (ObjectDisposedException) { }
        finally
        {
            IsConnected = false;
            if (!token.IsCancellationRequested) Disconnected?.Invoke();
        }
    }
}

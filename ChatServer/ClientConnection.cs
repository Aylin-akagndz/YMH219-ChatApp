using System.Net.Sockets;
using System.Text;

namespace ChatServer;

public class ClientConnection
{
    private readonly SemaphoreSlim sendLock = new(1, 1);

    public TcpClient Tcp { get; }
    public StreamReader Reader { get; }
    public StreamWriter Writer { get; }
    public string Username { get; set; } = "";
    public string Address { get; }
    public DateTime ConnectedAt { get; } = DateTime.Now;

    public ClientConnection(TcpClient tcp)
    {
        Tcp = tcp;
        var stream = tcp.GetStream();
        Reader = new StreamReader(stream, Encoding.UTF8);
        Writer = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true };
        Address = tcp.Client.RemoteEndPoint?.ToString() ?? "?";
    }

    public async Task SendAsync(string line)
    {
        await sendLock.WaitAsync();
        try { await Writer.WriteLineAsync(line); }
        finally { sendLock.Release(); }
    }

    public void Close()
    {
        try { Tcp.Close(); } catch { }
    }
}

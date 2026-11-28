using System.Net;
using System.Net.Sockets;

namespace ChatServer;

public class ServerHost
{
    private TcpListener? listener;
    private CancellationTokenSource? cts;
    private readonly List<ClientConnection> clients = new();
    private readonly object lockObj = new();

    public event Action<string>? LogMessage;
    public event Action? ClientsChanged;

    public bool IsRunning { get; private set; }

    public List<ClientConnection> GetClients()
    {
        lock (lockObj) return clients.ToList();
    }

    public void Start(int port)
    {
        listener = new TcpListener(IPAddress.Any, port);
        listener.Start();
        cts = new CancellationTokenSource();
        IsRunning = true;
        _ = AcceptLoopAsync(cts.Token);
        LogMessage?.Invoke($"Sunucu {port} portunda başlatıldı.");
    }

    public void Stop()
    {
        IsRunning = false;
        cts?.Cancel();
        try { listener?.Stop(); } catch { }

        List<ClientConnection> copy;
        lock (lockObj)
        {
            copy = clients.ToList();
            clients.Clear();
        }
        foreach (var c in copy) c.Close();

        ClientsChanged?.Invoke();
        LogMessage?.Invoke("Sunucu durduruldu.");
    }

    private async Task AcceptLoopAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            try
            {
                var tcp = await listener!.AcceptTcpClientAsync(token);
                _ = HandleClientAsync(new ClientConnection(tcp), token);
            }
            catch (OperationCanceledException) { break; }
            catch (ObjectDisposedException) { break; }
            catch (SocketException) { break; }
            catch (Exception ex)
            {
                LogMessage?.Invoke("Bağlantı kabul hatası: " + ex.Message);
            }
        }
    }

    private async Task HandleClientAsync(ClientConnection client, CancellationToken token)
    {
        bool joined = false;
        try
        {
            string? first = await client.Reader.ReadLineAsync(token);
            if (first == null || !first.StartsWith("JOIN|")) return;

            string name = first.Substring(5).Replace("|", "_").Trim();
            if (name.Length == 0) name = "Anonim";

            bool taken;
            lock (lockObj)
                taken = clients.Any(c => c.Username.Equals(name, StringComparison.OrdinalIgnoreCase));
            if (taken)
            {
                await client.SendAsync("ERR|Bu kullanıcı adı kullanımda.");
                return;
            }

            client.Username = name;
            lock (lockObj) clients.Add(client);
            joined = true;
            ClientsChanged?.Invoke();
            LogMessage?.Invoke($"{name} bağlandı ({client.Address}).");
            await BroadcastAsync($"SYS|{name} sohbete katıldı.");

            while (!token.IsCancellationRequested)
            {
                string? line = await client.Reader.ReadLineAsync(token);
                if (line == null) break;

                if (line.StartsWith("MSG|"))
                {
                    string text = line.Substring(4);
                    LogMessage?.Invoke($"{name}: {text}");
                    await BroadcastAsync($"MSG|{name}|{DateTime.Now:HH:mm:ss}|{text}");
                }
            }
        }
        catch (OperationCanceledException) { }
        catch (IOException) { }
        catch (ObjectDisposedException) { }
        catch (Exception ex)
        {
            LogMessage?.Invoke("İstemci hatası: " + ex.Message);
        }
        finally
        {
            bool removed;
            lock (lockObj) removed = clients.Remove(client);
            client.Close();

            if (joined && removed)
            {
                ClientsChanged?.Invoke();
                LogMessage?.Invoke($"{client.Username} ayrıldı.");
                await BroadcastAsync($"SYS|{client.Username} sohbetten ayrıldı.");
            }
        }
    }

    private async Task BroadcastAsync(string line)
    {
        foreach (var c in GetClients())
        {
            try { await c.SendAsync(line); }
            catch { /* kopan istemciyi kendi döngüsü temizler */ }
        }
    }
}

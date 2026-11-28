using System.Net.Sockets;

namespace ChatClient;

public partial class Form1 : Form
{
    private readonly ChatConnection connection = new();
    private readonly TextBox txtHost = new();
    private readonly TextBox txtPort = new();
    private readonly TextBox txtUser = new();
    private readonly Button btnConnect = new();
    private readonly Button btnDisconnect = new();
    private readonly Label lblStatus = new();
    private readonly ListBox lstMessages = new();
    private readonly TextBox txtMessage = new();
    private readonly Button btnSend = new();

    public Form1()
    {
        InitializeComponent();

        Text = "Chat İstemcisi - YMH219";
        ClientSize = new Size(680, 480);

        BuildUi();

        connection.MessageReceived += OnMessageReceived;
        connection.Disconnected += OnDisconnected;
        FormClosing += (s, e) => connection.Disconnect();
        AcceptButton = btnSend;

        UpdateUi();
    }

    private void BuildUi()
    {
        lstMessages.Dock = DockStyle.Fill;
        lstMessages.HorizontalScrollbar = true;
        Controls.Add(lstMessages);

        var bottom = new Panel { Dock = DockStyle.Bottom, Height = 45 };
        txtMessage.SetBounds(10, 10, 560, 25);
        btnSend.Text = "Mesaj Gönder";
        btnSend.SetBounds(580, 8, 90, 29);
        btnSend.Click += BtnSend_Click;
        bottom.Controls.AddRange(new Control[] { txtMessage, btnSend });
        Controls.Add(bottom);

        var top = new Panel { Dock = DockStyle.Top, Height = 80 };
        top.Controls.Add(new Label { Text = "Sunucu:", AutoSize = true, Location = new Point(10, 14) });
        txtHost.SetBounds(65, 10, 120, 25);
        txtHost.Text = "127.0.0.1";
        top.Controls.Add(new Label { Text = "Port:", AutoSize = true, Location = new Point(200, 14) });
        txtPort.SetBounds(240, 10, 60, 25);
        txtPort.Text = "5000";
        top.Controls.Add(new Label { Text = "Kullanıcı adı:", AutoSize = true, Location = new Point(315, 14) });
        txtUser.SetBounds(405, 10, 120, 25);

        btnConnect.Text = "Bağlan";
        btnConnect.SetBounds(10, 42, 100, 30);
        btnConnect.Click += BtnConnect_Click;
        btnDisconnect.Text = "Bağlantıyı Kes";
        btnDisconnect.SetBounds(120, 42, 120, 30);
        btnDisconnect.Click += BtnDisconnect_Click;
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        lblStatus.Location = new Point(260, 46);

        top.Controls.AddRange(new Control[] { txtHost, txtPort, txtUser, btnConnect, btnDisconnect, lblStatus });
        Controls.Add(top);
    }

    private async void BtnConnect_Click(object? sender, EventArgs e)
    {
        string user = txtUser.Text.Trim();
        if (user.Length == 0)
        {
            MessageBox.Show("Bir kullanıcı adı girin.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
        {
            MessageBox.Show("Geçerli bir port girin (1-65535).", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnConnect.Enabled = false;
        lblStatus.Text = "● Bağlanıyor...";
        lblStatus.ForeColor = Color.DarkOrange;

        try
        {
            await connection.ConnectAsync(txtHost.Text.Trim(), port, user);
            AddLine($"[{DateTime.Now:HH:mm:ss}] * Sunucuya bağlanıldı.");
        }
        catch (OperationCanceledException)
        {
            ShowError("Bağlantı zaman aşımına uğradı. Adres ve portu kontrol edin.");
        }
        catch (SocketException ex)
        {
            ShowError("Sunucuya bağlanılamadı. Sunucunun çalıştığından emin olun.\n" + ex.Message);
        }
        catch (Exception ex)
        {
            ShowError("Bağlantı hatası: " + ex.Message);
        }
        UpdateUi();
    }

    private void BtnDisconnect_Click(object? sender, EventArgs e)
    {
        connection.Disconnect();
        AddLine($"[{DateTime.Now:HH:mm:ss}] * Bağlantı kesildi.");
        UpdateUi();
    }

    private async void BtnSend_Click(object? sender, EventArgs e)
    {
        string text = txtMessage.Text.Trim();
        if (text.Length == 0) return;

        try
        {
            await connection.SendAsync(text);
            txtMessage.Clear();
            txtMessage.Focus();
        }
        catch (Exception ex)
        {
            ShowError("Mesaj gönderilemedi: " + ex.Message);
            connection.Disconnect();
            UpdateUi();
        }
    }

    private void OnMessageReceived(ChatMessage msg)
    {
        if (InvokeRequired) { BeginInvoke(() => OnMessageReceived(msg)); return; }
        AddLine(msg.ToString());
    }

    private void OnDisconnected()
    {
        if (InvokeRequired) { BeginInvoke(OnDisconnected); return; }
        AddLine($"[{DateTime.Now:HH:mm:ss}] ! Sunucu ile bağlantı koptu.");
        UpdateUi();
    }

    private void AddLine(string text)
    {
        lstMessages.Items.Add(text);
        lstMessages.TopIndex = lstMessages.Items.Count - 1;
    }

    private void ShowError(string text) =>
        MessageBox.Show(text, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

    private void UpdateUi()
    {
        bool on = connection.IsConnected;
        lblStatus.Text = on ? "● BAĞLI" : "● BAĞLI DEĞİL";
        lblStatus.ForeColor = on ? Color.Green : Color.Red;
        btnConnect.Enabled = !on;
        btnDisconnect.Enabled = on;
        btnSend.Enabled = on;
        txtMessage.Enabled = on;
        txtHost.Enabled = !on;
        txtPort.Enabled = !on;
        txtUser.Enabled = !on;
    }
}
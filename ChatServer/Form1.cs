namespace ChatServer;

public partial class Form1 : Form
{
    private readonly ServerHost host = new();
    private readonly TextBox txtPort = new();
    private readonly Button btnStart = new();
    private readonly Button btnStop = new();
    private readonly Label lblStatus = new();
    private readonly GroupBox grpClients = new();
    private readonly ListBox lstClients = new();
    private readonly ListBox lstLog = new();

    public Form1()
    {
        InitializeComponent();

        Text = "Chat Sunucusu - YMH219";
        ClientSize = new Size(780, 460);

        BuildUi();

        host.LogMessage += AddLog;
        host.ClientsChanged += RefreshClients;
        FormClosing += (s, e) => { if (host.IsRunning) host.Stop(); };

        UpdateStatus();
    }

    private void BuildUi()
    {
        var grpLog = new GroupBox { Text = "Sunucu günlüğü", Dock = DockStyle.Fill };
        lstLog.Dock = DockStyle.Fill;
        lstLog.HorizontalScrollbar = true;
        grpLog.Controls.Add(lstLog);
        Controls.Add(grpLog);

        grpClients.Dock = DockStyle.Left;
        grpClients.Width = 300;
        lstClients.Dock = DockStyle.Fill;
        grpClients.Controls.Add(lstClients);
        Controls.Add(grpClients);

        var top = new Panel { Dock = DockStyle.Top, Height = 50 };
        var lblPort = new Label { Text = "Port:", AutoSize = true, Location = new Point(10, 16) };
        txtPort.SetBounds(50, 12, 70, 25);
        txtPort.Text = "5000";
        btnStart.Text = "Başlat";
        btnStart.SetBounds(135, 10, 90, 30);
        btnStart.Click += BtnStart_Click;
        btnStop.Text = "Durdur";
        btnStop.SetBounds(235, 10, 90, 30);
        btnStop.Click += BtnStop_Click;
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 12, FontStyle.Bold);
        lblStatus.Location = new Point(345, 14);
        top.Controls.AddRange(new Control[] { lblPort, txtPort, btnStart, btnStop, lblStatus });
        Controls.Add(top);
    }

    private void BtnStart_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
        {
            MessageBox.Show("Geçerli bir port girin (1-65535).", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            host.Start(port);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Sunucu başlatılamadı: " + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        UpdateStatus();
    }

    private void BtnStop_Click(object? sender, EventArgs e)
    {
        host.Stop();
        UpdateStatus();
    }

    private void AddLog(string text)
    {
        if (InvokeRequired) { BeginInvoke(() => AddLog(text)); return; }
        lstLog.Items.Add($"[{DateTime.Now:HH:mm:ss}] {text}");
        lstLog.TopIndex = lstLog.Items.Count - 1;
    }

    private void RefreshClients()
    {
        if (InvokeRequired) { BeginInvoke(RefreshClients); return; }
        lstClients.Items.Clear();
        var list = host.GetClients();
        foreach (var c in list)
            lstClients.Items.Add($"{c.Username}  |  {c.Address}  |  {c.ConnectedAt:HH:mm:ss}");
        grpClients.Text = $"Bağlı istemciler ({list.Count})";
    }

    private void UpdateStatus()
    {
        bool on = host.IsRunning;
        lblStatus.Text = on ? "● ÇALIŞIYOR" : "● DURDURULDU";
        lblStatus.ForeColor = on ? Color.Green : Color.Red;
        btnStart.Enabled = !on;
        btnStop.Enabled = on;
        txtPort.Enabled = !on;
        grpClients.Text = "Bağlı istemciler (0)";
    }
}

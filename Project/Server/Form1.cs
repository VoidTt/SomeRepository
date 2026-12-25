namespace Server;

public partial class Form1 : Form
{
    readonly CurrencyServer server = new();
    public Form1()
    {
        InitializeComponent();
        server.Logged += s => { if (IsHandleCreated && !IsDisposed) BeginInvoke(() => log.Items.Add(s)); };
        add.Click += (_, _) => { try { server.AddUser(username.Text, password.Text); log.Items.Add("Пользователь добавлен"); } catch (Exception e) { MessageBox.Show(e.Message); } };
        start.Click += async (_, _) => { if (!int.TryParse(requests.Text, out int r) || r < 1 || !int.TryParse(clients.Text, out int c) || c < 1) { MessageBox.Show("Укажите положительные лимиты"); return; } server.MaxRequests = r; server.MaxClients = c; start.Enabled = false; try { await server.Start(); } catch (Exception e) { MessageBox.Show(e.Message); } finally { start.Enabled = true; } };
        FormClosing += (_, _) => server.Stop();
    }
}

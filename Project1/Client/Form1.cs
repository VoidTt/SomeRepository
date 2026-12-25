using Shared;
using System.Net.Sockets;
namespace Client;

public partial class Form1 : Form
{
    Connection? connection;
    public Form1()
    {
        InitializeComponent();
        send.Enabled = false;
        connect.Click += async (_, _) => { connect.Enabled = false; try { var tcp = new TcpClient(); await tcp.ConnectAsync(host.Text, 5051); connection = new Connection(tcp); await connection.Send(new Message { User = username.Text, Password = password.Text }); while (await connection.Read() is Message m) { log.Items.Add(m.Text); if (m.Action == "ok") send.Enabled = true; } } catch (Exception e) { log.Items.Add(e.Message); } finally { connection?.Dispose(); connection = null; send.Enabled = false; connect.Enabled = true; } };
        send.Click += async (_, _) => { try { if (connection != null) await connection.Send(new Message { Text = query.Text }); } catch (Exception e) { log.Items.Add(e.Message); } };
        disconnect.Click += (_, _) => connection?.Dispose();
        FormClosing += (_, _) => connection?.Dispose();
    }
}

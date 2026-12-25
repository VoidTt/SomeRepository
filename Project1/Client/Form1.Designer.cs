#nullable enable
namespace Client;
partial class Form1 {
private System.ComponentModel.IContainer? components = null;
protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
private void InitializeComponent() {
SuspendLayout();
host = new TextBox();
host.Name = "host";
host.Text = "127.0.0.1";
host.Location = new System.Drawing.Point(12, 12);
host.Size = new System.Drawing.Size(300, 28);
Controls.Add(host);
username = new TextBox();
username.Name = "username";
username.Text = "student";
username.Location = new System.Drawing.Point(12, 47);
username.Size = new System.Drawing.Size(300, 28);
Controls.Add(username);
password = new TextBox();
password.Name = "password";
password.Text = "12345";
password.Location = new System.Drawing.Point(12, 82);
password.Size = new System.Drawing.Size(300, 28);
password.UseSystemPasswordChar = true;
Controls.Add(password);
connect = new Button();
connect.Name = "connect";
connect.Text = "Подключиться";
connect.Location = new System.Drawing.Point(12, 117);
connect.Size = new System.Drawing.Size(250, 28);
Controls.Add(connect);
query = new TextBox();
query.Name = "query";
query.Text = "USD EUR";
query.Location = new System.Drawing.Point(12, 152);
query.Size = new System.Drawing.Size(300, 28);
Controls.Add(query);
send = new Button();
send.Name = "send";
send.Text = "Узнать курс";
send.Location = new System.Drawing.Point(12, 187);
send.Size = new System.Drawing.Size(250, 28);
Controls.Add(send);
disconnect = new Button();
disconnect.Name = "disconnect";
disconnect.Text = "Отключиться";
disconnect.Location = new System.Drawing.Point(12, 222);
disconnect.Size = new System.Drawing.Size(250, 28);
Controls.Add(disconnect);
log = new ListBox();
log.Name = "log";
log.Text = "";
log.Location = new System.Drawing.Point(12, 257);
log.Size = new System.Drawing.Size(730, 220);
Controls.Add(log);

ClientSize = new System.Drawing.Size(760, 497);
Text = "Client";
AutoScaleMode = AutoScaleMode.Font;
ResumeLayout(false); PerformLayout();
}
private TextBox host = null!;
private TextBox username = null!;
private TextBox password = null!;
private Button connect = null!;
private TextBox query = null!;
private Button send = null!;
private Button disconnect = null!;
private ListBox log = null!;

}

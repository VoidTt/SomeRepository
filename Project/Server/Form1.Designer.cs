#nullable enable
namespace Server;
partial class Form1 {
private System.ComponentModel.IContainer? components = null;
protected override void Dispose(bool disposing) { if (disposing) components?.Dispose(); base.Dispose(disposing); }
private void InitializeComponent() {
SuspendLayout();
hint = new Label();
hint.Name = "hint";
hint.Text = "Лимит запросов / подключений. Затем логин и пароль нового пользователя";
hint.Location = new System.Drawing.Point(12, 12);
hint.Size = new System.Drawing.Size(720, 28);
Controls.Add(hint);
requests = new TextBox();
requests.Name = "requests";
requests.Text = "5";
requests.Location = new System.Drawing.Point(12, 47);
requests.Size = new System.Drawing.Size(200, 28);
Controls.Add(requests);
clients = new TextBox();
clients.Name = "clients";
clients.Text = "3";
clients.Location = new System.Drawing.Point(12, 82);
clients.Size = new System.Drawing.Size(200, 28);
Controls.Add(clients);
username = new TextBox();
username.Name = "username";
username.Text = "student";
username.Location = new System.Drawing.Point(12, 117);
username.Size = new System.Drawing.Size(300, 28);
Controls.Add(username);
password = new TextBox();
password.Name = "password";
password.Text = "12345";
password.Location = new System.Drawing.Point(12, 152);
password.Size = new System.Drawing.Size(300, 28);
password.UseSystemPasswordChar = true;
Controls.Add(password);
add = new Button();
add.Name = "add";
add.Text = "Добавить пользователя";
add.Location = new System.Drawing.Point(12, 187);
add.Size = new System.Drawing.Size(250, 28);
Controls.Add(add);
start = new Button();
start.Name = "start";
start.Text = "Запустить сервер";
start.Location = new System.Drawing.Point(12, 222);
start.Size = new System.Drawing.Size(250, 28);
Controls.Add(start);
log = new ListBox();
log.Name = "log";
log.Text = "";
log.Location = new System.Drawing.Point(12, 257);
log.Size = new System.Drawing.Size(730, 220);
Controls.Add(log);

ClientSize = new System.Drawing.Size(760, 497);
Text = "Server";
AutoScaleMode = AutoScaleMode.Font;
ResumeLayout(false); PerformLayout();
}
private Label hint = null!;
private TextBox requests = null!;
private TextBox clients = null!;
private TextBox username = null!;
private TextBox password = null!;
private Button add = null!;
private Button start = null!;
private ListBox log = null!;

}

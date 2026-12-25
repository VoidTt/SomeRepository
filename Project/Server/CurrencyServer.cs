using Shared;
using System.Net;
using System.Net.Sockets;
using System.Globalization;
namespace Server;

public class CurrencyServer
{
    readonly object gate = new();
    readonly Dictionary<string, string> users = new();
    readonly Dictionary<string, DateTime> blocked = new();
    readonly HashSet<string> active = new();
    readonly HashSet<TcpClient> sockets = new();
    readonly Dictionary<string, decimal> rates = new() { { "USD", 1m }, { "EUR", 0.92m }, { "RUB", 90m }, { "GBP", 0.79m } };
    TcpListener? listener;
    public int MaxRequests = 5, MaxClients = 3;
    public event Action<string>? Logged;
    void Log(string text)
    {
        lock (gate)
            File.AppendAllText("server.log", DateTime.Now + " " + text + Environment.NewLine);
        Logged?.Invoke(text);
    }
    public void AddUser(string name, string password)
    {
        if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(password))
            throw new Exception("Заполните логин и пароль");
        lock (gate)
            users[name] = password;
    }
    public async Task Start()
    {
        listener = new TcpListener(IPAddress.Loopback, 5051);
        listener.Start();
        Log("Сервер запущен. Курсы учебные, фиксированные.");
        try
        {
            while (true)
            {
                var tcp = await listener.AcceptTcpClientAsync();
                bool full;
                lock (gate)
                {
                    full = sockets.Count >= MaxClients;
                    if (!full)
                        sockets.Add(tcp);
                }
                if (full)
                {
                    using var busy = new Connection(tcp);
                    await busy.Send(new Message { Text = "Сервер перегружен, попробуйте позже" });
                }
                else
                    _ = Handle(tcp);
            }
        }
        catch (Exception e) when (e is SocketException || e is ObjectDisposedException) { }
    }
    async Task Handle(TcpClient tcp)
    {
        using var c = new Connection(tcp);
        string name = "";
        try
        {
            Log("Подключение " + tcp.Client.RemoteEndPoint);
            var login = await c.Read().WaitAsync(TimeSpan.FromSeconds(30));
            string error = "";
            lock (gate)
            {
                if (login == null || !users.TryGetValue(login.User, out var pass) || pass != login.Password)
                    error = "Неверный логин или пароль";
                else if (blocked.TryGetValue(login.User, out var until) && until > DateTime.UtcNow)
                    error = "Лимит запросов. Повторите через минуту";
                else if (active.Contains(login.User))
                    error = "Пользователь уже подключён";
                else
                {
                    name = login.User;
                    active.Add(name);
                }
            }
            if (error != "")
            {
                await c.Send(new Message { Text = error });
                return;
            }
            Log(name + " вошёл");
            await c.Send(new Message { Action = "ok", Text = "Вход выполнен" });
            int count = 0;
            while (await c.Read() is Message m)
            {
                if (m.Action == "quit")
                    break;
                count++;
                var parts = m.Text.ToUpperInvariant().Replace("EURO", "EUR").Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string answer = parts.Length == 2 && rates.ContainsKey(parts[0]) && rates.ContainsKey(parts[1]) ? $"1 {parts[0]} = {(rates[parts[1]] / rates[parts[0]]).ToString("0.0000", CultureInfo.InvariantCulture)} {parts[1]}" : "Используйте две валюты: USD EUR RUB GBP";
                Log(name + ": " + m.Text + " => " + answer);
                await c.Send(new Message { Text = answer });
                if (count >= MaxRequests)
                {
                    lock (gate)
                        blocked[name] = DateTime.UtcNow.AddMinutes(1);
                    await c.Send(new Message { Action = "limit", Text = "Лимит запросов исчерпан. Повторный вход через минуту" });
                    break;
                }
            }
        }
        catch (Exception e) { Log("Соединение: " + e.Message); }
        finally { lock (gate) { sockets.Remove(tcp); if (name != "") active.Remove(name); } Log(name + " отключился"); }
    }
    public void Stop()
    {
        listener?.Stop();
        lock (gate)
        foreach (var s in sockets.ToArray())
            s.Dispose();
    }
}

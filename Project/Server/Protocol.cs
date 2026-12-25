using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
namespace Shared;

public class Message
{
    public string Action { get; set; } = "";
    public string User { get; set; } = "";
    public string Password { get; set; } = "";
    public string Text { get; set; } = "";
    public string Target { get; set; } = "";
    public string Room { get; set; } = "Общая";
    public string Image { get; set; } = "";
}
public class Connection : IDisposable
{
    readonly TcpClient socket;
    readonly StreamReader reader;
    readonly StreamWriter writer;
    readonly SemaphoreSlim sending = new(1, 1);
    public Connection(TcpClient client)
    {
        socket = client;
        reader = new StreamReader(client.GetStream(), Encoding.UTF8);
        writer = new StreamWriter(client.GetStream(), new UTF8Encoding(false)) { AutoFlush = true };
    }
    public async Task<Message?> Read()
    {
        var line = await reader.ReadLineAsync();
        return line == null ? null : JsonSerializer.Deserialize<Message>(line);
    }
    public async Task Send(Message m)
    {
        await sending.WaitAsync();
        try
        {
            await writer.WriteLineAsync(JsonSerializer.Serialize(m));
        }
        finally { sending.Release(); }
    }
    public void Dispose() => socket.Dispose();
}

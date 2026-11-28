namespace ChatClient;

public class ChatMessage
{
    public string Type { get; init; } = "";
    public string Sender { get; init; } = "";
    public string Time { get; init; } = DateTime.Now.ToString("HH:mm:ss");
    public string Text { get; init; } = "";

    public static ChatMessage? Parse(string line)
    {
        if (line.StartsWith("MSG|"))
        {
            var parts = line.Split('|', 4);
            if (parts.Length < 4) return null;
            return new ChatMessage { Type = "MSG", Sender = parts[1], Time = parts[2], Text = parts[3] };
        }
        if (line.StartsWith("SYS|")) return new ChatMessage { Type = "SYS", Text = line.Substring(4) };
        if (line.StartsWith("ERR|")) return new ChatMessage { Type = "ERR", Text = line.Substring(4) };
        return null;
    }

    public override string ToString() => Type switch
    {
        "MSG" => $"[{Time}] {Sender}: {Text}",
        "SYS" => $"[{Time}] * {Text}",
        _ => $"[{Time}] ! {Text}"
    };
}

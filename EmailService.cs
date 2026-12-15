namespace Lab16;

/// <summary>
/// Concrete dependency - sends messages via email.
/// </summary>
public class EmailService : IMessageService
{
    public void SendMessage(string to, string message)
    {
        Console.WriteLine($"[Email] To: {to} | Message: {message}");
    }
}

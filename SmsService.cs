namespace Lab16;

/// <summary>
/// Concrete dependency - sends messages via SMS.
/// </summary>
public class SmsService : IMessageService
{
    public void SendMessage(string to, string message)
    {
        Console.WriteLine($"[SMS] To: {to} | Message: {message}");
    }
}

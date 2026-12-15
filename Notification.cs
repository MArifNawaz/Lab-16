namespace Lab16;

/// <summary>
/// Consumer class that depends on IMessageService.
/// The dependency is injected through the constructor (Constructor Injection).
/// </summary>
public class Notification
{
    private readonly IMessageService _messageService;

    public Notification(IMessageService messageService)
    {
        _messageService = messageService;
    }

    public void Notify(string to, string message)
    {
        Console.WriteLine("Preparing notification...");
        _messageService.SendMessage(to, message);
        Console.WriteLine("Notification sent.");
    }
}

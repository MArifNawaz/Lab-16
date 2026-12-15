namespace Lab16;

/// <summary>
/// Abstraction for message delivery services.
/// </summary>
public interface IMessageService
{
    void SendMessage(string to, string message);
}

using Lab16;

Console.WriteLine("=== Dependency Injection in C# ===");
Console.WriteLine("Lab 16 - Constructor Injection Demo");
Console.WriteLine();

// Inject EmailService dependency
IMessageService emailService = new EmailService();
var emailNotification = new Notification(emailService);
emailNotification.Notify("alice@example.com", "Your lab report has been submitted.");

Console.WriteLine();

// Inject SmsService dependency
IMessageService smsService = new SmsService();
var smsNotification = new Notification(smsService);
smsNotification.Notify("+92-300-1234567", "Your lab report has been submitted.");

Console.WriteLine();
Console.WriteLine("Demo complete. Notification depended on IMessageService (abstraction),");
Console.WriteLine("and the concrete service was injected from outside.");

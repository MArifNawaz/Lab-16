# Lab 16 - Dependency Injection (C#)

This lab demonstrates **Dependency Injection (DI)** in C# using constructor injection.

## Video Reference
- [Lab16 Dependancy Injection in C#](https://www.youtube.com/watch?v=n3q3R2mmQU0)  
  Channel: Institute Of Programming Languages

## Objective
To understand Dependency Injection by decoupling a class from its concrete dependencies and supplying them from the outside.

## Problem
If a class creates its own dependencies (e.g., `new EmailService()` inside `Notification`), it becomes tightly coupled and hard to change or test.

## Solution (Dependency Injection)
Depend on an abstraction (`IMessageService`) and inject the concrete implementation through the constructor. The consumer (`Notification`) does not create the dependency itself.

## Project Structure
```
Lab16/
├── Lab16.csproj
├── IMessageService.cs   # Abstraction
├── EmailService.cs      # Concrete dependency
├── SmsService.cs        # Concrete dependency
├── Notification.cs      # Consumer (receives dependency via constructor)
├── Program.cs           # Composition root / demo
└── README.md
```

## Key Components
- **IMessageService:** Defines `SendMessage(to, message)`.
- **EmailService / SmsService:** Concrete implementations of the message service.
- **Notification:** Receives an `IMessageService` in its constructor (constructor injection).
- **Program.cs:** Creates the concrete service and injects it into `Notification`.

## How to Run
```bash
dotnet run
```

## Sample Output
```
=== Dependency Injection in C# ===
Lab 16 - Constructor Injection Demo

Preparing notification...
[Email] To: alice@example.com | Message: Your lab report has been submitted.
Notification sent.

Preparing notification...
[SMS] To: +92-300-1234567 | Message: Your lab report has been submitted.
Notification sent.

Demo complete. Notification depended on IMessageService (abstraction),
and the concrete service was injected from outside.
```

## Conclusion
Dependency Injection reduces tight coupling, improves flexibility, and makes code easier to test and maintain. By injecting dependencies, we can swap implementations (Email/SMS/etc.) without changing the consumer class.

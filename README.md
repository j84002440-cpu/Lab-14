# Lab 14 — Factory Design Pattern

A .NET 8 console application demonstrating the Factory Design Pattern.

## Overview

The `NotificationFactory` creates notification implementations based on a requested type. The application demonstrates email and SMS notifications through the shared `INotification` interface.

## Project structure

- `Lab14/INotification.cs` — notification interface
- `Lab14/EmailNotification.cs` — email notification implementation
- `Lab14/SMSNotification.cs` — SMS notification implementation
- `Lab14/NotificationFactory.cs` — factory for creating notification objects
- `Lab14/Program.cs` — application entry point
- `Lab14/FactoryDP.csproj` — .NET 8 project configuration

## Run

From the `Lab14` directory:

```bash
dotnet run
```

Expected output:

```text
Email sent: Hello via email!
SMS sent: Hello via SMS!
```

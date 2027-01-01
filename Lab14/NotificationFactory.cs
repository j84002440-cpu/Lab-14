public static class NotificationFactory
{
    public static INotification CreateNotification(string? notificationType)
    {
        switch (notificationType?.ToLowerInvariant())
        {
            case "email":
                return new EmailNotification();
            case "sms":
                return new SMSNotification();
            default:
                throw new ArgumentException(
                    $"Unsupported notification type: {notificationType}",
                    nameof(notificationType));
        }
    }
}

INotification emailNotification = NotificationFactory.CreateNotification("email");
emailNotification.Send("Hello via email!");

INotification smsNotification = NotificationFactory.CreateNotification("sms");
smsNotification.Send("Hello via SMS!");

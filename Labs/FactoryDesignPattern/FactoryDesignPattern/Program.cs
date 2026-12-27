
using FactoryDesignPattern;

Application app = new Application();

app.SendNotification(new SmsNotificationFactory(), "Hello via SMS!");

app.SendNotification(new EmailNotificationFactory(), "Hello via Email!");

app.SendNotification(new PushNotificationFactory(), "Hello via Push Notification!");

app.SendNotification(new WhatsAppNotificationFactory(), "Hello via WhatsApp!");

app.SendNotification(new InAppNotificationFactory(), "Hello via In-App Notification!");

app.SendNotification(new SlackNotificationFactory(), "Hello via Slack!");

app.SendNotification(new SmsNotificationFactory(), "Hello via SMS again!");
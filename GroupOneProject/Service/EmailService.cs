using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace GroupOneProject.Service;

public class EmailService(IConfiguration configuration)
{
    public virtual bool SendEmail(string email, string subject, string body)
    {
        var settings = configuration.GetSection("Email");
        var host = settings["Host"];
        var sender = settings["Sender"];
        var username = settings["Username"];
        var password = settings["Password"];
        if (string.IsNullOrWhiteSpace(host) || string.IsNullOrWhiteSpace(sender) ||
            string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) ||
            !int.TryParse(settings["Port"], out var port) || port < 1 || port > 65535)
            return false;

        using var client = new SmtpClient { Timeout = 10000 };
        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Campus Achievement System", sender));
            message.To.Add(MailboxAddress.Parse(email));
            message.Subject = subject;
            message.Body = new TextPart("plain") { Text = body };
            client.Connect(host, port, SecureSocketOptions.StartTls);
            client.Authenticate(username, password);
            client.Send(message);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Reward email delivery failed ({ex.GetType().Name}).");
            return false;
        }

        // Once the server accepts the message, a failed goodbye does not undo delivery.
        try { client.Disconnect(true); }
        catch (IOException) { }
        catch (MailKit.ProtocolException) { }
        return true;
    }
}

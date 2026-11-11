namespace GroupOneProject.Service;

using Microsoft.Extensions.Configuration;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

public class EmailService
{
    private readonly IConfiguration _configuration;

    public EmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }
    
    public bool SendEmail(string email, string subject, string body)
    {
        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("Campus Achievement System", _configuration["Email:Sender"]));
            message.To.Add(MailboxAddress.Parse(email));
            message.Subject = subject;
            message.Body = new TextPart("html")
            {
                Text = body
            };
            
            using var client = new SmtpClient();
            int port = int.Parse(_configuration["Email:Port"]);
            string host = _configuration["Email:Host"];
            client.Connect(host, port, SecureSocketOptions.StartTls);
            string username = _configuration["Email:username"];
            string password = _configuration["Email:password"];
            client.Authenticate(username, password);
            client.Send(message);
            client.Disconnect(true);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
            return false;
        }

        return true;
    }
}
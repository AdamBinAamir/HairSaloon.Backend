namespace HairSaloon.Http.Email;

public class EmailSender : IEmailSender
{
    private readonly EmailSetting emailSetting;

    public EmailSender(IOptions<EmailSetting> options)
    {
        emailSetting = options.Value;
    }
    public async Task SendAsync(List<string> recepients, string subject, string body, bool isHtml = true)
    {
        var message = new MimeMessage();

        foreach (var recepient in recepients)
        {
            message.To.Add(new MailboxAddress(recepient, recepient));
        }

        var builder = new BodyBuilder();
        
        if (isHtml)
            builder.HtmlBody = body;
        else
            builder.TextBody = body;

        message.Body = builder.ToMessageBody();
        message.From.Add(new MailboxAddress(emailSetting.From, emailSetting.From));
        message.Subject = subject;

        using (var client = new SmtpClient(new ProtocolLogger(Console.OpenStandardOutput())))
        {

            await client.ConnectAsync(emailSetting.Host, emailSetting.Port, SecureSocketOptions.Auto);
            await client.AuthenticateAsync(emailSetting.From, emailSetting.Password);

            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}

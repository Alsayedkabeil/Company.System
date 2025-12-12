using Microsoft.Extensions.Options;
using MimeKit;

namespace Company.Pro.PL.Settings
{
    public class EmailService : IEmailService
    {
        private readonly MailSettings _mailSettings;
        public EmailService(IOptions<MailSettings> options)
        {
            _mailSettings = options.Value;
        }
        public bool SendEmail(Helpers.Email email)
        {
            //1. Create the email message

          
            var message = new MimeMessage
            {
                Subject = email.Subject,
                Sender = MailboxAddress.Parse(_mailSettings.Email)
            };
            message.To.Add(MailboxAddress.Parse(email.TO));
            message.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.Email));
            var builder = new BodyBuilder()
            {

                TextBody = email.Body
            };
            message.Body = builder.ToMessageBody();
            //2. Create the SMTP client
            using var smtp = new MailKit.Net.Smtp.SmtpClient();

            //3.Connect to the SMTP server
            //SSl or TLS

            smtp.Connect(_mailSettings.Host, _mailSettings.Port, MailKit.Security.SecureSocketOptions.StartTls);
            //4.Authenticate with the SMTP server
            smtp.Authenticate(_mailSettings.Email, _mailSettings.Password);
            //5.send the email 
            smtp.Send(message);
            //6.Disconnect from the SMTP server
            smtp.Disconnect(true);
            return true;
        }
    }
}


using Company.Pro.PL.Settings;
using Microsoft.Extensions.Options;
using Microsoft.Identity.Client;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using MimeKit;
using NuGet.Protocol.Plugins;
using System.Net;
using System.Net.Mail;

namespace Company.Pro.PL.Helpers
{
    public  class EmailSetting
    {
        public static bool SendEmail(Email email)
        {
            // Send Email Logic Here:
            // Mail Server : Gmail
            // Protocol : SMTP => Simple Mail Transfer Protocol
            // Port : 587 TLS
            // Password : vkrwlhddgzfgkuzr

            try
            {
                var client = new SmtpClient("smtp.gmail.com", 587); // Gmail SMTP Server
                client.EnableSsl = true; // To Encrypt Data
                client.Credentials = new NetworkCredential("kabeilsayed@gmail.com", "vkrwlhddgzfgkuzr"); // Sender Email + Password
                client.Send("kabeilsayed@gmail.com", email.TO, email.Subject, email.Body);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

    }
}

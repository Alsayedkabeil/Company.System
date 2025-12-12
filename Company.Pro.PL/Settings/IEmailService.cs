using Company.Pro.PL.Helpers;

using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages.Manage;
using MimeKit;
using System.Net.Mail;

namespace Company.Pro.PL.Settings
{
    public interface IEmailService
    {
        bool SendEmail(Helpers.Email email);

        
    }
}
   
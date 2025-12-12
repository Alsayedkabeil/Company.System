using Twilio.Rest.Api.V2010.Account;

namespace Company.Pro.PL.Settings
{
    public interface ISMSService
    {

        MessageResource SendSms(string toPhoneNumber, string message);






    }
}

using Microsoft.Extensions.Options;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

//namespace Company.Pro.PL.Settings
//{
//    public class SMSService : ISMSService
//    {

//        private readonly TwilioSetings _twilioSetings;
//        public SMSService(IOptions<TwilioSetings> options)
//        {
//            _twilioSetings = options.Value;
//        }

//        public MessageResource SendSms(string toPhoneNumber, string message)
//        {
//            Twilio.TwilioClient.Init(_twilioSetings.AccountSID,_twilioSetings.AuthToken);
//            MessageResource result =  MessageResource.Create(
//                body: message,
//                from: new Twilio.Types.PhoneNumber(_twilioSetings.FromPhoneNumber),
//                to: new Twilio.Types.PhoneNumber(toPhoneNumber)
//            );
//            return result;

//        }


//    }
//}



namespace Company.Pro.PL.Settings
{
    public class SMSService : ISMSService
    {
        private readonly TwilioSetings _twilioSettings;

        public SMSService(IOptions<TwilioSetings> options)
        {
            _twilioSettings = options.Value ?? throw new ArgumentNullException(nameof(options));
        }

        public MessageResource SendSms(string toPhoneNumber, string message)
        {
            

            // Validate config
            if (string.IsNullOrWhiteSpace(_twilioSettings.AccountSID) ||
                string.IsNullOrWhiteSpace(_twilioSettings.AuthToken) ||
                string.IsNullOrWhiteSpace(_twilioSettings.FromPhoneNumber))
            {
                throw new InvalidOperationException("Twilio settings are missing or invalid.");
            }

            // Validate TO
            if (string.IsNullOrWhiteSpace(toPhoneNumber))
                throw new ArgumentException("Destination phone number is required.", nameof(toPhoneNumber));

            // Normalize
            toPhoneNumber = NormalizeNumber(toPhoneNumber);
            var from = NormalizeNumber(_twilioSettings.FromPhoneNumber);

            if (!toPhoneNumber.StartsWith("+"))
                throw new ArgumentException("Phone number must start with + and country code (E.164 format).");

            // Init Twilio
            TwilioClient.Init(_twilioSettings.AccountSID, _twilioSettings.AuthToken);

            // Create message
            var result = MessageResource.Create(
                body: message,
                from: new PhoneNumber(from),
                to: new PhoneNumber(toPhoneNumber)
            );

            return result;
        }

        private string NormalizeNumber(string number)
        {
            return string.Concat(number.Where(c => char.IsDigit(c) || c == '+'));
        }
    }
}

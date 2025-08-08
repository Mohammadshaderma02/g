namespace GuestCheckout.Models
{
    public class ServiceManager
    {
        private int _CMSChannel = 138;
        private MobileApps.MobileAppsServiceSoapClient _Client;
        public ServiceManager()
        {
            _Client = new MobileApps.MobileAppsServiceSoapClient(MobileApps.MobileAppsServiceSoapClient.EndpointConfiguration.MobileAppsServiceSoap);
        }

        public MobileApps.BTLPromotions[] GetAvailableBTL(string msisdn)
        {
            try
            {
                return _Client.GetAvailableBTLPromotions(msisdn, _CMSChannel.ToString());
            }
            catch
            {
            }
            return null;
        }
        public MobileApps.PaymentGenerateToken079Response PaymentGenerateToken079(string MSISDN, string BTL_ID)
        {
            try
            {
                var request = new MobileApps.PaymentGenerateToken079Request { MSISDN = MSISDN, BTL_ID = BTL_ID, SystemID = _CMSChannel, DeviceType = "Unknown", LanguageID = "1" };
                return _Client.PaymentGenerateToken079(request);
            }
            catch
            {
            }
            return null;
        }
        public MobileApps.TokenResultsResponse CheckTokenStatus079(string TokenID, string MSISDN)
        {
            try
            {
                var request = new MobileApps.CheckTokenStatus079Request { TokenID = TokenID, MSISDN = MSISDN, SystemID = _CMSChannel, LanguageID = "1" };

                return _Client.CheckTokenStatus079(request);
            }
            catch
            {
            }
            return null;
        }
        public string GetMSISDNByRecontractingUserToken(string Token)
        {
            try
            {
                return _Client.GetMSISDNByRecontractingUserToken(Token);
            }
            catch
            {
            }
            return null;
        }

    }
}

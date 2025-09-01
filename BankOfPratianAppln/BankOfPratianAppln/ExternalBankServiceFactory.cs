namespace BankOfPratianAppln
{
    /// <summary>
    /// Factory for creating external bank services.
    /// </summary>
    public class ExternalBankServiceFactory
    {
        private static ExternalBankServiceFactory instance;
        private Dictionary<string, IExternalBankService> serviceBankPool;

        private ExternalBankServiceFactory()
        {
            serviceBankPool = new Dictionary<string, IExternalBankService>
            {
                {"ICICI", new ICICIBankService()},
                {"CITI", new CITIBankService()}
            };
        }

        public static ExternalBankServiceFactory GetInstance()
        {
            if (instance == null)
            {
                instance = new ExternalBankServiceFactory();
            }
            return instance;
        }

        public IExternalBankService CreateExternalBankService(string bankCode)
        {
            if (serviceBankPool.TryGetValue(bankCode, out IExternalBankService service))
            {
                return service;
            }
            throw new ArgumentException($"Unsupported bank code: {bankCode}");
        }
    }
}
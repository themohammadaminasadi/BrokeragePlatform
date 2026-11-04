namespace BrokeragePlatform.Api.ViewModels.Market
{
    public class AddMarketRequest
    {

        public string Code { get; private set; }

        public string Name { get; private set; }

        public bool IsActive { get; private set; }

    }
}

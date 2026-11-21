namespace BrokeragePlatform.Api.Dtos
{
    public class CheckSymbolEligibilityRequest
    {
        public string Code { get; set; }
        public decimal Price { get; set; }
    }
}

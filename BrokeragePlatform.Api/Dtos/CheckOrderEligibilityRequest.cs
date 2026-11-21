namespace BrokeragePlatform.Api.Dtos
{
    public class CheckOrderEligibilityRequest
    {
        public Guid InvestorId { get; set; }

        public Guid TradinAccountId { get; set; }
    }
}

namespace BrokeragePlatform.Api.Dtos
{
    public class CheckWalletForRegisterOrderRequest
    {
        
        public Guid InvestorId { get; set; }

        public Guid TradinAccountId { get; set; }
    }
}

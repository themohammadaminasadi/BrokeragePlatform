namespace BrokeragePlatform.Api.Dtos
{
    public class ReserveWalletRequest
    {
        public decimal Price { get; set; }
        public decimal Quantity { get; set; }

        public decimal OrderPrice { get; set; }

        public Guid InvestorId { get; set; }

        
    }
}

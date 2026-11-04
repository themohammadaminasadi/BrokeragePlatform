namespace BrokeragePlatform.Api.Dtos
{
    public class AddLegalInvestorResponse
    {
        public string CompanyName { get; set; }
        public string NationalIdentifier { get; set; }

        public string? RegisterationNumber { get; set; }
    }
}

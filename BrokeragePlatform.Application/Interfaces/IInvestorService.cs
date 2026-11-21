using BrokeragePlatform.Domain.Entities.Investors;
using BrokeragePlatform.Application.Dtos.Investor;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.Application.Interfaces
{
    public interface IInvestorService
    {
        Task<string> Add(IndividualInvestor investor);
        Task<Investor> Get(Guid id);
        Task<bool> Active(Guid id);
        Task<bool> DeActive(Guid id);
        Task<Investor> AddLegalInvestor(AddLegal investor);
        Task<Investor> AddIndividualInvestor(AddIndividual investor);
        Task<List<IndividualInvestor>> GetAllIndividuals();
        Task<List<LegalInvestor>> GetAllLegals();
        Task<List<Investor>> GetAll();
        Task<bool> Delete(Guid id);

        Task<bool> ExistsInvestor(Guid id);

        Task<bool> IsActive(Guid id);

    }
}

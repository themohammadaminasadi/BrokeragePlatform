using Asp.Versioning;
using BrokeragePlatform.Api.Dtos;
using BrokeragePlatform.Application.Interfaces;
using BrokeragePlatform.Domain.Entities.Investors;
using BrokeragePlatform.Application.Dtos.Investor;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using System;
using Microsoft.AspNetCore.Authorization;

namespace BrokeragePlatform.Api.Controllers
{
    [ApiController]
    [ApiVersion(1)]
    [ApiVersion(2)]
    [Route("v{v:apiVersion}/[controller]/[action]")]
    public class InvestorController : ControllerBase
    {
        private IInvestorService _investorService;
        public InvestorController(IInvestorService investorService)
        {
            _investorService = investorService;
        }
        
        [MapToApiVersion(1)]
        [HttpPost]
        public IActionResult AddIndividual([FromBody] AddIndividualInvestorRequest dto) 
        {
            var i = 
                new IndividualInvestor(Guid.NewGuid(),dto.firstName,dto.lastName,dto.nationalCode);
            var result = _investorService.Add(i);

            return Ok(new AddIndiviualInvestorResponse
            {
                firstName = dto.firstName,
                lastName = dto.lastName,
                nationalCode = dto.nationalCode
            });
        }

        [MapToApiVersion(2)]
        [HttpPost]
        public IActionResult AddIndividualv2([FromBody] AddIndividualInvestorRequest dto)
        {
            var i = new Application.Dtos.Investor.AddIndividual
            {
                FirstName = dto.firstName,
                LastName = dto.lastName,
                NationalCode = dto.nationalCode,
            };

            var result = _investorService.AddIndividualInvestor(i);

            return Ok(new AddIndiviualInvestorResponse
            {
                firstName = dto.firstName,
                lastName = dto.lastName,
                nationalCode = dto.nationalCode
            });
        }

        [Authorize]
        [MapToApiVersion(1)]
        [HttpPost()]
        public async Task<IActionResult> AddLegal([FromBody] AddLegalInvestorRequest dto)
        {
            var legal = new AddLegal
            {
                CompanyName = dto.CompanyName,
                NationalIdentifier = dto.NationalIdentifier,
                RegisterationNumber = dto.RegisterationNumber,
            };

            var result = await _investorService.AddLegalInvestor(legal);

            return Ok(result);
        }


        [MapToApiVersion(1)]
        [HttpGet]
        public IActionResult Get(Guid id)
        {
            var i =  _investorService.Get(id);
            
            return Ok(i);
        }
        
        [MapToApiVersion(1)]
        [HttpPut]
        public IActionResult Active(Guid id) 
        {
            var i = _investorService.Active(id);
            return Ok(i);
        }
        
        [MapToApiVersion(1)]
        [HttpPut]
        public IActionResult DeActive(Guid id)
        {
            var i = _investorService.DeActive(id);
            return Ok(i);
        }
        
        [MapToApiVersion(1)]
        [HttpDelete]
        public IActionResult Delete(Guid id) 
        {
            var i = _investorService.Delete(id);
            return Ok(i);
        }

        [DisableCors]
        [MapToApiVersion(1)]
        [HttpGet]
        public IActionResult GetAll()
        {
            var i = _investorService.GetAll();
            return Ok(i);
        }
    }
}

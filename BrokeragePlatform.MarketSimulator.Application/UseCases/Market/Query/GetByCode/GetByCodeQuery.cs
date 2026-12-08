using BrokeragePlatform.MarketSimulator.Application.Common.Wrappers;
using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.MarketSimulator.Application.UseCases.Market.Query.GetByCode
{
    public class GetByCodeQuery : IRequest<Result>
    {
        public string Code { get; set; }
    }
}

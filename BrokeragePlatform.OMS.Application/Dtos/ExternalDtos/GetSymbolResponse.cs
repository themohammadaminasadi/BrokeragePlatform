using System;
using System.Collections.Generic;
using System.Text;

namespace BrokeragePlatform.OMS.Application.Dtos.ExternalDtos
{
    public class GetSymbolResponse
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Code { get; set; }

        public int MarketId { get; set; }
        public string Market { get; set; }

        public string Status { get; private set; }

    }
}

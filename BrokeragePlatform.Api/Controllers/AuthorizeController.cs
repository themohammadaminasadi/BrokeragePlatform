using Asp.Versioning;
using BrokeragePlatform.Application.Interfaces.Order;
using MediatR;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BrokeragePlatform.Api.Controllers
{
    [ApiController]
    [ApiVersion(1)]
    [ApiVersion(2)]
    [Route("v{v:apiVersion}/[controller]/[action]")]
    public class AuthorizeController : Controller
    {
        private readonly ISender _sender;
        public AuthorizeController(ISender sender)
        {
            
            _sender = sender;
        }
        public IActionResult Login(string username, string password , CancellationToken ct)
        {
            string token = string.Empty;
            DateTime? expirationDate = null;    
            return Ok();
        }
    }
}

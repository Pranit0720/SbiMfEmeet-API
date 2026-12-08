using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.PrefixMaster;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.PrefixMaster;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PrefixController : ControllerBase
    {
        private readonly PrefixComponent _prefixComponent;

        public PrefixController(PrefixComponent prefixComponent)
        {
            _prefixComponent = prefixComponent;
        }

        // GET: api/Prefix
        [HttpGet]
        public async Task<IActionResult> GetAllPrefixes()
        {
            // Call business component
            var result = await _prefixComponent.GetAllPrefixesAsync();

            // Wrap result in ApiResponse
            var apiResponse = new ApiResponse<List<PrefixDTO>>
            {
                IsSuccess = result.Item1,
                Message = result.Item2,
                Data = result.Item3
            };

            if (!apiResponse.IsSuccess)
                return NotFound(apiResponse);

            return Ok(apiResponse);
        }
    }
}

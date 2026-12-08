using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Common;

namespace SBIMF.eMeeting.API.Controllers
{
    [AllowAnonymous]
    [Route("api/[controller]")]
    [ApiController]
    public class CommonController : ControllerBase
    {
        private readonly CommonComponent _encryption;

        public CommonController(CommonComponent encryption)
        {
            _encryption = encryption;
        }


        [HttpPost("encrypt/text")]
        public IActionResult EncryptTextDSE([FromBody] string input)
        {
            var result = _encryption.EncryptText(input);
            return Ok(result);
        }

        [HttpPost("decrypt/text")]
        public IActionResult Decrypt3Des([FromBody] string input)
        {
            var result = _encryption.DecryptText(input);
            return Ok(result);
        }

        [HttpPost("encrypt/connectionstring")]
        public IActionResult EncryptAes([FromBody] string input)
        {
            var result = _encryption.EncryptCOnnectionString(input);
            return Ok(result);
        }

        [HttpPost("decrypt/connectionstring")]
        public IActionResult DecryptAes([FromBody] string input)
        {
            var result = _encryption.DecryptConnectionString(input);
            return Ok(result);
        }

    }
}

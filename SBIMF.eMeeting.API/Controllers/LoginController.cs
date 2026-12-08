using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Login;
using SBIMF.eMeeting.DTO.Login;
using SBIMF.eMeeting.Interface.Login;
using System;

namespace SBIMF.eMeeting.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly UserAuthComponent _userAuthComponent;
        private readonly IValidator<UserAuthRequestDTO> _userAuthValidator;


        public LoginController(UserAuthComponent userAuthComponent, IValidator<UserAuthRequestDTO> userAuthValidator)
        {
            _userAuthComponent = userAuthComponent;
            _userAuthValidator = userAuthValidator;
        }

        [AllowAnonymous]
        [HttpPost("UserLogin")]
        public async Task<ActionResult> UserLogin([FromBody] UserAuthRequestDTO userAuthRequestDTO)
        {

            var validationResult = await _userAuthValidator.ValidateAsync(userAuthRequestDTO);

            if (!validationResult.IsValid)
            {
                // Collect all error messages
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
                string combinedMessage = string.Join(Environment.NewLine, errors);

                // Return bad request with errors (or any format your frontend expects)
                return Ok(new
                {
                    IsSuccess = false,
                    Message = combinedMessage,
                    
                });
            }



            var tuple = await _userAuthComponent.UserLogin(userAuthRequestDTO);
            bool isSuccess = tuple.Item1;
            string message = tuple.Item2;
            UserDetailDTO userDetailDTO = tuple.Item3;

            if (isSuccess)
            {
                //var getToken = "dddd";
                //var getToken = TokenBuilder.CreateJsonWebTokenAdmin(adminDetail, _jwtSettings.Audience, _jwtSettings.Issuer, Guid.NewGuid(), DateTime.UtcNow.AddMinutes(Convert.ToInt32(_jwtSettings.ExpiryMinutes)));

                return Ok(new
                {
                    IsSuccess = isSuccess,
                    Message = message,
                    //Token = getToken,
                    UserDetail = userDetailDTO,
                    RoleDetail = tuple.Item4
                });
            }

            return Ok(new
            {
                IsSuccess = isSuccess,
                Message = message,

            });
        }
        [HttpGet("getEntityByUserId")]
        public async Task<ActionResult> getEntityByUserId(Guid userId)
        {
            var result = await _userAuthComponent.GetEntityIdsByUserId(userId);

            if (result.Item1)
            {
                //var getToken = "dddd";
                //var getToken = TokenBuilder.CreateJsonWebTokenAdmin(adminDetail, _jwtSettings.Audience, _jwtSettings.Issuer, Guid.NewGuid(), DateTime.UtcNow.AddMinutes(Convert.ToInt32(_jwtSettings.ExpiryMinutes)));

                return Ok(new
                {
                    IsSuccess = result.Item1,
                    Message = result.Item2,
                    data = result.Item3
                });
            }

            return Ok(new
            {
                IsSuccess = result.Item1,
                Message = result.Item2

            });

        }


        [HttpPost("ChangePassword")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangeUserPasswordRequest request)
        {
            var result = await _userAuthComponent.ChangeUserPasswordAsync(request);

            if (!result.Item1)
                return Ok(new { IsSuccess = result.Item1, Message = result.Item2 });

            return Ok(new { IsSuccess = result.Item1, Message = result.Item2 });
        }


        [HttpPost("ForgotPasword")]
        public async Task<IActionResult> ExecuteOtp([FromBody] UserOtpRequestDto request)
        {
            var result = await _userAuthComponent.ExecuteOtpAsync(request);

            if (!result.Item1)
                return Ok(new { IsSuccess = result.Item1, Message = result.Item2 });

            return Ok(new { IsSuccess = result.Item1, Message = result.Item2 , Data = result.Item3});
        }


    }
}

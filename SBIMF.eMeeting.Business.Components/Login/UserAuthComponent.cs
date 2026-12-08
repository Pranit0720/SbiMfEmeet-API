using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Login;
using SBIMF.eMeeting.DTO.Master.EntityMaster;
using SBIMF.eMeeting.DTO.Master.UserMaster;
using SBIMF.eMeeting.Interface;
using SBIMF.eMeeting.Interface.Login;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Business.Components.Login
{
    public class UserAuthComponent
    {
        private readonly IUserAuthRepository _userAuthRepository;
        private readonly IRoleMasterRepository _roleMasterRepository;
        private readonly IConfiguration _configuration;
        private readonly CommonComponent _commoncomponent;
        private readonly IValidator<UserAuthRequestDTO> _validator;

        public UserAuthComponent(IUserAuthRepository userAuthRepository, IConfiguration configuration, IRoleMasterRepository roleMasterRepository, CommonComponent commoncomponent, IValidator<UserAuthRequestDTO> validator)
        {
            _userAuthRepository = userAuthRepository;
            _configuration = configuration;
            _roleMasterRepository = roleMasterRepository;
            _commoncomponent = commoncomponent;
            _validator = validator;
        }
        public async Task<Tuple<bool, string, UserDetailDTO?, RoleDto?>> UserLogin(UserAuthRequestDTO userAuthRequestDTO)
        {
            // Validate request
            var validationResult = _validator.Validate(userAuthRequestDTO);
            if (!validationResult.IsValid)
            {
                var errors = validationResult.Errors.Select(e => e.ErrorMessage).Distinct();
                return new Tuple<bool, string, UserDetailDTO?, RoleDto?>(false, string.Join(", ", errors), null, null);
            }

            _commoncomponent.EncryptOnlyStringFields(userAuthRequestDTO);

            var userdetails = await _userAuthRepository.UserLogin(userAuthRequestDTO);
            _commoncomponent.DecryptOnlyStringFields(userdetails.Item3);

            if (userdetails.Item1 == true)
            {
                var roleDetail = await _roleMasterRepository.GetRolesByUserIdAsync(userdetails.Item3.UserId);
                if (roleDetail.Item1 == false)
                {
                    return new Tuple<bool, string, UserDetailDTO?, RoleDto?>(roleDetail.Item1, roleDetail.Item2, null, null);

                }
                _commoncomponent.DecryptOnlyStringFields(roleDetail.Item3);

                var tokenHandler = new JwtSecurityTokenHandler();
                var key = Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]);

                var tokenDescriptor = new SecurityTokenDescriptor
                {
                    Subject = new ClaimsIdentity(new[]
                    {
                        new Claim("UserName", userdetails.Item3.UserName),
                        new Claim("UserId",userdetails.Item3.UserId.ToString()),
                        new Claim("Email", userdetails.Item3.Email ?? string.Empty),
                        new Claim("roleId", roleDetail.Item3?.RollId.ToString()),
                        new Claim(ClaimTypes.Role, roleDetail.Item3?.RollName ?? ""),
                        new Claim("IsMaker", userdetails.Item3.IsMaker.ToString().ToLower())

                    }),
                    Expires = DateTime.UtcNow.AddHours(2),
                    Issuer = _configuration["Jwt:Issuer"],
                    Audience = _configuration["Jwt:Audience"],

                    SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(key),
                    SecurityAlgorithms.HmacSha256Signature
                    )
                };

                var token = tokenHandler.CreateToken(tokenDescriptor);
                userdetails.Item3.Token = tokenHandler.WriteToken(token);
                var encryptedToken=_commoncomponent.EncryptText(userdetails.Item3.Token);

                var UpdateToken = await _userAuthRepository.UpdateToken(userdetails.Item3.UserId, encryptedToken);
                if (UpdateToken.Item1 == false)
                {
                    return new Tuple<bool, string, UserDetailDTO?, RoleDto?>(UpdateToken.Item1, UpdateToken.Item2, null, null);
                }

                return new Tuple<bool, string, UserDetailDTO?, RoleDto?>(userdetails.Item1, userdetails.Item2, userdetails.Item3,roleDetail.Item3);
            }
            else
            {
                return new Tuple<bool, string, UserDetailDTO?,RoleDto?>(userdetails.Item1, userdetails.Item2,null,null);
            }
        }


        public async Task<Tuple<bool, string, List<UserEntityDto>?>> GetEntityIdsByUserId(Guid userId)
        {
            var result = await _userAuthRepository.GetEntityIdsByUserIdAsync(userId);
            if (!result.Item1)
            {
                return new Tuple<bool, string, List<UserEntityDto>?>(result.Item1, result.Item2, null);
            }
            _commoncomponent.DecryptOnlyStringFields(result.Item3);

            return new Tuple<bool, string, List<UserEntityDto>?>(result.Item1, result.Item2, result.Item3);
        }


        public async Task<Tuple<bool, string>> ChangeUserPasswordAsync(ChangeUserPasswordRequest request)
        {
            var input = _commoncomponent.EncryptOnlyStringFields(request);
            var result =  await _userAuthRepository.ChangeUserPasswordAsync(input);
            return new Tuple<bool, string>(result.Item1, result.Item2);

        }



        public async Task<Tuple<bool,string,string?>> ExecuteOtpAsync(UserOtpRequestDto request)
        {
            //if (request.Action != "Generate" && request.Action != "Verify")
            //    return new UserOtpResponseDto { IsSuccess = false, Message = "Invalid Action" };

            //if (request.Action == "Verify" && string.IsNullOrWhiteSpace(request.OTP))
            //    return new UserOtpResponseDto { IsSuccess = false, Message = "OTP is required for verification" };

            return await _userAuthRepository.ExecuteOtpAsync(request);
        }


    }
}

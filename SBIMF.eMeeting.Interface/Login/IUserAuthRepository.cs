using SBIMF.eMeeting.DTO.Login;
using SBIMF.eMeeting.DTO.Master.UserMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Interface.Login
{
    public interface IUserAuthRepository
    {
        Task<Tuple<bool, string, UserDetailDTO?>> UserLogin(UserAuthRequestDTO userAuthRequestDTO);
        Task<Tuple<bool, string>> UpdateToken(Guid userId, string token);
        Task<Tuple<bool, string, List<UserEntityDto>?>> GetEntityIdsByUserIdAsync(Guid userId);

        Task<Tuple<bool,string>> ChangeUserPasswordAsync(ChangeUserPasswordRequest request);

        Task<Tuple<bool,string,string>> ExecuteOtpAsync(UserOtpRequestDto request);
    }
}

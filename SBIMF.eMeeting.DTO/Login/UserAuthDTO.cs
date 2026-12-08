using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Login
{
    public class UserAuthDTO
    {

    }
    public class UserAuthRequestDTO
    {
        public string userName { get; set; }
        public string password { get; set; }
    }
    public class UserDetailDTO
    {
        public Guid UserId { get; set; }        
        public string FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string UserName { get; set; }
        public bool IsMaker { get; set; }
        public DateTime? LastLoginAttemptOn { get; set; }
        public int WrongPasswordAttempt { get; set; }
        public string? Token { get; set; }

    }


    public class ChangeUserPasswordRequest
    {
        public Guid UserId { get; set; }
        public string OldPassword { get; set; } = null!;
        public string NewPassword { get; set; } = null!;
    }



    public class UserOtpRequestDto
    {
        public Guid UserId { get; set; }
        public string Action { get; set; } = "";  // "Generate" or "Verify"
        public string? OTP { get; set; }           // Required for "Verify"
    }

}

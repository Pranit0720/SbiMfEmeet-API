using FluentValidation;
using SBIMF.eMeeting.DTO.Login;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Infra.Helper.Validations
{
    public class UserAuthRequestDTOValidator : AbstractValidator<UserAuthRequestDTO>
    {
        public UserAuthRequestDTOValidator()
        {
            RuleFor(x => x.userName)
                .NotEmpty().WithMessage("UserName is required")
                .Matches("^[a-zA-Z][a-zA-Z0-9]*$").WithMessage("Invalid Input")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");


            RuleFor(x => x.password)
                .NotEmpty().WithMessage("Password is required")
                .Matches(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[@$!%*?&])[A-Za-z\d@$!%*?&]{8,}$")
                .WithMessage("Invalid Input")
                .Must((dto, password) => !string.Equals(password, dto.userName, StringComparison.OrdinalIgnoreCase))
                .WithMessage("Invalid Input")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");

        }
    }
}

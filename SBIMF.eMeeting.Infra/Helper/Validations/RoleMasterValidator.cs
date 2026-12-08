using FluentValidation;
using SBIMF.eMeeting.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Infra.Helper.Validations
{
    public class CreateRoleNameValidator : AbstractValidator<InsertRollDto>
    {
        public CreateRoleNameValidator()
        {
            RuleFor(x => x.RollName)
           .NotEmpty().WithMessage("Role Name is required.")
           .MaximumLength(50).WithMessage("Role Name cannot exceed 50 characters.")
           .Matches(@"^[a-zA-Z0-9\s]*$").WithMessage("Only alphanumeric characters and spaces are allowed.")
           .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");
        }

    }


    public class UpdateRoleNameValidator : AbstractValidator<UpdateRollDto>
    {
        public UpdateRoleNameValidator()
        {
            RuleFor(x => x.RollName)
           .NotEmpty().WithMessage("Role Name is required.")
           .MaximumLength(50).WithMessage("Role Name cannot exceed 50 characters.")
           .Matches(@"^[a-zA-Z0-9\s]*$").WithMessage("Only alphanumeric characters and spaces are allowed.")
           .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");
        }

    }



}

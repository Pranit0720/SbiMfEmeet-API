using FluentValidation;
using SBIMF.eMeeting.DTO.Master.EntityMaster;
using SBIMF.eMeeting.DTO.Master.ForumMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Infra.Helper.Validations
{
    public class CreateFormDtoValidator : AbstractValidator<ForumFormDto>
    {
        public CreateFormDtoValidator()
        {
            RuleFor(x => x.ForumName)
            .NotEmpty().WithMessage("Forum Name is required.")
            .MaximumLength(100).WithMessage("Forum Name cannot exceed 100 characters.")
            .Matches(@"^[a-zA-Z0-9\s]*$").WithMessage("Only alphanumeric characters and spaces are allowed.")
            .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");

            RuleFor(x => x.ForumShortName)
                //.NotEmpty().WithMessage("Forum Short Name is required.")
                .MaximumLength(20).WithMessage("Forum Short Name cannot exceed 20 characters.")
                .Matches(@"^[a-zA-Z0-9\s]*$").WithMessage("Only alphanumeric characters and spaces are allowed.")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");


        }
    }

    public class UpdateFormDtoValidator : AbstractValidator<ForumUpdateFormDto>
    {
        public UpdateFormDtoValidator()
        {
            RuleFor(x => x.ForumName)
            .NotEmpty().WithMessage("Forum Name is required.")
            .MaximumLength(100).WithMessage("FOrum Name cannot exceed 100 characters.")
            .Matches(@"^[a-zA-Z0-9\s]*$").WithMessage("Only alphanumeric characters and spaces are allowed.")
            .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");

            RuleFor(x => x.ForumShortName)
                //.NotEmpty().WithMessage("Forum Short Name is required.")
                .MaximumLength(20).WithMessage("Forum Short Name cannot exceed 20 characters.")
                .Matches(@"^[a-zA-Z0-9\s]*$").WithMessage("Only alphanumeric characters and spaces are allowed.")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");

        }
    }


}

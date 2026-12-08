using FluentValidation;
using SBIMF.eMeeting.DTO.Master.EntityMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Infra.Helper.Validations
{
    // create entity
    public class EntityFormDtoValidator : AbstractValidator<EntityFormDto>
    {
        public EntityFormDtoValidator()
        {
            RuleFor(x => x.EntityName)
            .NotEmpty().WithMessage("Entity Name is required.")
            .MaximumLength(100).WithMessage("Entity Name cannot exceed 100 characters.")
            .Matches(@"^[a-zA-Z0-9\s]*$").WithMessage("Only alphanumeric characters and spaces are allowed.")
            .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");

            RuleFor(x => x.EntityShortName)
                .NotEmpty().WithMessage("Entity Short Name is required.")
                .MaximumLength(20).WithMessage("Entity Short Name cannot exceed 20 characters.")
                .Matches(@"^[a-zA-Z0-9\s]*$").WithMessage("Only alphanumeric characters and spaces are allowed.")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");

            RuleFor(x => x.EntityLogo)
                .NotNull().WithMessage("Logo is required.");

        }
    }

    //update entity
    public class UpdateFormEntityDtoValidator : AbstractValidator<UpdateFormEntityDto>
    {
        public UpdateFormEntityDtoValidator()
        {

            RuleFor(x => x.EntityName)
              .NotEmpty().WithMessage("Entity Name is required.")
              .MaximumLength(100).WithMessage("Entity Name cannot exceed 100 characters.")
              .Matches(@"^[a-zA-Z0-9\s]*$").WithMessage("Only alphanumeric characters and spaces are allowed.")
              .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");

            RuleFor(x => x.EntityShortName)
                .NotEmpty().WithMessage("Entity Short Name is required.")
                .MaximumLength(20).WithMessage("Entity Short Name cannot exceed 20 characters.")
                .Matches(@"^[a-zA-Z0-9\s]*$").WithMessage("Only alphanumeric characters and spaces are allowed.")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");

            RuleFor(x => x.EntityLogo)
                .NotNull().WithMessage("Logo is required.");
        }

    }
}

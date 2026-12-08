using FluentValidation;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Master.EntityMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Infra.Helper.Validations
{
    public class BODCreateRequestDTOValidator : AbstractValidator<BODCreateRequestDTO>
    {
        public BODCreateRequestDTOValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Board Of dirctor Name cannot exceed 100 characters.")
                .Matches(@"^[a-zA-Z0-9\s]*$").WithMessage("Only alphanumeric characters and spaces are allowed.")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");

            RuleFor(x => x.Designation)
                .NotEmpty().WithMessage("Designation is required.")
                 .MaximumLength(150).WithMessage("Designation cannot exceed 150 characters.")
                .Matches(@"^[a-zA-Z0-9\s]*$").WithMessage("Only alphanumeric characters and spaces are allowed.")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");

            /*   RuleFor(x => x.Description)
                   .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.")
                   .When(x => !string.IsNullOrEmpty(x.Description));*/

            RuleFor(x => x.Photograph)
                    .NotNull().WithMessage("PhotoGraph is required.");

        }

    }


    public class BODUpdateRequestDTOValidator : AbstractValidator<BODUpdateRequestDTO>
    {
        public BODUpdateRequestDTOValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Board Of dirctor Name cannot exceed 100 characters.")
                .Matches(@"^[a-zA-Z0-9\s]*$").WithMessage("Only alphanumeric characters and spaces are allowed.")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");

            RuleFor(x => x.Designation)
                .NotEmpty().WithMessage("Designation is required.")
                 .MaximumLength(50).WithMessage("Designation cannot exceed 50 characters.")
                .Matches(@"^[a-zA-Z0-9\s]*$").WithMessage("Only alphanumeric characters and spaces are allowed.")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");

            /* RuleFor(x => x.Description)
                 .MaximumLength(500).WithMessage("Description cannot exceed 500 characters.")
                 .When(x => !string.IsNullOrEmpty(x.Description));*/

            RuleFor(x => x.Photograph)
                    .NotNull().WithMessage("PhotoGraph is required.");
        }

    }
}

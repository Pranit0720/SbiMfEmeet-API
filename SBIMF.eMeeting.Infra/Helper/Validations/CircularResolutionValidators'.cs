using FluentValidation;
using SBIMF.eMeeting.DTO.Transaction.Circular;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Infra.Helper.Validations
{
    public class InsertCircularResolutionRequestDtoValidator : AbstractValidator<InsertCircularResolutionRequestDto>
    {
        public InsertCircularResolutionRequestDtoValidator()
        {
            

            RuleFor(x => x.CircularTitle)
                .NotEmpty().WithMessage("Circular Title is required.")
                .MaximumLength(100).WithMessage("Circular Title cannot exceed 100 characters.")
                .Matches(@"^[a-zA-Z0-9\s]*$").WithMessage("Only alphanumeric characters and spaces are allowed.")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");

            RuleFor(x => x.CircularFile)
                .NotEmpty().WithMessage("Circular File is required.");

            RuleFor(x => x.CircularResolutionNumber)
                .Matches(@"^\d*$").WithMessage("Circular Resolution Number must contain numbers only.")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");

            RuleFor(x=> x.CircularUser)
                .NotEmpty().WithMessage("Circular user is required.");

        }

    }


    public class UpdateCircularResolutionRequestValidator : AbstractValidator<UpdateCircularResolutionRequest>
    {
        public UpdateCircularResolutionRequestValidator()
        {
   
            RuleFor(x => x.CircularTitle)
            .NotEmpty().WithMessage("Circular Title is required.")
            .MaximumLength(100).WithMessage("Circular Title cannot exceed 100 characters.")
            .Matches(@"^[a-zA-Z0-9\s]*$").WithMessage("Only alphanumeric characters and spaces are allowed.")
            .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");

            RuleFor(x => x.CircularFile)
                .NotEmpty().WithMessage("Circular File is required.");

            RuleFor(x => x.CircularResolutionNumber)
                .Matches(@"^\d*$").WithMessage("Circular Resolution Number must contain numbers only.")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");

            RuleFor(x => x.CircularImage)
             .NotEmpty().WithMessage("Circular user is required.");
        }

    }


}

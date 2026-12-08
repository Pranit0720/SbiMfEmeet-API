using FluentValidation;
using SBIMF.eMeeting.DTO.Transaction.Meeting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Infra.Helper.Validations
{
    public class MeetingCreateRequestDTOValidator : AbstractValidator<MeetingCreateRequestDTO>
    {
        public MeetingCreateRequestDTOValidator()
        {
            RuleFor(x => x.MeetingDate)
                .NotEmpty().WithMessage("Meeting Date is required.")
                .MaximumLength(10).WithMessage("Meeting Date cannot exceed 10 characters.")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Imvalid Input");


            RuleFor(x => x.MeetingVenue)
                .NotEmpty().WithMessage("Meeting Venue is required.")
                .MaximumLength(100).WithMessage("Meeting Venue ca   nnot exceed 100 characters.")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Imvalid Input");


            RuleFor(x => x.MeetingTime)
                .NotEmpty().WithMessage("Meeting Time is required.")
                .MaximumLength(5).WithMessage("Meeting Time cannot exceed 5 characters.")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Imvalid Input");


       
            RuleFor(x => x.MeetingNumber)
                .Matches(@"^\d*$").WithMessage("Meeting Number must contain numbers only.")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Imvalid Input");

        }

        private bool BeAValidGuid(Guid? guid)
        {
            return guid.HasValue && guid.Value != Guid.Empty;
        }

        private bool BeAValidGuidOrEmpty(Guid? guid)
        {
            return !guid.HasValue || guid.Value != Guid.Empty;
        }
    }

    public class MeetingUpdateRequestDTOValidator : AbstractValidator<MeetingUpdateRequestDTO>
    {
        public MeetingUpdateRequestDTOValidator()
        {
           /* RuleFor(x => x.MeetingId)
                .NotEmpty().WithMessage("Meeting Id is required.")
                .Must(BeAValidGuid).WithMessage("Meeting Id must be a valid GUID.");*/

            RuleFor(x => x.MeetingDate)
                .NotEmpty().WithMessage("Meeting Date is required.")
                .MaximumLength(10).WithMessage("Meeting Date cannot exceed 10 characters.");

            RuleFor(x => x.MeetingTime)
                .NotEmpty().WithMessage("Meeting Time is required.")
                .MaximumLength(5).WithMessage("Meeting Time cannot exceed 5 characters.");
/*
            RuleFor(x => x.ForumId)
                .NotEmpty().WithMessage("Forum Id is required.")
                .Must(BeAValidGuid).WithMessage("Forum Id must be a valid GUID.");
*/
           /* RuleFor(x => x.UpdatedBy)
                .NotEmpty().WithMessage("UpdatedBy is required.")
                .Must(BeAValidGuid).WithMessage("UpdatedBy must be a valid GUID.");*/

            RuleFor(x => x.MeetingVenue)
                .MaximumLength(200).WithMessage("Meeting Venue cannot exceed 200 characters.")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");

            RuleFor(x => x.MeetingNumber)
                .Matches(@"^\d*$").WithMessage("Meeting Number must contain numbers only.")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");
        }

        private bool BeAValidGuid(Guid guid)
        {
            return guid != Guid.Empty;
        }

        private bool BeAValidGuidOrEmpty(Guid? guid)
        {
            return !guid.HasValue || guid.Value != Guid.Empty;
        }
    }


}

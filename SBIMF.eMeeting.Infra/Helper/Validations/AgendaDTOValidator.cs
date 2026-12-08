using FluentValidation;
using SBIMF.eMeeting.DTO.Transaction.MasterAgenda;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Infra.Helper.Validations
{
    public class AgendaCreateRequestDTOValidator : AbstractValidator<AgendaCreateRequestDTO>
    {
        public AgendaCreateRequestDTOValidator()
        {
            RuleFor(x => x.AgendaName)
                .NotEmpty().WithMessage("Agenda Name is required.")
                .MaximumLength(150).WithMessage("Agenda Name cannot exceed 150 characters.")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");


            RuleFor(x => x.AgendaNote)
                //.NotEmpty().WithMessage("Agenda Note is required.")
                //.MaximumLength(200).WithMessage("Agenda Note cannot exceed 200 characters.")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invaid Name");


            //RuleFor(x => x.MeetingId)
            //    .NotEmpty().WithMessage("Meeting Id is required.")
            //    .Must(BeAValidGuid).WithMessage("Meeting Id must be a valid GUID.");

            //RuleFor(x => x.CreatedBy)
            //    .NotEmpty().WithMessage("CreatedBy is required.")
            //    .Must(BeAValidGuid).WithMessage("CreatedBy must be a valid GUID.");

            /*RuleFor(x => x.UpdatedBy)
                .NotEmpty().WithMessage("UpdatedBy is required.")
                .Must(BeAValidGuid).WithMessage("UpdatedBy must be a valid GUID.");*/

            /*RuleFor(x => x.AgendaNumber)
                .Matches(@"^\d*$").When(x => !string.IsNullOrEmpty(x.AgendaNumber))
                .WithMessage("Agenda Number must contain numbers only.")
                .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Agenda Number cannot contain HTML, script tags, or SQL keywords");*/

        }

        private bool BeAValidGuid(Guid guid) => guid != Guid.Empty;
    }


    public class UpdateAgendaDtoValidator : AbstractValidator<UpdateAgendaDto>
    {
        public UpdateAgendaDtoValidator()
        {
            //RuleFor(x => x.AgendaId)
            //    .NotEmpty().WithMessage("Agenda Id is required.")
            //    .Must(BeAValidGuids).WithMessage("Agenda Id must be a valid GUID.");

            RuleFor(x => x.AgendaName)
                  .NotEmpty().WithMessage("Agenda Name is required.")
                  .MaximumLength(150).WithMessage("Agenda Name cannot exceed 150 characters.")
                  .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");



            /*      RuleFor(x => x.AgendaNote)
                      //.NotEmpty().WithMessage("Agenda Note is required.")
                      //.MaximumLength(200).WithMessage("Agenda Note cannot exceed 200 characters.")
                      .Must(InputValidationHelper.NotContainHtmlOrScripts).WithMessage("Invalid Input");*/


            /* RuleFor(x => x.UpdatedBy)
                 .NotEmpty().WithMessage("UpdatedBy is required.")
                 .Must(BeAValidGuids).WithMessage("UpdatedBy must be a valid GUID.");*/

            /*   RuleFor(x => x.AgendaNumber)
                   .Matches(@"^\d*$").When(x => !string.IsNullOrEmpty(x.AgendaNumber))
                   .WithMessage("Agenda Number must contain numbers only.");*/
        }

    }
}

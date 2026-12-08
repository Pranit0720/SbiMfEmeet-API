using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.Transaction.PhotoGallery;
using SBIMF.eMeeting.DTO.Transaction.PolicyMaster;
using SBIMF.eMeeting.DTO.IpadApi.Notes;
using SBIMF.eMeeting.Interface.Transaction.PhotoGallery;
using SBIMF.eMeeting.Interface.Transaction.PolicyMaster;
using SBIMF.eMeeting.Interface.IpadApi.Notes;

namespace SBIMF.eMeeting.Business.Components.IpadApi.Notes
{
    public class NotesComponent
    {
        private readonly CommonComponent _commoncomponent;
        private readonly INotesRepository _notesRepository;
        public NotesComponent(CommonComponent commonComponent,INotesRepository notesRepository)
        {
            _notesRepository = notesRepository;
            _commoncomponent = commonComponent;
        }
        public async Task<Tuple<bool, string, List<NotesDTO>?>> GetNotesByUserId(Guid userId)
        {
            // Call repository (this executes your SP and gets IsSuccess + Message)
            var response = await _notesRepository.GetNotesByUserId(userId);

            // If stored procedure failed
            if (!response.IsSuccess)
                return new Tuple<bool, string, List<NotesDTO>?>(false, response.Message, null);

            // Even if data is empty, it's still success — just return the SP message
            return new Tuple<bool, string, List<NotesDTO>?>(true, response.Message, response.Data);
        }

        public async Task<Tuple<bool, string>> DeleteNotes(NoteDeleteDto request)
        {
            if (request.ServerId == Guid.Empty)
                return Tuple.Create(false, "Invalid SeverId.");

            var result = await _notesRepository.DeleteNotes(request.ServerId, request.DeletedBy);

            return Tuple.Create(result.Item1, result.Item2);
        }
    }
}

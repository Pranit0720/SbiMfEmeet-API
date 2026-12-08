using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.AgendaAccess;
using SBIMF.eMeeting.DTO.IpadApi.Notes;

namespace SBIMF.eMeeting.Interface.IpadApi.Notes
{
    public interface INotesRepository
    {
        Task<ApiResponse<List<NotesDTO>>>  GetNotesByUserId(Guid userId);
        Task<Tuple<bool, string>> DeleteNotes(Guid serverId, Guid deletedBy);
    }
}

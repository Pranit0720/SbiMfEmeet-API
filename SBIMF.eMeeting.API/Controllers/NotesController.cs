using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Transaction.PhotoGallery;
using SBIMF.eMeeting.Business.Components.IpadApi.Notes;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.PhotoGallery;
using SBIMF.eMeeting.DTO.IpadApi.Notes;

namespace SBIMF.eMeeting.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotesController : ControllerBase
    {
        private readonly NotesComponent _notesComponent;
        public NotesController(NotesComponent notesComponent)
        {
            _notesComponent = notesComponent;
        }

        [HttpGet("GetNotesByUserId")]
        public async Task<IActionResult> GetNotesByUserId(Guid userId)
        {
            var result = await _notesComponent.GetNotesByUserId(userId);

            var results = new ApiResponse<List<NotesDTO>>
            {
                IsSuccess = result.Item1,
                Message = result.Item2,
                Data = result.Item3
            };
            return Ok(results);
        }

        [HttpPost("DeleteNotes")]
        public async Task<IActionResult> DeleteNotes([FromBody]NoteDeleteDto dto)
        {
            var (isSuccess, message) = await _notesComponent.DeleteNotes(dto);

            var result = new ApiResponse<object>

            {

                IsSuccess = isSuccess,

                Message = message,

            };

            return Ok(result);
        }

    }
}

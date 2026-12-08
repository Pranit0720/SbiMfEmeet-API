using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.IpadApi.Notes
{
    public class NotesDTO
    {
        public Guid ServerId { get; set; }
        public string Key { get; set; }
        public string Description { get; set; }
        public Guid UserId { get; set; }
        public Guid EntityId { get; set; }
        public bool? UploadedOnServer { get; set; }
        public long TimeStack { get; set; } 
    }
    public class CreateNoteDto
    {
        public Guid ServerId { get; set; } = Guid.NewGuid(); // Generated on creation
        public string Key { get; set; }
        public string Description { get; set; }
        public Guid UserId { get; set; }
        public Guid EntityId { get; set; }
        public bool? UploadedOnServer { get; set; }
        public long TimeStack { get; set; }
        public Guid? CreatedBy { get; set; }  // The user who creates the note
        public DateTime CreatedOn { get; set; }
    }
    public class NoteDeleteDto
    {
        public Guid ServerId { get; set; }
        public Guid DeletedBy { get; set; }
    }

}

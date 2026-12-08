using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Transaction.Agenda
{
    //internal class AgendaMasterDTO
    //{
    //}
    public class AgendaMasterCreateRequestDTO
    {
        public string AgendaName { get; set; }
        public string AgendaNote { get; set; }
        public Guid? ParentAgendaId { get; set; }
        public string? UploadedAgendaNote { get; set; }
        public bool IsPublished { get; set; } = false;
        public Guid? PublishedBy { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid UpdatedBy { get; set; }
        public Guid MeetingId { get; set; }
        public Guid? AgendaChecker { get; set; }
        public string? PdfName { get; set; }
        public Guid? MasterEntity { get; set; }
        public string? AgendaKey { get; set; }
        public string? Classification { get; set; }
        public string? EncryptionKey { get; set; }
        public string? AgendaNumber { get; set; }
        public string? FileUploadOn { get; set; }
        public string? AgendaType { get; set; }
        public bool? IsProtected { get; set; } = false;
        public string? Password { get; set; }
    }





    public class AgendaTitleDto
    {
        public Guid AgendaId { get; set; }
        public string AgendaName { get; set; }
    }


    public class AgendaRequestTitleDto
    {
        public Guid EntityId { get; set; }
        public Guid ForumId { get; set; }
    }



    // for list fetch all meeting with agenda
    public class MeetingAgendaDto
    {
        public Guid AgendaChecker { get; set; }
        public Guid AgendaId { get; set; }
        public string? AgendaName { get; set; }
        public string? AgendaNote { get; set; }
        public Guid? ParentAgendaId { get; set; }
        public string? UploadedAgendaNote { get; set;}
        public bool IsPublished { get; set; }
        public Guid PublishedBy { get; set; }
        public string CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public string UpdateOn { get; set; }
        public Guid UpdatedBy { get; set; }
        public Guid? MeetingId { get; set; }
        public int AgendaOrder { get; set; }
        public string? ForumName { get; set; }
        public string? EntityName { get; set; }
        public Guid? ForumId { get; set; }
        public Guid? EntityId { get; set; }
        public string? MeetingDate { get; set; }
        public string? MeetingVenue { get; set; }
        public string? MeetingTime { get; set; }
        public string? DeletedAgenda { get; set; }
        public string? Classification { get; set; }
        public string? Status { get; set; }
        public bool IsActive { get; set; }
        public string? AgendaSerial { get; set; }
    }



    public class MeetingAgendaRequestDTO
    {
        public Guid UserId { get; set; }
        public Guid EntityId { get; set; }
    }
    public class ApprovedAgendaDto
    {
        public Guid AgendaId { get; set; }
        public string AgendaName { get; set; }
        public string AgendaNote { get; set; }
        public Guid? ParentAgendaId { get; set; }
        public string UploadedAgendaNote { get; set; }
        public bool IsPublished { get; set; }
        public Guid AgendaChecker { get; set; }
        public int AgendaOrder { get; set; }
        public Guid PublishedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? UpdateOn { get; set; }
        public Guid? UpdatedBy { get; set; }
        public string ForumName { get; set; }
        public string EntityName { get; set; }
        public Guid ForumId { get; set; }
        public Guid EntityId { get; set; }
        public Guid MeetingId { get; set; }
        public string MeetingDate { get; set; }
        public string MeetingTime { get; set; }
    }





    // get agenda by meeting id
    public class GetAgendaDto
    {
        public Guid AgendaChecker { get; set; }
        public Guid AgendaId { get; set; }
        public string AgendaName { get; set; }
        public string AgendaNote { get; set; }
        //public string? Status { get; set; }
        public Guid? ParentAgendaId { get; set; }
        public string UploadedAgendaNote { get; set; }
        public bool IsPublished { get; set; }
        public Guid? PublishedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? UpdateOn { get; set; }
        public Guid? UpdatedBy { get; set; }
        public Guid MeetingId { get; set; }
        public int AgendaOrder { get; set; }
        public string ForumName { get; set; }
        public string EntityName { get; set; }
        public Guid ForumId { get; set; }
        public Guid EntityId { get; set; }
        public string MeetingDate { get; set; }
        public string MeetingTime { get; set; }
        public string DeletedAgenda { get; set; }
        public string Classification { get; set; }
        public string? Status { get; set; }
        public bool IsActive { get; set; }
        public string AgendaSerial { get; set; }
    }


}

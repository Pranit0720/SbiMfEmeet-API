using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Transaction.MasterAgenda
{
    /*  internal class AgendaDTO
      {
      }*/

    public class AgendaCreateRequestDTO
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




    // get master agenda available
    public class MasterAgendaDTO
    {
        public Guid AgendaId { get; set; }
        public string AgendaName { get; set; }
        public Guid MeetingId { get; set; }
        public string ForumName { get; set; }
    }

    public class MasterAgendaRequestDTO
    {
        public Guid EntityId { get; set; }
        //public Guid ForumId { get; set; }
    }



    // get by id 

    public class AgendaDetailsDto
    {
        public Guid AgendaId { get; set; }
        public string AgendaName { get; set; }
        public string AgendaNote { get; set; }
        public Guid? ParentAgendaId { get; set; }
        public string UploadedAgendaNote { get; set; }
        public Guid PublishedBy { get; set; }
        public DateTime? CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? UpdateOn { get; set; }
        public Guid UpdatedBy { get; set; }
        public Guid? MeetingId { get; set; }
        public string? ForumName { get; set; }
        public int? AgendaOrder { get; set; }
        public bool IsPublished { get; set; }
        public Guid AgendaChecker { get; set; }
        public string DeletedAgenda { get; set; }
        public string Classification { get; set; }
        public string AgendaSerial { get; set; }
        public string AgendaType { get; set; }
        public bool IsProtected { get; set; }
        public string Password { get; set; }
        public string IsPoll { get; set; }
        public Guid? PollId { get; set; }
        public string Answer { get; set; }
        public string Users { get; set; }
        public string PollAnswerId { get; set; }
    }


    public class UpdateAgendaDto
    {
        public Guid AgendaId { get; set; }
        public string? AgendaName { get; set; }
        public string? AgendaNote { get; set; }
        public Guid? ParentAgendaId { get; set; }
        public string? UploadedAgendaNote { get; set; }
        public bool? IsPublished { get; set; } = false;
        public Guid? PublishedBy { get; set; }
        public Guid? UpdatedBy { get; set; }
        public Guid? AgendaChecker { get; set; }
        public string? DeletedAgenda { get; set; }
        public string? FileName { get; set; }
        public string? DeletedPdf { get; set; }
        public string? AgendaKey { get; set; }
        public string? Classification { get; set; }
        public string? EncryptionKey { get; set; }
        public string? AgendaNumber { get; set; }
        public string? FileUploadOn { get; set; }
        public string? AgendaType { get; set; }
        public bool? IsProtected { get; set; } = false;
        public string? Password { get; set; }
    }


    public class DeleteMasterAgendaRequestDto
    {
        public Guid AgendaId { get; set; }
        public Guid DeletedBy { get; set; }
    }




    // order 
    public class UpdateAgendaOrderRequest
    {
        public Guid UpdatedBy { get; set; }
        public string AgendaIds { get; set; }
        public string AgendaOrders { get; set; }
    }

    public class GetpublishAgendaByMettingId
    {
        public Guid meetingId { get; set; }
    }

    // publish 

    public class AgendaApprovalDto
    {
        public Guid AgendaId { get; set; }
        public string AgendaName { get; set; }
        public Guid? ParentAgendaId { get; set; }
        public string UploadedAgendaNote { get; set; }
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
        public bool IsPublished { get; set; }
        public string Classification { get; set; }
        public string AgendaNote { get; set; }  // Status column mapped as note
        public string CheckerFirstName { get; set; }
        public string CheckerLastName { get; set; }
        public string CheckerPrefix { get; set; }
    }


    //publish 
    public class PublishAgendasRequestDto
    {
        public Guid UpdatedBy { get; set; }
        public string AgendaIds { get; set; }
    }
    public class ApproveAgendaDTO
    {
        public Guid AgendaChecker { get; set; }
        public Guid AgendaId { get; set; }
        public string AgendaName { get; set; }
        public string AgendaNote { get; set; }
        public Guid? ParentAgendaId { get; set; }
        public string UploadedAgendaNote { get; set; }
        public bool IsPublished { get; set; }
        public Guid PublishedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? UpdateOn { get; set; }
        public Guid UpdatedBy { get; set; }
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
        public string MeetingVenue { get; set; }
    }



    public class UpdateAgendaCheckerRequestDto
    {
        public Guid CheckerId { get; set; }
        public Guid UpdatedBy { get; set; }
        public string AgendaIds { get; set; } = string.Empty; 
    }
}

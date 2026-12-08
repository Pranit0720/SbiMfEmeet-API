using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO
{
    public class AtrDTO
    {
        public Guid ATRId { get; set; }
        public Guid MeetingId { get; set; }
        public Guid? AgendaId { get; set; }
        public string AtrFile { get; set; }
        public string AtrTitle { get; set; }
        public string ActionDescription { get; set; }
        public Guid? AssignedTo { get; set; }
        public DateTime? DueDate { get; set; }
        public string ActionTakenDescription { get; set; }
        public bool STATUS { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Guid? UpdatedBy { get; set; }
        public bool IsActive { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Prefix { get; set; }
        public string UploadedAgendaNote { get; set; }
        public string DeletedPdfs { get; set; }
        public string AgendaNote { get; set; }
        public string PDFName { get; set; }
        public string PdfNote { get; set; }
        public string DeletedFiles { get; set; }

    }


    public class ATRDetailDTO
    {
        public Guid ATRId { get; set; }
        public Guid ForumId { get; set; }
        public Guid MeetingId { get; set; }
        public Guid? AgendaId { get; set; }
        public string ActionDescription { get; set; }
        public Guid? AssignedTo { get; set; }
        public DateTime? DueDate { get; set; }
        public string ActionTakenDescription { get; set; }
        public bool STATUS { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Guid? UpdatedBy { get; set; }
        public bool IsActive { get; set; }
        public Guid ReportingAuthority { get; set; }
        public string AtrFile { get; set; }
        public string AtrTitle { get; set; }
        public string PDFName { get; set; }
        public string PdfNote { get; set; }
        public string DeletedFiles { get; set; }
        public string UserList { get; set; }

    }


    public class ATRInsertRequestDto
    {
        [Required]
        public string ActionDescription { get; set; }
        public Guid? AssignedTo { get; set; }
        [Required]
        public DateTime DueDate { get; set; }
        public string? ActionTakenDescription { get; set; }
        public bool Status { get; set; }
        public Guid MeetingId { get; set; }
        [Required]
        public Guid AgendaId { get; set; }
        public Guid CreatedBy { get; set; }
        [Required]
        public Guid ReportingAuthority { get; set; }
        public string? AtrTitle { get; set; }
        [Required]

        public string AssignedUsers { get; set; } // Comma-separated string
        public string UserList { get; set; }      // Comma-separated string
    }

    public class ATRUpdateRequestDto
    {
        [Required]
        public Guid ATRId { get; set; }
        [Required]
        public string ActionDescription { get; set; }
        public Guid AssignedTo { get; set; }
        [Required]
        public DateTime DueDate { get; set; }
        public string ActionTakenDescription { get; set; }
        [Required]
        public bool Status { get; set; }

        public Guid MeetingId { get; set; }
        public Guid AgendaId { get; set; }
        public Guid UpdatedBy { get; set; }
        public Guid ReportingAuthority { get; set; }
        public string? AgendaTitle { get; set; }
        public string UserList { get; set; } // Comma-separated user IDs
        public string Users { get; set; } // Comma-separated user IDs
    }
    public class ATRDeleteRequestDto
    {
        public Guid ATRId { get; set; }
        public Guid DeletedBy { get; set; }
    }

    public class ATRDto
    {
        public Guid ATRId { get; set; }
        public string AtrFile { get; set; }
        public Guid MeetingId { get; set; }
        public Guid AgendaId { get; set; }
        public string ActionDescription { get; set; }
        public Guid AssignedTo { get; set; }
        public DateTime? DueDate { get; set; }
        public string ActionTakenDescription { get; set; }
        public bool Status { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Guid UpdatedBy { get; set; }
        public string ForumName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Suffix { get; set; }
        public Guid ForumId { get; set; }
        public string MeetingDate { get; set; }
        public string MeetingVenue { get; set; }
        public string MeetingTime { get; set; }
        public string AgendaName { get; set; }
        public string UploadedAgendaNote { get; set; }
        public string DeletedPdfs { get; set; }
        public string AgendaNote { get; set; }
        public string PDFName { get; set; }
        public string PdfNote { get; set; }
        public string DeletedFiles { get; set; }
    }

    public class GetATRRequest
    {
        public Guid ForumId { get; set; }
        public Guid UserId { get; set; }
        public string Status { get; set; }  // "True", "False", or null
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
    public class UpdateATRRequest
    {
        public Guid ATRId { get; set; }
        public string ActionTakenDescription { get; set; }
        public Guid UpdatedBy { get; set; }
        public string? AtrUpload { get; set; }
        public string? AtrPdfFileName { get; set; }
        public string? PdfFileName { get; set; }
        public string? DeletedFiles { get; set; }
    }

    public class AtrReportResponseDto
    {
        public Guid ATRId { get; set; }
        public Guid MeetingId { get; set; }
        public Guid AgendaId { get; set; }
        public string ActionDescription { get; set; }
        public Guid AssignedTo { get; set; }
        public DateTime DueDate { get; set; }
        public string ActionTakenDescription { get; set; }
        public string PDFName { get; set; }
        public string PdfNote { get; set; }
        public string AtrFile { get; set; }
        public bool Status { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Guid UpdatedBy { get; set; }
        public string ForumName { get; set; }
        public bool IsActive { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Prefix { get; set; }
        public string FirstName1 { get; set; }
        public string LastName1 { get; set; }
        public string Prefix1 { get; set; }
        public Guid ForumId { get; set; }
        public string MeetingDate { get; set; }
        public string MeetingVenue { get; set; }
        public string MeetingTime { get; set; }
        public string AgendaName { get; set; }
    }
    public class AtrReportRequestDto
    {
        public Guid ForumId { get; set; }
        public Guid MeetingId { get; set; }
        public Guid UserId { get; set; }
        public Guid EntityId { get; set; }
        public string Status { get; set; }
    }

    public class ATRUserEmailDto
    {
        public Guid ATRId { get; set; }
        public string ReportingAuthorityEmail { get; set; }
        public string UserListEmails { get; set; }
    }





}

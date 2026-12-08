using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO
{
    public class RoleDto
    {
        public Guid AccessRightId { get; set; }
        public Guid RollId { get; set; }
        public string RollName { get; set; }
        public bool EntityMaster { get; set; }
        public bool UserMaster { get; set; }
        public bool AccessRightMaster { get; set; }
        public bool ApprovalMaster { get; set; }
        public bool Transaction { get; set; }
        public bool Approval { get; set; }
        public bool View { get; set; }
        public bool Report { get; set; }
        public Guid UserId { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Guid RollMasterId { get; set; }
        public bool RollMaster { get; set; }
        public bool Meeting { get; set; }
        public bool Agenda { get; set; }
        public bool UploadMinutes { get; set; }
        public bool MasterAgenda { get; set; }
        public bool BoardofDirectore { get; set; }
        public bool PhotoGallery { get; set; }
        public bool GlobalSetting { get; set; }
        public bool IpadNotification { get; set; }
        public bool EmailNotification { get; set; }
        public bool MeetingView { get; set; }
        public bool AgendaView { get; set; }
        public bool MinutesView { get; set; }
        public bool NoticeView { get; set; }
        public bool RevisedPdf { get; set; }
        public bool AboutUs { get; set; }
        public bool MeetingSchedule { get; set; }
        public bool MasterClassification { get; set; }
        public bool NoticeTemplate { get; set; }
        public bool DraftMOM { get; set; }
        public bool DeviceManager { get; set; }
        public bool CSJotting { get; set; }
        public bool PublishHistroy { get; set; }
        public bool EmailHistory { get; set; }
        public bool PolicyMaster { get; set; }
        public bool DraftMinutes { get; set; }
        public bool Circular { get; set; }
        public bool Atr { get; set; }
        public bool AtrView { get; set; }
        public bool CircularView { get; set; }
        public bool Rsvp { get; set; }
        public bool Poll { get; set; }
        public bool LogActivity { get; set; }
    }
    public class RollDto
    {
        public Guid RollMasterId { get; set; }
        public string RollName { get; set; }
        public bool EntityMaster { get; set; }
        public bool UserMaster { get; set; }
        public bool AccessRightMaster { get; set; }
        public bool ApprovalMaster { get; set; }
        public bool Transaction { get; set; }
        public bool Approval { get; set; }
        public bool View { get; set; }
        public bool Report { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool RollMaster { get; set; }
        public bool Meeting { get; set; }
        public bool Agenda { get; set; }
        public bool UploadMinutes { get; set; }
        public bool MasterAgenda { get; set; }
        public bool BoardofDirectore { get; set; }
        public bool PhotoGallery { get; set; }
        public bool GlobalSetting { get; set; }
        public bool IpadNotification { get; set; }
        public bool EmailNotification { get; set; }
        public bool MeetingView { get; set; }
        public bool AgendaView { get; set; }
        public bool MinutesView { get; set; }
        public bool NoticeView { get; set; }
        public bool RevisedPdf { get; set; }
        public bool AboutUs { get; set; }
        public bool MeetingSchedule { get; set; }
        public bool MasterClassification { get; set; }
        public bool DraftMOM { get; set; }
        public bool DeviceManager { get; set; }
    }

    public class RollDetailsDto
    {
        public Guid RollMasterId { get; set; }
        public string RollName { get; set; }
        public bool EntityMaster { get; set; }
        public bool UserMaster { get; set; }
        public bool AccessRightMaster { get; set; }
        public bool ApprovalMaster { get; set; }
        public bool Transaction { get; set; }
        public bool Approval { get; set; }
        public bool View { get; set; }
        public bool Report { get; set; }
        public Guid? CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool RollMaster { get; set; }
        public bool Meeting { get; set; }
        public bool Agenda { get; set; }
        public bool UploadMinutes { get; set; }
        public bool MasterAgenda { get; set; }
        public bool BoardofDirectore { get; set; }
        public bool PhotoGallery { get; set; }
        public bool GlobalSetting { get; set; }
        public bool IpadNotification { get; set; }
        public bool EmailNotification { get; set; }
        public bool MeetingView { get; set; }
        public bool AgendaView { get; set; }
        public bool MinutesView { get; set; }
        public bool NoticeView { get; set; }
        public bool RevisedPdf { get; set; }
        public bool AboutUs { get; set; }
        public bool MeetingSchedule { get; set; }
        public bool MasterClassification { get; set; }
        public bool DraftMOM { get; set; }
        public bool DeviceManager { get; set; }
        public Guid EntityId { get; set; }
        public string EntityName { get; set; }
        public bool Atr { get; set; }
        public bool MyAtr { get; set; }
        public bool DraftMinutes { get; set; }
        public bool PolicyMaster { get; set; }
        public bool Attendance { get; set; }
        public bool AgendaAccess { get; set; }
        public bool AgendaAck { get; set; }
        public bool EmailHistory { get; set; }
        public bool Circular { get; set; }
        public bool AtrView { get; set; }
        public bool CircularView { get; set; }
        public bool Rsvp { get; set; }
        public bool AttendanceView { get; set; }
    }

    public class GetRollByIdDTO
    {
        public Guid RollMasterId { get; set; }
        public string RollName { get; set; }
        public bool EntityMaster { get; set; }
        public bool UserMaster { get; set; }
        public bool AccessRightMaster { get; set; }
        public bool ApprovalMaster { get; set; }
        public bool Transaction { get; set; }
        public bool Approval { get; set; }
        public bool View { get; set; }
        public bool Report { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public bool RollMaster { get; set; }
        public bool Meeting { get; set; }
        public bool Agenda { get; set; }
        public bool UploadMinutes { get; set; }
        public bool MasterAgenda { get; set; }
        public bool BoardofDirectore { get; set; }
        public bool PhotoGallery { get; set; }
        public bool GlobalSetting { get; set; }
        public bool IpadNotification { get; set; }
        public bool EmailNotification { get; set; }
        public bool MeetingView { get; set; }
        public bool AgendaView { get; set; }
        public bool MinutesView { get; set; }
        public bool NoticeView { get; set; }
        public bool RevisedPdf { get; set; }
        public bool AboutUs { get; set; }
        public bool MeetingSchedule { get; set; }
        public bool MasterClassification { get; set; }
        public bool NoticeTemplate { get; set; }
        public bool DraftMOM { get; set; }
        public bool DeviceManager { get; set; }
        public bool CSJotting { get; set; }
        public bool PublishHistroy { get; set; }
        public bool EmailHistory { get; set; }
        public bool PolicyMaster { get; set; }
        public bool DraftMinutes { get; set; }
        public bool Circular { get; set; }
        public bool Atr { get; set; }
        public bool MyAtr { get; set; }
        public bool AtrView { get; set; }
        public bool CircularView { get; set; }
        public bool Rsvp { get; set; }
        public bool Poll { get; set; }
        public bool LogActivity { get; set; }
        public bool Attendance { get; set; }
        public bool AttendanceView { get; set; }
        public bool AgendaAccess { get; set; }
        public bool AgendaAck { get; set; }
        public string EntityName { get; set; }

    }

    public class GetRollByUserIdAndEntityIdDTO
    {
        public Guid AccessRightId { get; set; }
        public Guid RollId { get; set; }
        public string RollName { get; set; }
        public bool EntityMaster { get; set; }
        public bool UserMaster { get; set; }
        public bool AccessRightMaster { get; set; }
        public bool ApprovalMaster { get; set; }
        public bool Transaction { get; set; }
        public bool Approval { get; set; }
        public bool View { get; set; }
        public bool Report { get; set; }
        public Guid UserId { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid? UpdatedBy { get; set; }
        public DateTime? UpdatedOn { get; set; }
        public Guid RollMasterId { get; set; }
        public bool RollMaster { get; set; }
        public bool Meeting { get; set; }
        public bool Agenda { get; set; }
        public bool UploadMinutes { get; set; }
        public bool MasterAgenda { get; set; }
        public bool BoardofDirectore { get; set; }
        public bool PhotoGallery { get; set; }
        public bool GlobalSetting { get; set; }
        public bool IpadNotification { get; set; }
        public bool EmailNotification { get; set; }
        public bool MeetingView { get; set; }
        public bool AgendaView { get; set; }
        public bool MinutesView { get; set; }
        public bool NoticeView { get; set; }
        public bool RevisedPdf { get; set; }
        public bool AboutUs { get; set; }
        public bool MeetingSchedule { get; set; }
        public bool MasterClassification { get; set; }
        public bool NoticeTemplate { get; set; }
        public bool DraftMOM { get; set; }
        public bool DeviceManager { get; set; }
        public bool CSJotting { get; set; }
        public bool PublishHistroy { get; set; }
        public bool EmailHistory { get; set; }
        public bool PolicyMaster { get; set; }
        public bool DraftMinutes { get; set; }
        public bool Circular { get; set; }
        public bool Atr { get; set; }
        public bool MyAtr { get; set; }
        public bool AtrView { get; set; }
        public bool CircularView { get; set; }
        public bool Rsvp { get; set; }
        public bool Poll { get; set; }
        public bool LogActivity { get; set; }
        public bool Attendance { get; set; }
        public bool AttendanceView { get; set; }
        public bool AgendaAccess { get; set; }
        public bool AgendaAck { get; set; }
    }
    
    
    
    public class UserIdAndEntityIdDTO
    {
        public Guid UserId { get; set; }
        public Guid EntityId { get; set; }
    }

    public class InsertRollDto
    {
        public string RollName { get; set; }
        public bool EntityMaster { get; set; }
        public bool UserMaster { get; set; }
        public bool AccessRightMaster { get; set; }
        public bool ApprovalMaster { get; set; }
        public bool Transaction { get; set; }
        public bool Approval { get; set; }
        public bool View { get; set; }
        public bool Report { get; set; }
        public Guid CreatedBy { get; set; }
        public bool RollMaster { get; set; }
        public bool Meeting { get; set; }
        public bool Agenda { get; set; }
        public bool UploadMinutes { get; set; }
        public bool MasterAgenda { get; set; }
        public bool BoardofDirectore { get; set; }
        public bool PhotoGallery { get; set; }
        public bool GlobalSetting { get; set; }
        public bool IpadNotification { get; set; }
        public bool EmailNotification { get; set; }
        public bool MeetingView { get; set; }
        public bool AgendaView { get; set; }
        public bool MinutesView { get; set; }
        public bool NoticeView { get; set; }
        public bool RevisedPdf { get; set; }
        public bool MeetingSchedule { get; set; }
        public bool AboutUs { get; set; }
        public bool MasterClassification { get; set; }
        public bool DraftMOM { get; set; }
        public Guid EntityId { get; set; }
        public bool DeviceManager { get; set; }
        public bool EmailHistory { get; set; }
        public bool PublishHistroy { get; set; }
        public bool CSJotting { get; set; }
        public bool PolicyMaster { get; set; }
        public bool DraftMinutes { get; set; }
        public bool Circular { get; set; }
        public bool Atr { get; set; }
        public bool MyAtr { get; set; }
        public bool AtrView { get; set; }
        public bool CircularView { get; set; }
        public bool RSVP { get; set; }
        public bool Polling { get; set; }
        public bool LogActivity { get; set; }
        public bool Attendance { get; set; }
        public bool AttendanceView { get; set; }
        public bool AgendaAccess { get; set; }
        public bool AgendaAck { get; set; }
    }

    public class UpdateRollDto
    {
        public Guid RollMasterId { get; set; }
        public string RollName { get; set; }
        public bool EntityMaster { get; set; }
        public bool UserMaster { get; set; }
        public bool AccessRightMaster { get; set; }
        public bool ApprovalMaster { get; set; }
        public bool Transaction { get; set; }
        public bool Approval { get; set; }
        public bool View { get; set; }
        public bool Report { get; set; }
        public Guid UpdatedBy { get; set; }
        public bool RollMaster { get; set; }
        public bool Meeting { get; set; }
        public bool Agenda { get; set; }
        public bool UploadMinutes { get; set; }
        public bool MasterAgenda { get; set; }
        public bool BoardofDirectore { get; set; }
        public bool PhotoGallery { get; set; }
        public bool GlobalSetting { get; set; }
        public bool IpadNotification { get; set; }
        public bool EmailNotification { get; set; }
        public bool MeetingView { get; set; }
        public bool AgendaView { get; set; }
        public bool MinutesView { get; set; }
        public bool NoticeView { get; set; }
        public bool RevisedPdf { get; set; }
        public bool MeetingSchedule { get; set; }
        public bool AboutUs { get; set; }
        public bool MasterClassification { get; set; }
        public bool DraftMOM { get; set; }
        public bool DeviceManager { get; set; }
        public bool EmailHistory { get; set; }
        public bool PublishHistroy { get; set; }
        public bool CSJotting { get; set; }
        public bool PolicyMaster { get; set; }
        public bool DraftMinutes { get; set; }
        public bool Circular { get; set; }
        public bool Atr { get; set; }
        public bool MyAtr { get; set; }
        public bool AtrView { get; set; }
        public bool CircularView { get; set; }
        public bool RSVP { get; set; }
        public bool Polling { get; set; }
        public bool LogActivity { get; set; }
        public bool Attendance { get; set; }
        public bool AttendanceView { get; set; }
        public bool AgendaAccess { get; set; }
        public bool AgendaAck { get; set; }
    }

    public class DeleteRollRequestDto
    {
        public Guid RollMasterId { get; set; }
        public Guid DeletedBy { get; set; }
    }
    public class DeleteSelectedRollsRequestDto
    {
        public string RollIds { get; set; }  // comma-separated list of GUIDs
        public Guid DeletedBy { get; set; }
    }

}

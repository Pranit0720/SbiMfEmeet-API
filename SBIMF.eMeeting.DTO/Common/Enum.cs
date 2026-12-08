using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Common
{
    public class Enum_EncryptFields
    {
        public string ForamMaster => "ForumId,EntityID,CreatedBy,UpdatedBy,ForumChecker,IsEnable,SendToChecker";
        //public string UserMaster => "UserName,Password,FirstName,LastName, PANNumber";
        //public string EntityMaster = "";
        //public string ForamMaster => "EntityID,CreatedBy,UpdatedBy,ForumName,ForumChecker,IsEnable,SendToChecker";
        public string UserMaster => "userId,CreatedBy,UpdatedBy,IsActive,EntityId,DeleteEntityId,IsMaker,IsChecker,EnabledOnIpad,EnabledOnWebApp,UserChecker,SendToChecker,IsDirector,NotifyChecker,";
        //public string MeetingMaster => "MeetingId";
        public string Meeting => "ForumId,CreatedBy,MeetingChecker";
        //public string Notice => "NoticeId,MeetingId,NoticeChecker,";

        //public string GetMeetingById => "DeletedAgenda";
        public string InsertMasterAgenda => "DeletedAgenda,AgendaId,ParentAgendaId,UploadedAgendaNote,IsPublished,PublishedBy,CreatedOn,CreatedBy,UpdateOn,UpdatedBy,MeetingId,AgendaOrder,Status,AgendaChecker,IsActive,IsEnable,PdfName,MasterEntity,DeclineReason,DeletedPdfs,Classification,AgendaSerial,AgendaType,isProtected,Password,FileUploadOn,EncryptionKey,AgendaNumber,AgendaKey";

        public string GetInsertAgenda => "AgendaId,ParentAgendaId,UploadedAgendaNote,IsPublished,PublishedBy,CreatedOn,CreatedBy,UpdateOn,UpdatedBy,MeetingId,AgendaOrder,Status,AgendaChecker,IsActive,IsEnable,PdfName,MasterEntity,DeclineReason,DeletedPdfs,Classification,AgendaSerial,AgendaType,isProtected,Password,FileUploadOn,AgendaNumber";

        public string InsertAgenda => "AgendaId,ParentAgendaId,UploadedAgendaNote,IsPublished,PublishedBy,CreatedOn,CreatedBy,UpdateOn,UpdatedBy,MeetingId,AgendaOrder,Status,AgendaChecker,IsActive,IsEnable,PdfName,MasterEntity,DeclineReason,DeletedPdfs,Classification,AgendaSerial,AgendaType,isProtected,Password,FileUploadOn,AgendaNumber";
        public string updateMasterAgenda => "AgendaId,ParentAgendaId,UploadedAgendaNote,IsPublished,PublishedBy,CreatedOn,CreatedBy,UpdateOn,UpdatedBy,MeetingId,AgendaOrder,Status,AgendaChecker,IsActive,IsEnable,PdfName,MasterEntity,DeclineReason,DeletedPdfs,Classification,AgendaSerial,AgendaType,isProtected,Password,FileUploadOn,EncryptionKey,AgendaNumber,AgendaKey,DeletedAgenda,DeletedPdf,FileName";

        public string GetAllMeetingAgendaFields => "AgendaChecker, AgendaId, ParentAgendaId, UploadedAgendaNote, IsPublished, PublishedBy, CreatedOn, CreatedBy, UpdateOn, UpdatedBy, MeetingId, AgendaOrder, ForumId, EntityId, DeletedAgenda, Classification, Status, IsActive, AgendaSerial";
        public string GetAllATRByMeetingId => "ActionDescription,AtrTitle,AtrFile,ActionTakenDescription,ATRId,MeetingId,AgendaId,AssignedTo,DueDate,STATUS,CreatedOn,CreatedBy,UpdatedOn,UpdatedBy,IsActive,DeletedPdfs,PDFName,DeletedFiles,PdfNote";
        public string getAllAgendapublishFileds => "AgendaId, ParentAgendaId, UploadedAgendaNote, PublishedBy, CreatedOn, CreatedBy, UpdateOn, UpdatedBy, MeetingId, AgendaOrder, ForumId, EntityId, DeletedAgenda, IsPublished, Classification, AgendaNote, CheckerFirstName, CheckerLastName, CheckerPrefix";

        public string GetAllCircularResolutionFieldsById =>"CircularId, CircularResolutionNumber, EndDate, ForumId, CircularTitle, CircularFile, CheckerId, IsApproved, CreatedBy, CreatedOn, UpdatedBy, UpdatedOn, DeletedBy, DeletedOn, CircularUser, EncryptionKey";



        public string GetAllCircularResolutionFields => "CircularId, CircularResolutionNumber, EndDate, ForumId, CircularTitle, CircularFile, CheckerId, IsApproved, CreatedBy, CreatedOn, UpdatedBy, UpdatedOn, DeletedBy, DeletedOn, EncryptionKey";


        public string GetAllATRByUserIdAndForumId => "ATRId, AtrFile, MeetingId, AgendaId, ActionDescription, AssignedTo, DueDate, ActionTakenDescription, Status, CreatedOn, CreatedBy, UpdatedOn, UpdatedBy,ForumId,UploadedAgendaNote, PDFName, PdfNote, DeletedFiles";

        public string GetAllAcknowledgement => "AgendaAcknowledgementId , MeetingId, NoticeReadOn ,AgendaReadOn ,UserId ,CreatedOn , IsNoticeRead ,AgendaRead ,PublishDate ,PublishBy ,FirstName,LastName";
        public string getallskipFieldGlobalSetting => "Id, UserId, iPadAppOfflineAccessLimit, MeetingExpiry, PastMeetingCount, PastMOMCount, IsDataShare";



        // Approval 
        public string GetPendingForum => "CreatedBy, EntityChecker, ForumId, EntityId, IsApproved, UpdatedBy,isEnable";
        public string GetPendingMeeting => "CreatedBy, EntityChecker, ForumId, EntityId, MeetingId,IsApproved, UpdatedBy";
        public string GetPendingUsers => "UpdatedBy, UserId, IsApproved, Designation, MeetingVenue";
        public string GetPendingAgenda => "Agenda_UpdatedBy, MeetingId, ForumId, CreatedBy, UpdatedBy, EntityId, CreatedOn, UpdatedOn, MeetingChecker, IsApproved, UserId";
        public string GetPendingMinute => "MeetingId, EntityId, ForumId, UserId, UploadMinuteId, CreatedOn, CreatedBy, UpdatedBy, UpdatedOn, IsApproved";

        public string GetApproveReject => "UserId, Transaction, Action, Id, Enable, DeclineReason";


        // not use yet 
        public string GetPendingNotice => "UpdatedBy, NoticeId, MeetingId, NoticeMessage, NoticeChecker, IsApproved, ApprovedBy, CreatedOn, CreatedBy, UpdatedOn, EntityId, ForumId, UserId";


        public string GetAttendaceDataByMeetingId => "AttendanceId, MeetingId,  UserId,Attending, Reason";
        public string GetAllApprovedAgenda => "AgendaChecker, AgendaId, ParentAgendaId, UploadedAgendaNote, IsPublished, PublishedBy, CreatedOn, CreatedBy, UpdateOn, UpdatedBy, MeetingId, AgendaOrder ForumId, EntityId, DeletedAgenda, Classification";
        public string GetAtrReport => "ATRId, MeetingId, AgendaId, PDFName,PdfNote,AtrFile,ActionDescription, AssignedTo, DueDate, ActionTakenDescription, Status, CreatedOn, CreatedBy, UpdatedOn, UpdatedBy,  IsActive, ForumId";
        public string GetATRUserEmails => "ATRId";


        // pending for history 
        public string GetPendingUserDto => "UserId, IsApproved, DeclineReason";

        public string GetPendingForumDto => "ForumId, IsApproved, DeclineReason";

        public string GetPendingMeetingDto => "MeetingId, IsApproved, DeclineReason";

        public string GetPendingNoticeDto => "NoticeId, MeetingId, NoticeMessage, IsApproved, DeclineReason";

        public string GetPendingAgendaDto => "MeetingId, IsApproved, DeclineReason";

        public string GetPendingMinuteDto => "UploadMinuteId, MeetingId, IsApproved, DeclineReason";




        public string GetCircularResolutionDetails => "CircularId, UserVote, Comments, VotedOn, CircularTitle, CircularFile, CircularResolutionNumber, EncryptionKey";

        public string GetCircularResolutionDetailsForView => "CircularId, UserVote, Comments, VotedOn, CircularTitle, CircularFile, CircularResolutionNumber,  MajorityApprovalDate, EndDate, ApprovalDate, EncryptionKey";

        public string GetEmailHistory => "EmailHistoryId, Subject, Body, Sender, Receiver, CreatedBy, CreatedOn, CC, MeetingId";


        public string GetSharedNotingByUserId => "NotingId, AgendaId, MeetingId, PageNumber, NotingText, IsHistory, LineColor, LineWidth, LineAlpha, Path, NotingNumber, IsUploaded, IsDeleted, NotingRemoteId, UserId, NotingViewTag";
        public string GetNotingsByMeeting => "NotingId, AgendaId, MeetingId, PageNumber, NotingText, IsHistory, LineColor, LineWidth, LineAlpha, Path, NotingNumber, IsUploaded, IsDeleted, NotingRemoteId, UserId, NotingViewTag";
        public List<string> GetFeilds(string enumList)
        {
                return enumList 
                    .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(f => f.Trim())
                    .ToList();
        }
    }
}

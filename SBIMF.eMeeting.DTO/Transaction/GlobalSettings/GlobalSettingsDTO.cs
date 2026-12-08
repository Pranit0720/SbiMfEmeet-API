namespace SBIMF.eMeeting.DTO.Transaction.GlobalSettings
{
    public class GlobalSettingsDTO
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string iPadAppOfflineAccessLimit { get; set; }
        public string MeetingExpiry { get; set; }
        public string PastMeetingCount { get; set; }
        public string PastMOMCount { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? UserName { get; set; }
        public bool IsDataShare { get; set; }
    }

    public class UpdateGlobalSettingsDTO
    {
        public Guid Id { get; set; }
        public string iPadAppOfflineAccessLimit { get; set; } = string.Empty;
        public string MeetingExpiry { get; set; } = string.Empty;
        public string PastMeetingCount { get; set; } = string.Empty;
        public string PastMOMCount { get; set; } = string.Empty;
        public bool IsDataShare { get; set; }
    }

}

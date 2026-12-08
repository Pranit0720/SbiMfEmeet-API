namespace SBIMF.eMeeting.DTO.Transaction.AboutUs
{
    public class AboutUsDTO
    {
        public int Id { get; set; }
        public string? Text { get; set; }
        public string? Image { get; set; }
        public DateTime? CreatedOn { get; set; }
        public DateTime? ModifiedOn { get; set; }
        public Guid? CreatedBy { get; set; }
        public Guid? ModifiedBy { get; set; }
        public Guid? EntityId { get; set; }
        public string? EncryptionKey { get; set; }
    }

    public class CreateAboutUsDto
    {
        public string? Text { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public Guid CreatedBy { get; set; }
        public Guid ModifiedBy { get; set; }
        public Guid EntityId { get; set; }
        public string? EncryptionKey { get; set; } 
    }

    public class UpdateAboutUsDto
    {
        public int AboutUsId { get; set; }
        public string Text { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        public Guid ModifiedBy { get; set; }
        public Guid EntityId { get; set; }
        public string EncryptionKey { get; set; } = string.Empty;
    }
}

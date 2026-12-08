using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Transaction.PolicyMaster
{
    public class PolicyMasterDto
    {
        public Guid PolicyId { get; set; }
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public string PDFName { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid UpdateBy { get; set; }
        public Guid EntityId { get; set; }
        public bool IsActive { get; set; }
        public string? EncryptionKey { get; set; }
    }
    public class PolicyMasterCreateDto
    {
        public Guid PolicyId { get; set; }
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public string PDFName { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid UpdateBy { get; set; }
        public Guid EntityId { get; set; }
        public bool? IsActive { get; set; }
        public string? EncryptionKey { get; set; }
    }
    public class PolicyMasterUpdateDto
    {
        public Guid PolicyId { get; set; }
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public string PDFName { get; set; }
        public Guid UpdateBy { get; set; }
        public Guid EntityId { get; set; }
        public bool? IsActive { get; set; }
        public string? EncryptionKey { get; set; }
    }
    public class PolicyMasterDeleteDto
    {
        public Guid PolicyId { get; set; }
        public Guid DeletedBy { get; set; }
    }
}
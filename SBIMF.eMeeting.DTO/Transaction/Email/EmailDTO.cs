using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Transaction.Email
{
    public class EmailDTO
    {
    }
    public class EmailHistoryRequest
    {
        public string Subject { get; set; }
        public string Body { get; set; }
        public string Sender { get; set; }
        public string Receiver { get; set; }
        public Guid CreatedBy { get; set; }
        public string CC { get; set; }
        public Guid MeetingId { get; set; }
    }
    public class EmailHistoryResponse
    {
        public long EmailHistoryId { get; set; }
        public string Subject { get; set; }
        public string Body { get; set; }
        public string Sender { get; set; }
        public string Receiver { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime CreatedOn { get; set; }
        public string CC { get; set; }
        public Guid MeetingId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Prefix { get; set; }
    }
}

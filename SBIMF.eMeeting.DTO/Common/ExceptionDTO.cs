using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Common
{
    //public class ErrorLogDto
    //{
    //    public Guid Id { get; set; } = Guid.NewGuid();
    //    public Guid? UserId { get; set; }
    //    public string? UserName { get; set; }
    //    public string? Path { get; set; }
    //    public string? HttpMethod { get; set; }
    //    public string ErrorMessage { get; set; }
    //    public string? ExceptionType { get; set; }
    //    public string? StackTrace { get; set; }
    //    public string Severity { get; set; }
    //    public string Source { get; set; }
    //    public int StatusCode { get; set; }
    //    public string? IpAddress { get; set; }
    //    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    //}

    public class ErrorLogDto
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public Guid? UserId { get; set; }
        public string? UserName { get; set; }
        public string? Path { get; set; }
        public string? HttpMethod { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;
        public string? ExceptionType { get; set; }
        public string? StackTrace { get; set; }
        public string Severity { get; set; } = "Low";
        public string Source { get; set; } = "API";
        public int StatusCode { get; set; }
        public string? IpAddress { get; set; }
        public string? InnerException { get; set; }
        public string? AdditionalData { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}

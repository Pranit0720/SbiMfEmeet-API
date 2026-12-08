using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO.Transaction.Scheduler
{
    public class SchedulerDTO
    {
        [Required]
        public Guid EntityId { get; set; }
        [Range(1, 24, ErrorMessage = "Frequency must be between 1 and 24 hours.")]
        [Required(ErrorMessage = "Frequency is required.")]
        public int Frequency { get; set; }
        [Required]
        public bool Enable { get; set; }
    }
    public class SchedulerInfoDto
    {
        public Guid Id { get; set; }
        public Guid EntityId { get; set; }
        public int Frequency { get; set; }
        public string FrequencyType { get; set; }
        public bool Enable { get; set; }
    }
}

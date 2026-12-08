using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.DTO
{
    public class BODDTO
    {
        public Guid KeyInformationId { get; set; }
        public string Designation { get; set; }
        public string Description { get; set; }
        public string Photograph { get; set; }
        public DateTime CreatedOn { get; set; }
        public Guid CreatedBy { get; set; }
        public DateTime? UpdateOn { get; set; }
        public Guid UpdatedBy { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public Guid PrefixId { get; set; }
        public string PrefixValue { get; set; }
        public Guid EntityId { get; set; }
        public int? KeyInformationOrder { get; set; }
        public string Position { get; set; }
    }

    public class BODCreateRequestDTO
    {
        public Guid EntityId { get; set; }
        public string Name { get; set; }
        public string Designation { get; set; }
        public string Description { get; set; }
        public string Photograph { get; set; }
        public Guid PrefixId { get; set; }
        public Guid CreatedBy { get; set; }
        public Guid UpdatedBy { get; set; }
    }

    public class BODDeleteRequestDTO
    {
        public Guid KeyInformationId { get; set; }
        public Guid DeletedBy { get; set; }   // optional if you want to track who deleted
    }


    public class BODUpdateRequestDTO
    {
        public Guid KeyInformationId { get; set; }
        public string Designation { get; set; }
        public string Description { get; set; }
        public string Photograph { get; set; }
        public Guid UpdatedBy { get; set; }
        public string Name { get; set; }
        public Guid EntityId { get; set; }
        public Guid PrefixId { get; set; }
    }



}

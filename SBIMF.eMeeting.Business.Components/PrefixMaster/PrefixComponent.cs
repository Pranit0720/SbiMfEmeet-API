using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using SBIMF.eMeeting.DTO.PrefixMaster;
using SBIMF.eMeeting.Interface.PrefixMaster;

namespace SBIMF.eMeeting.Business.Components.PrefixMaster
{
    public class PrefixComponent
    {
        private readonly IPrefixRepository _prefixRepository;

        public PrefixComponent(IPrefixRepository prefixRepository)
        {
            _prefixRepository = prefixRepository;
        }

        public async Task<Tuple<bool, string, List<PrefixDTO>?>> GetAllPrefixesAsync()
        {
            var data = (await _prefixRepository.GetAllPrefixesAsync())?.ToList();

            if (data == null || data.Count == 0) // use Count property
                return new Tuple<bool, string, List<PrefixDTO>?>(false, "No records found.", null);

            // Optional: business logic
            // var activeRecords = data.Where(d => d.IsActive).ToList();

            return new Tuple<bool, string, List<PrefixDTO>?>(true, "Records retrieved successfully.", data);
        }
    }
}

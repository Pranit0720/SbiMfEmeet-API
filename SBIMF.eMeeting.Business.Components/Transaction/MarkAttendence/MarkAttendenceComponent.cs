using AutoMapper;
using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.AboutUs;
using SBIMF.eMeeting.DTO.Transaction.MarkAttendence;
using SBIMF.eMeeting.Interface.Transaction.AboutUs;
using SBIMF.eMeeting.Interface.Transaction.MarkAttendence;

namespace SBIMF.eMeeting.Business.Components.Transaction.MarkAttendence
{
    public class MarkAttendenceComponent
    {
        private readonly CommonComponent _commonComponent;
        private readonly IMarkAttendenceRepository _markAttendenceRepository;
        private readonly IMapper _mapper;

        public MarkAttendenceComponent(IMarkAttendenceRepository markAttendenceRepository, CommonComponent commonComponent, IMapper mapper)
        {
            _markAttendenceRepository = markAttendenceRepository;
            _commonComponent = commonComponent;
            _mapper = mapper;
        }

        public async Task<(bool IsSuccess, string Message, List<MarkAttendenceDTO> Users)> GetUsersByMeetingIdAsync(Guid meetingId)
        {
            var users = await _markAttendenceRepository.GetUsersByMeetingIdAsync(meetingId);

            //if (users.Users != null)
            //{
            //}
            var data  =_commonComponent.DecryptOnlyStringFields(users.Users);

            return (users.IsSuccess, users.Message, data);
        }
        public async Task<(bool IsSuccess, string Message)> InsertOrUpdateAttendanceAsync(InsertOrUpdateAttendanceDto dto)
        {
            var data = _commonComponent.EncryptOnlyStringFields(dto);
            var user = await _markAttendenceRepository.InsertOrUpdateAttendanceAsync(data);
            
            return (user.IsSuccess, user.Message);

        }
        public async Task<(bool IsSuccess, string Message, List<AttendanceDataDTO> Users)> GetAttendanceDataByMeetingIdAsync(Guid meetingId)
        {
            var users = await _markAttendenceRepository.GetAttendanceDataByMeetingAsync(meetingId);

            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetAttendaceDataByMeetingId);

            //_commonComponent.EncryptOnlyStringFields(request);

            var resultEncryption = _commonComponent.DecryptAllFieldsExcept(users.Users, skipFields);

            return (users.IsSuccess, users.Message, resultEncryption);
        }


    }
}

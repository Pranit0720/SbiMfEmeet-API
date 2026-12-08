using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.Transaction.Meeting;
using SBIMF.eMeeting.DTO.Transaction.Notice;
using SBIMF.eMeeting.Interface.Transaction.Meeting;
using SBIMF.eMeeting.Interface.Transaction.Notice;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Business.Components.Transaction.Notice
{
    public class NoticeComponent
    {
        private readonly INoticeRepository _noticeRepository;
        private readonly CommonComponent _commonComponent;

        public NoticeComponent(INoticeRepository noticeRepository, CommonComponent commonComponent)
        {
            _noticeRepository = noticeRepository;
            _commonComponent = commonComponent;
        }

        public async Task<Tuple<bool, string>> InsertNotice(NoticeCreateRequestDTO notice)
        {
            // optional: encrypt only string fields
            var encNotice = _commonComponent.EncryptOnlyStringFields(notice);

            var result = await _noticeRepository.AddNoticeAsync(encNotice);
            return new Tuple<bool, string>(result.Item1, result.Item2);
        }


        public async Task<Tuple<bool, string, NoticeDTOGetByID?>> GetNoticeByIdAsync(Guid noticeId)
        {
            var result = await _noticeRepository.GetNoticeByIdAsync(noticeId);

            _commonComponent.DecryptOnlyStringFields(result.Item3);

            if (!result.Item1 || result.Item3 == null)
            {
                return new Tuple<bool, string, NoticeDTOGetByID?>(false, result.Item2, null);
            }

            return new Tuple<bool, string, NoticeDTOGetByID?>(true, result.Item2, result.Item3);
        }

        public async Task<Tuple<bool, string>> UpdateNoticeAsync(NoticeUpdateRequestDTO dto)
        {
            var encNotice = _commonComponent.EncryptOnlyStringFields(dto);

            var result =  await _noticeRepository.UpdateNoticeAsync(dto);
            return new Tuple<bool, string>(result.Item1, result.Item2);
        }


        public async Task<Tuple<bool, string, NoticeResponseDto?>> GetNoticeBymeetingIdAsync(Guid meetingId)
        {
            var result = await _noticeRepository.GetNoticeByMeetingIdAsync(meetingId);

            //_commonComponent.DecryptOnlyStringFields(result.Item3);

            if (!result.Item1 || result.Item3 == null)
            {
                return new Tuple<bool, string, NoticeResponseDto?>(false, result.Item2, null);
            }

            return new Tuple<bool, string, NoticeResponseDto?>(true, result.Item2, result.Item3);
        }
    }
}

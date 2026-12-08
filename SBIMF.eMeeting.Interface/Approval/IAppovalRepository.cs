using SBIMF.eMeeting.DTO.Approval;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Interface.Approval
{
    public interface IAppovalRepository
    {
        Task<Tuple<bool, string, List<UnapprovedForumDto>?>> GetAllUnapprovedForumAsync(Guid checkerId);
        Task<Tuple<bool, string, List<UnapprovedMeetingResponseDto>>> GetUnapprovedMeetingsAsync(Guid checkerId);
        Task<Tuple<bool, string, List<UnapprovedUserDto>?>> GetAllUnapprovedUsersAsync(Guid checkerId);
        Task<Tuple<bool, string, List<UnapprovedNoticeDto>?>> GetAllUnapprovedNoticesAsync(Guid userId);
        Task<Tuple<bool, string, List<UnapprovedAgendaMeetingDto>?>> GetMeetingIdOfUnapprovedAgendaAsync(Guid userId);

        Task<Tuple<bool, string, List<UnapprovedMinuteDto>?>> GetUnapprovedMinutesAsync(Guid userId);

        Task<Tuple<bool, string>> ApproveOrRejectAsync(ApproveRejectRequest request);

        Task<Tuple<bool, string, PendingDetailsResponseDto?>> GetPendingDetailsAsync(GetPendingDetailsRequestDto request);

    }
}

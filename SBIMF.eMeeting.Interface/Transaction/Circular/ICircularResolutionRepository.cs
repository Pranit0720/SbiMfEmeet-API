using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.Circular;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SBIMF.eMeeting.Interface.Transaction.Circular
{
    public interface ICircularResolutionRepository
    {
        Task<Tuple<bool, string>> InsertCircularResolutionAsync(InsertCircularResolutionRequestDto request);
        Task<ApiResponse<List<CircularResolutionFeedbackDTO>>> GetCircularResolutionDetailsWithFeedbackAsync(Guid circularResolutionId);
        Task<ApiResponse<List<CircularResolutionFeedbackForViewDTO>>> GetAllCircularResolutionForViewAsync(Guid circularResolutionId);
        Task<ApiResponse<List<CircularResolutionByForumDTO>>> GetAllCircularResolutionByForumIdAsync(Guid forumId, string year);

        Task<Tuple<bool, string, List<CircularResolutionDto>>> GetCircularResolutionsByForumIdAsync(Guid forumId);
        Task<Tuple<bool, string>> UpdateCircularResolutionAsync(UpdateCircularResolutionRequest request);
        Task<Tuple<bool, string, CircularResolutionDetailsDto>> GetCircularResolutionDetailsByIdAsync(GetCircularByIdRequestDTO circular);
        Task<Tuple<bool , string>> DeleteCircularResolutionAsync(deleteCircularRequest dto);
    }
}

using SBIMF.eMeeting.DTO.Master.ForumMaster;


namespace SBIMF.eMeeting.Interface.Master.ForumMaster
{
    public interface IForumRepository
    {
        Task<Tuple<bool, string>> AddForumAsync(ForumCreateRequestDTO dto);
        Task<(bool IsSuccess, string Message, List<ForumAccessResponseDto>? Data)> GetForumAccessByIdAsync(Guid userId, Guid entityId);
        Task<(bool IsSuccess, string Message, ForumDetailsResponseDto? Data)> GetForumByIdAsync(Guid forumId);
        Task<(bool IsSuccess, string Message)> UpdateForumByIdAsync(ForumUpdateRequestDto dto);
        Task<(bool IsSuccess, string Message)> DeleteForumByIdAsync(DeleteForumDTO dto);
        Task<Tuple<bool, string,List<ForumDetailsDTO>>> GetForumDetailsByEntityIdAsync(Guid entityId);
        Task<Tuple<bool, string>> DeleteSelectedForumByIdAsync(string forumIds, Guid deletedBy);

    }

}

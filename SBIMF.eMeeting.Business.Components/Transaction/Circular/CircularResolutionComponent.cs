using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Transaction.Circular;
using SBIMF.eMeeting.Interface.Transaction.Circular;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SBIMF.eMeeting.Business.Components.Transaction.Circular
{
    public class CircularResolutionComponent
    {
        private readonly ICircularResolutionRepository _circularResolutionRepository;
        private readonly CommonComponent _commonComponent;

        public CircularResolutionComponent(ICircularResolutionRepository circularResolutionRepository, CommonComponent commonComponent)
        {
            _circularResolutionRepository = circularResolutionRepository;
            _commonComponent = commonComponent;
        }

        public async Task<ApiResponse<List<CircularResolutionFeedbackDTO>>> GetCircularResolutionDetailsWithFeedbackAsync(Guid circularResolutionId)
        {
            var response= await _circularResolutionRepository.GetCircularResolutionDetailsWithFeedbackAsync(circularResolutionId);
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetCircularResolutionDetails);
            var resultEncryption = _commonComponent.DecryptAllFieldsExcept(response.Data, skipFields);
            return new ApiResponse<List<CircularResolutionFeedbackDTO>>
            {
                IsSuccess = response.IsSuccess,
                Message = response.Message,
                Data = resultEncryption

            };

        }

        public async Task<ApiResponse<List<CircularResolutionFeedbackForViewDTO>>> GetAllCircularResolutionForViewAsync(Guid circularResolutionId)
        {

            var response = await _circularResolutionRepository.GetAllCircularResolutionForViewAsync(circularResolutionId);
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetCircularResolutionDetailsForView);
            var resultEncryption = _commonComponent.DecryptAllFieldsExcept(response.Data, skipFields);
            return new ApiResponse<List<CircularResolutionFeedbackForViewDTO>>
            {
                IsSuccess = response.IsSuccess,
                Message = response.Message,
                Data = resultEncryption

            };
        }
        public async Task<ApiResponse<List<CircularResolutionByForumDTO>>> GetAllCircularResolutionByForumIdAsync(Guid forumId, string year)
        {
            return await _circularResolutionRepository.GetAllCircularResolutionByForumIdAsync(forumId, year);
        }
        public async Task<Tuple<bool, string>> InsertCircularResolutionAsync(InsertCircularResolutionRequestDto request)
        {
            var result = await _circularResolutionRepository.InsertCircularResolutionAsync(request);
            return new Tuple<bool, string>(result.Item1, result.Item2);
        }
        public async Task<Tuple<bool, string>> UpdateCircularResolutionAsync(UpdateCircularResolutionRequest request)
        {
            var result = await _circularResolutionRepository.UpdateCircularResolutionAsync(request);
            return new Tuple<bool, string>(result.Item1, result.Item2);
        }
        
        public async Task<Tuple<bool,string,List<CircularResolutionDto>>> GetCircularResolutionsByForumIdAsync(GetCircularResolutionRequest dto)
        {
            var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetAllCircularResolutionFields);

            var result = await _circularResolutionRepository.GetCircularResolutionsByForumIdAsync(dto.ForumId);
            var data = _commonComponent.DecryptAllFieldsExcept(result.Item3,skipFields);
            
            return new Tuple<bool, string, List<CircularResolutionDto>>(result.Item1,result.Item2,data);
        }


        public async Task<Tuple<bool,string,CircularResolutionDetailsDto>> GetDetailsAsync(GetCircularByIdRequestDTO circular)
        {
            var skipField = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().GetAllCircularResolutionFieldsById);
            var result = await _circularResolutionRepository.GetCircularResolutionDetailsByIdAsync(circular);
            var data = _commonComponent.DecryptAllFieldsExcept(result.Item3, skipField);
            return new Tuple<bool, string, CircularResolutionDetailsDto>(result.Item1, result.Item2,data);
        }

        public async Task<Tuple<bool, string>> DeleteCircularResolutionAsync(deleteCircularRequest dto)
        {
            var result =await _circularResolutionRepository.DeleteCircularResolutionAsync(dto);
            return new Tuple<bool, string>(result.Item1,result.Item2);
        }


    }
}

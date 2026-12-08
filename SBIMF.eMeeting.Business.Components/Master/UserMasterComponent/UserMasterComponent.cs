using AutoMapper;
using Microsoft.AspNetCore.Http;
using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Login;
using SBIMF.eMeeting.DTO.Master.ForumMaster;
using SBIMF.eMeeting.DTO.Master.UserMaster;
using SBIMF.eMeeting.DTO.Transaction.Agenda;
using SBIMF.eMeeting.Infra.Helper;
using SBIMF.eMeeting.Interface;
using SBIMF.eMeeting.Interface.Master.ForumMaster;
using SBIMF.eMeeting.Interface.Master.UserMaster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SBIMF.eMeeting.Business.Components.Master.UserMasterComponent
{
    public class UserMasterComponent
    {
        private readonly CommonComponent _commoncomponent;
        private readonly IUserMasterRepository _userMasterRepository;
        private readonly IEntityRepository _entityRepository;

        private readonly IMapper _mapper;

        public UserMasterComponent(IUserMasterRepository userMasterRepository, CommonComponent commoncomponent, IEntityRepository entityRepository, IMapper mapper)
        {
            _commoncomponent = commoncomponent;
            _userMasterRepository = userMasterRepository;
            _entityRepository = entityRepository;
            _mapper = mapper;
        }

        public async Task<Tuple<bool, string, List<UserDto>>> UserDetailsByEntityId(Guid EntityId)
        {
            var userdetails = await _userMasterRepository.GetAllUserDetailsByEntityAsync(EntityId);
            if (userdetails.Item3 != null)
            {
                foreach (var user in userdetails.Item3)
                {
                    _commoncomponent.DecryptOnlyStringFields(user);
                }
            }

            return Tuple.Create(userdetails.Item1, userdetails.Item2, userdetails.Item3);
        }


        public async Task<Tuple<bool, string>> InsertUserDetails(UserCreateDto user)
        {

            var validator = new UserCreateDtoValidator();
            var result = validator.Validate(user);


            //string str = Enum_EncryptSkippedFields.UserMaster;
            if (!result.IsValid)
            {
                // Take only distinct failed messages
                var errors = result.Errors
                    .Select(e => e.ErrorMessage)
                    .Distinct();

                // Combine them into one string
                var combinedMessage = string.Join(", ", errors);

                return new Tuple<bool, string>(false, combinedMessage);
            }
            else
            {
                var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().UserMaster);


                _commoncomponent.EncryptAllFieldsExcept(user, skipFields);

                //_commoncomponent.EncryptOnlyStringFields(user);

                var resultmessage = await _userMasterRepository.InsertUserDetails(user);
                return new Tuple<bool, string>(resultmessage.Item1, resultmessage.Item2);
            }
        }

        public async Task<Tuple<bool, string>> UpdateUserDetails(UserUpdateDto user)
        {

            var validator = new UserUpdateDtoValidator();
            var result = validator.Validate(user);


            if (!result.IsValid)
            {
                // Take only distinct failed messages
                var errors = result.Errors
                    .Select(e => e.ErrorMessage)
                    .Distinct();

                // Combine them into one string
                var combinedMessage = string.Join(", ", errors);

                return new Tuple<bool, string>(false, combinedMessage);
            }
            else
            {

                //_commoncomponent.EncryptOnlyStringFields(user);
                //_commonComponent.EncryptOnlyStringFields(request);
                var skipFields = new Enum_EncryptFields().GetFeilds(new Enum_EncryptFields().UserMaster);


                _commoncomponent.EncryptAllFieldsExcept(user, skipFields);


                if (!user.DeleteEntityId.StartsWith(",")) user.DeleteEntityId = "," + user.DeleteEntityId;
                if (!user.DeleteEntityId.EndsWith(",")) user.DeleteEntityId = user.DeleteEntityId + ",";
                var resultmessage = await _userMasterRepository.UpdateUserDetails(user);
                return new Tuple<bool, string>(resultmessage.Item1, resultmessage.Item2);
            }
        }

        public async Task<Tuple<bool, string, UserGetById?, string?>> GetUserDetaisByUsername(Guid UserId)
        {
            //var name = _commoncomponent.EncryptText(userName);
            var userByUsername = await _userMasterRepository.GetUserByUserNameAsync(UserId);
            if (userByUsername.Item1)
            {
                string entityIds = null;
                _commoncomponent.DecryptOnlyStringFields(userByUsername.Item3);

                var entityList = await _entityRepository.GetEntityIdsByUserIdAsync(userByUsername.Item3.UserId);
                if (entityList.Item1)
                {
                    entityIds = entityList.Item3;

                }
                else
                {
                    return new Tuple<bool, string, UserGetById?, string?>(entityList.Item1, entityList.Item2, null, null);
                }
                return new Tuple<bool, string, UserGetById?, string?>(userByUsername.Item1, userByUsername.Item2, userByUsername.Item3, entityIds);


            }
            else
            {
                return new Tuple<bool, string, UserGetById?, string?>(userByUsername.Item1, userByUsername.Item2, null, null);
            }


        }


        public async Task<Tuple<bool, string>> DeleteUser(Guid userId)
        {
            var result = await _userMasterRepository.DeleteUserByIdAsync(userId);
            return new Tuple<bool, string>(result.Item1, result.Item2);
        }

        public async Task<Tuple<bool, string, List<UserDto>?>> GetAllCheckerDetailsByEntityId(Guid EntityId)
        {
            var userdetails = await _userMasterRepository.GetAllCheckerDetailsByEntityIdAsync(EntityId);
            if (userdetails.Item3 != null)
            {
                foreach (var user in userdetails.Item3)
                {
                    _commoncomponent.DecryptOnlyStringFields(user);
                }
            }

            return Tuple.Create(userdetails.Item1, userdetails.Item2, userdetails.Item3);
        }


        public async Task<Tuple<bool, string>> DeleteMultipleUsers(string userIds, Guid deletedBy)
        {
            // Validate user input
            if (string.IsNullOrEmpty(userIds))
            {
                return new Tuple<bool, string>(false, "User IDs cannot be empty.");
            }

            if (deletedBy == Guid.Empty)
            {   
                return new Tuple<bool, string>(false, "DeletedBy (performing user) cannot be empty.");
            }

            // Call the repository method to perform the deletion
            var (isSuccess, message) = await _userMasterRepository.DeleteMultipleUsersByIds(userIds, deletedBy);

            return new Tuple<bool, string>(isSuccess, message);
        }

        public async Task<Tuple<bool, string, List<UserDto>>> GetAllUsers()
        {
            var userDetails = await _userMasterRepository.GetAllUserDetailsAsync();
            foreach(var User in userDetails.Item3)
            {
                _commoncomponent.DecryptOnlyStringFields(User);
            }
            if (userDetails.Item3 == null)
            {
                return new Tuple<bool, string, List<UserDto>>(false, "No users found.", null);
            }

            return Tuple.Create(userDetails.Item1, userDetails.Item2, userDetails.Item3);
        }

        public async Task<Tuple<bool, string, List<UserDto>>> GetAllActiveUsers()
        {
            var userDetails = await _userMasterRepository.GetAllActiveUserDetailsAsync();
            foreach (var User in userDetails.Item3)
            {
                _commoncomponent.DecryptOnlyStringFields(User);
            }
            if (userDetails.Item3 == null)
            {
                return new Tuple<bool, string, List<UserDto>>(false, "No users found.", null);
            }

            return Tuple.Create(userDetails.Item1, userDetails.Item2, userDetails.Item3);
        }

        public async Task<Tuple<bool, string, List<UserForForumDto>>> GetUsersByEntityIdAsync(Guid entityId)
        {
            var userDetails= await _userMasterRepository.GetUsersForUserForumByEntityAsync(entityId);
            foreach (var User in userDetails.Item3)
            {
                _commoncomponent.DecryptOnlyStringFields(User);
            }

            return Tuple.Create(userDetails.Item1, userDetails.Item2, userDetails.Item3);
        }
        public async Task<Tuple<bool, string, List<UserForForumDto>>> GetAllCheckersByEntityAndForumAsync(Guid entityId, Guid forumId)
        {
            var userDetails = await _userMasterRepository.GetAllCheckersByEntityAndForumAsync(entityId, forumId);
            foreach (var User in userDetails.Item3)
            {
                _commoncomponent.DecryptOnlyStringFields(User);
            }

            return Tuple.Create(userDetails.Item1, userDetails.Item2, userDetails.Item3);
        }

        public async Task<Tuple<bool, string, List<UserByForumAceessDto>>> GetUsersByForumAccessAsync(GetForumRequestDTO dto)
        {
            var result = await _userMasterRepository.GetUsersByForumAccessAsync(dto.forumId);
            var data = _commoncomponent.DecryptOnlyStringFields(result.Item3);

            return new Tuple<bool, string, List<UserByForumAceessDto>>(result.Item1, result.Item2, data);
        }

        public async Task<ApiResponse<List<UserEmailNotificationDto>>> GetUsersByEmailNotificationsAsync(Guid forumId)
        {
            var result= await _userMasterRepository.GetUsersByEmailNotificationsAsync(forumId);
            var data = _commoncomponent.DecryptOnlyStringFields(result.Data);
            return new ApiResponse<List<UserEmailNotificationDto>>
            {
                IsSuccess = result.IsSuccess,
                Message = result.Message,
                Data = data
            };

        }


    }
}

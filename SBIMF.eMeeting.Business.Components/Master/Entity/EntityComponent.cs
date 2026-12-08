using SBIMF.eMeeting.Business.Components.Common;
using SBIMF.eMeeting.DTO.Master.EntityMaster;
using SBIMF.eMeeting.Interface;

namespace SBIMF.eMeeting.Business.Components
{
    public class EntityComponent
    {
        private readonly IEntityRepository _entityRepository;
        private readonly CommonComponent _commoncomponent;

        public EntityComponent(IEntityRepository entityRepository, CommonComponent commoncomponent)
        {
            _entityRepository = entityRepository;
            _commoncomponent = commoncomponent;
        }

        public async Task<Tuple<bool, string, List<EntityDTO>?>> GetAllEntities()
        {
            var result = await _entityRepository.GetAllEntities();

            if (!result.Item1 || result.Item3 == null || !result.Item3.Any())
            {
                return new Tuple<bool, string, List<EntityDTO>?>(false, result.Item2, null);
            }

            // Example business logic (optional)
            var filtered = result.Item3
                .Where(e => e.IsActive == true)
                .ToList();

            var encryptedData = _commoncomponent.DecryptOnlyStringFields(filtered);

            return new Tuple<bool, string, List<EntityDTO>?>(true, result.Item2, encryptedData);
        }


        public async Task<Tuple<bool, string>> CreateEntityFromForm(EntityFormDto formDto)
        {
            var status = formDto.IsApproved == true ? "Approved" : "Pending";

            var request = new EntityCreateRequestDTO
            {
                EntityName = formDto.EntityName,
                CreatedBy = formDto.CreatedBy,
                EntityShortName = formDto.EntityShortName,
                EntityLogo = formDto.EntityLogo,  
                EntityChecker = formDto.EntityChecker,
                ApproveBy = formDto.ApproveBy,
                EntityMeeting = formDto.EntityMeeting,
                DeclineReason = formDto.DeclineReason,
                EncryptionKey = formDto.EncryptionKey,
                IsApproved = status
            };

            _commoncomponent.EncryptOnlyStringFields(request);

            return await _entityRepository.AddEntityAsync(request);
        }

        public async Task<Tuple<bool, string>> UpdateEntityFromForm(UpdateFormEntityDto formDto)
        {
            var (isSuccess, message, existingEntity) = await GetEntityByIdAsync(formDto.EntityId);
            if (!isSuccess || existingEntity == null)
            {
                return new Tuple<bool, string>(false, "Entity not found.");
            }

            var sendToCheckerStatus = formDto.SendToChecker ? "Pending" : "Approved";

            var request = new UpdateEntityDto
            {
                EntityId = formDto.EntityId,
                EntityName = formDto.EntityName,
                UpdatedBy = formDto.UpdatedBy,
                EntityShortName = formDto.EntityShortName,
                IsEnable = formDto.IsEnable,
                EntityLogo = formDto.EntityLogo,
                EntityChecker = formDto.EntityChecker,
                EntityMeeting = formDto.EntityMeeting,
                SendToChecker = sendToCheckerStatus,
                EncryptionKey = formDto.EncryptionKey
            };

            _commoncomponent.EncryptOnlyStringFields(request);

            var result = await _entityRepository.UpdateEntityAsync(request);
            return new Tuple<bool, string>(result.IsSuccess, result.Message);
        }




        //public async Task<Tuple<bool, string>> UpdateEntityFromForm(UpdateFormEntityDto formDto)
        //{
        //    string? logoPath = formDto.EntityLogo;

        //    if (formDto.EntityLogoFile != null)
        //    {
        //        logoPath = await _fileService.SaveFileAsync(formDto.EntityLogoFile, "Uploads/Entity");
        //    }

        //    var sendToCheckerStatus = formDto.SendToChecker ? "Approved" : "Pending";

        //    var request = new UpdateEntityDto
        //    {
        //        EntityId = formDto.EntityId,
        //        EntityName = formDto.EntityName,
        //        UpdatedBy = formDto.UpdatedBy,
        //        EntityShortName = formDto.EntityShortName,
        //        IsEnable = formDto.IsEnable,
        //        EntityLogo = logoPath,
        //        EntityChecker = formDto.EntityChecker,
        //        EntityMeeting = formDto.EntityMeeting,
        //        SendToChecker = sendToCheckerStatus,
        //        EncryptionKey = formDto.EncryptionKey
        //    };

        //    _commoncomponent.EncryptOnlyStringFields(request);

        //    var result = await _entityRepository.UpdateEntityAsync(request);
        //    return new Tuple<bool, string>(result.IsSuccess, result.Message);
        //}


        public async Task<Tuple<bool, string>> DeleteEntityAsync(DeleteEntityRequestDTO request)
        {
            //if (request.EntityId == null)
            //{
            //    return Tuple.Create(false, "Invalid EntityId");
            //}

            return await _entityRepository.DeleteEntityAsync(request.EntityId,request.DeletedBy);
        }


        public async Task<(bool IsSuccess, string Message, EntityDTO? Entity)> GetEntityByIdAsync(Guid entityId)
        {
            var result = await _entityRepository.GetEntityByIdAsync(entityId);

            if (!result.IsSuccess || result.Entity == null)
            {
                return (false, result.Message, null);
            }
                
            var decryptedEntity = _commoncomponent.DecryptOnlyStringFields(new List<EntityDTO> { result.Entity }).FirstOrDefault();

            return (true, result.Message, decryptedEntity);
        }


        public async Task<Tuple<bool, string, string?>> GetEntityIdsByUserIdAsync(Guid userId)
        {
            var result = await _entityRepository.GetEntityIdsByUserIdAsync(userId);

            if (!result.Item1)
            {
                return new Tuple<bool, string, string?>(false, result.Item2, null);
            }

            return new Tuple<bool, string, string?>(true, result.Item2, result.Item3);
        }

    }

}

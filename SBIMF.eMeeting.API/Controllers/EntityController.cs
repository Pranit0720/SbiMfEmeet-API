using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components;
using SBIMF.eMeeting.DTO.Login;
using SBIMF.eMeeting.DTO.Master.EntityMaster;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class EntityController : ControllerBase
    {
        private readonly EntityComponent _entityComponent;

        public EntityController(EntityComponent entityComponent)
        {
            _entityComponent = entityComponent;
        }

        [HttpGet("GetAllEntities")]
        public async Task<IActionResult> GetAllEntities()
        {
            var (isSuccess, message, data) = await _entityComponent.GetAllEntities();

            if (isSuccess)
            {
                return Ok(new
                {
                    IsSuccess = true,
                    Message = message,
                    Data = data
                });
            }

            return Ok(new
            {
                IsSuccess = false,
                Message = message
            });
        }



        [HttpPost("CreateEntity")]
        public async Task<IActionResult> CreateEntity(EntityFormDto dto)
        {
            var (isSuccess, message) = await _entityComponent.CreateEntityFromForm(dto);

            return Ok(new
            {
                IsSuccess = isSuccess,
                Message = message
            });
        }



        [HttpPost("UpdateEntity")]
        public async Task<IActionResult> UpdateEntity(UpdateFormEntityDto formDto)
        {
            var (isSuccess, message) = await _entityComponent.UpdateEntityFromForm(formDto);

            if (isSuccess)
            {
                return Ok(new
                {
                    IsSuccess = true,
                    Message = message
                });
            }

            return Ok(new
            {
                IsSuccess = false,
                Message = message
            });
        }


        [HttpPost("deleteEntity")]
        public async Task<IActionResult> DeleteEntity(DeleteEntityRequestDTO entity)
        {
            var result = await _entityComponent.DeleteEntityAsync(entity);

            if (result.Item1)
                return Ok(new {Issuccess=result.Item1, message = result.Item2 });

            return Ok(new { Issuccess = result.Item1, message = result.Item2 });
        }

        [HttpGet("GetEntityDetailsById/{id:guid}")]
        public async Task<IActionResult> GetEntityById(Guid id)
        {
            var (isSuccess, message, entity) = await _entityComponent.GetEntityByIdAsync(id);

            if (isSuccess && entity != null)
            {
                return Ok(new
                {
                    IsSuccess = true,
                    Message = message,
                    Data = entity
                });
            }

            return Ok(new
            {
                IsSuccess = false,
                Message = message
            });
        }


        [HttpGet("GetEntityIdsByUserId/{userId:guid}")]
        public async Task<IActionResult> GetEntityIdsByUserId(Guid userId)
        {
            var (isSuccess, message, entityIds) = await _entityComponent.GetEntityIdsByUserIdAsync(userId);


            if (isSuccess)
            {
                return Ok(new
                {
                    IsSuccess = true,
                    Message = message,
                    Data = entityIds
                });
            }

            return Ok(new
            {
                IsSuccess = false,
                Message = message
            });
        }


    }
}

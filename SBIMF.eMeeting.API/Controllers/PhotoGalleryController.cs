using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SBIMF.eMeeting.Business.Components.Transaction.PhotoGallery;
using SBIMF.eMeeting.DTO.Common;
using SBIMF.eMeeting.DTO.Master.EntityMaster;
using SBIMF.eMeeting.DTO.Transaction.PhotoGallery;

namespace SBIMF.eMeeting.API.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class PhotoGalleryController : ControllerBase
    {
        private readonly PhotoGalleryComponent _photoGalleryComponent;

        public PhotoGalleryController(PhotoGalleryComponent photoGalleryComponent)
        {
            _photoGalleryComponent = photoGalleryComponent;
        }

        [HttpGet("GetAllPhotoGallery")]
        public async Task<IActionResult> GetAllEntities(Guid entityId)
        {
            var result = await _photoGalleryComponent.GetAllPhotoGallery(entityId);

            var results = new ApiResponse<List<PhotoGalleryDTO>>
            {
                IsSuccess = result.Item1,
                Message = result.Item2,
                Data = result.Item3
            };
            return Ok(results);
        }



        [HttpPost("AddPhotoGallery")]
        public async Task<IActionResult> AddPhotoGallery([FromBody]PhotoGalleryCreateRequestDTO dto)
        {
            var (isSuccess, message) = await _photoGalleryComponent.AddPhotoGalleryAsync(dto);

            var result = new ApiResponse<object>
            {
                IsSuccess = isSuccess,
                Message = message
            };
            return Ok(result);
            //return Ok(new
            //{
            //    IsSuccess = isSuccess,
            //    Message = message
            //});
        }

        //[HttpPut("Update")]

        //public async Task<IActionResult> Update([FromBody] UpdateAboutUsDto aboutUsDto)

        //{

        //    var (isSuccess, message) = await _aboutUsComponent.Update(aboutUsDto);

        //    var result = new ApiResponse<object>

        //    {

        //        IsSuccess = isSuccess,

        //        Message = message,

        //    };

        //    return Ok(result);

        //}


        //[HttpDelete("Delete")]

        //public async Task<IActionResult> Delete([FromQuery] int aboutUsId)

        //{

        //    var (isSuccess, message) = await _aboutUsComponent.Delete(aboutUsId);

        //    var result = new ApiResponse<object>

        //    {

        //        IsSuccess = isSuccess,

        //        Message = message,

        //    };

        //    return Ok(result);

        //}


        [HttpPost("UpdatePhotoGallery")]
        public async Task<IActionResult> UpdatePhotoGallery(PhotoGalleryUpdateDTO dto)
        {
            var (isSuccess, message) = await _photoGalleryComponent.UpdatePhotoGalleryAsync(dto);

            var result = new ApiResponse<object>

            {

                IsSuccess = isSuccess,

                Message = message,

            };

            return Ok(result);
        }


        [HttpPost("DeletePhotoGallery")]
        public async Task<IActionResult> DeletePhotoGallery(PhotoGalleryDeleteRequestDTO dto)
        {
            var (isSuccess, message) = await _photoGalleryComponent.DeletePhotoGalleryAsync(dto);

            var result = new ApiResponse<object>

            {

                IsSuccess = isSuccess,

                Message = message,

            };

            return Ok(result);
        }

        [HttpGet("GetPhotoGalleryById")]
        public async Task<IActionResult> GetPhotoGalleryById(Guid photoGalleryId)
        {
            var (isSuccess, message, photo) = await _photoGalleryComponent.GetPhotoGalleryByIdAsync(photoGalleryId);

            if (isSuccess && photo != null)
            {
                return Ok(new
                {
                    IsSuccess = true,
                    Message = message,
                    Data = photo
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

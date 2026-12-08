using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Azure.Core;
using Dapper;
using SBIMF.eMeeting.DTO.Master.EntityMaster;
using SBIMF.eMeeting.DTO.Transaction.PhotoGallery;
using SBIMF.eMeeting.Infra.Helper;
using SBIMF.eMeeting.Interface.Transaction.PhotoGallery;

namespace SBIMF.eMeeting.Data.Persistence.Transaction.PhotoGallery
{
    public class PhotoGalleryRepository : IPhotoGalleryRepository
    {
        private readonly DbContext _dbContext;
        public PhotoGalleryRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Tuple<bool, string>> AddPhotoGalleryAsync(PhotoGalleryCreateRequestDTO dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@EntityId", dto.EntityId);
            parameters.Add("@Description", dto.Description);
            parameters.Add("@CreatedBy", dto.CreatedBy);
            parameters.Add("@Photograph", dto.Photograph); 
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync("stp_InsertPhoto", parameters, commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return new Tuple<bool, string>(isSuccess, message);
        }

        public async Task<Tuple<bool, string>> DeletePhotoGalleryAsync(Guid photoGalleryId, Guid deletedBy)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@PhotoGalleryId", photoGalleryId);
            parameters.Add("@DeletedBy", deletedBy);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            await conn.ExecuteAsync(
                "stp_DeletePhotoById",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return Tuple.Create(isSuccess, message);
        }

        public async Task<IEnumerable<PhotoGalleryDTO>> GetAllPhotoGallery(Guid entityId)
        { 
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@EntityId", entityId, DbType.Guid);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var result = await conn.QueryAsync<PhotoGalleryDTO>(
                "stp_GetAllPhoto",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            if (!isSuccess)
                throw new Exception(message);

            return result;

        }


        public async Task<(bool IsSuccess, string Message, PhotoGalleryDTO? photoGalleryDTO)> GetPhotoGalleryByIdAsync(Guid photoGalleryId)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@PhotoGalleryId", photoGalleryId);
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);

            var photo = await conn.QueryFirstOrDefaultAsync<PhotoGalleryDTO>(
                "stp_GetPhotoById",
                parameters,
                commandType: CommandType.StoredProcedure
            );

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return (isSuccess, message, photo);
        }

        public async Task<Tuple<bool, string>> UpdatePhotoGalleryAsync(PhotoGalleryUpdateDTO dto)
        {
            using var conn = _dbContext.CreateConnection();

            var parameters = new DynamicParameters();
            parameters.Add("@PhotoGalleryId", dto.PhotoGalleryId);
            parameters.Add("@Description", dto.Description);
            parameters.Add("@UpdatedBy", dto.UpdatedBy);
            parameters.Add("@Photograph", dto.Photograph);
            parameters.Add("@EntityId", dto.EntityId); 

            // Output parameters
            parameters.Add("@IsSuccess", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 300, direction: ParameterDirection.Output);
               

          await conn.ExecuteAsync ("stp_UpdatePhotoById", parameters, commandType: CommandType.StoredProcedure);

            bool isSuccess = parameters.Get<bool>("@IsSuccess");
            string message = parameters.Get<string>("@Message");

            return Tuple.Create(isSuccess, message);
        }

    }
}

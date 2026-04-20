using Dapper;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;
using System.Data;

namespace TMSWebAPI.Repository
{
    public class UserWarehouseMappingRepository : IUserWarehouseMappingRepository
    {
        public async Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameters
            dynamicParameters.Add("@PageNumber", (object)pageNumber, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SearchText", (object)SearchText, new DbType?(DbType.String), new ParameterDirection?(), new int?(200), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@TotalCount", null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(200), new byte?(), new byte?());

            // Execute Stored Procedure
            var userWarehouseMapping = DataBaseFactory.QuerySP<dynamic>("[dbo].[Usp_MasterUserWarehouseMapping]", dynamicParameters, "UserWarehouseMapping_GetAll");
            var userWarehouseMappingList = userWarehouseMapping.ToList();

            // Prepare Output Result
            var result = new ResultList<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = userWarehouseMappingList
            };

            return result;
        }

        public async Task<ResultById<List<UserWarehouseInfo>>> GetByIdAsync(short UserId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@UserId", (object)UserId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());

            // Execute Stored Procedure
            var userWarehouseMapping = DataBaseFactory.QuerySP<UserWarehouseInfo>("[dbo].[Usp_MasterUserWarehouseMapping_GetById]", dynamicParameters, "UserWarehouseMapping_GetById").ToList();

            // Prepare Output Result
            var result = new ResultById<List<UserWarehouseInfo>>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = userWarehouseMapping
            };

            return result;
        }

        public async Task<UpdateResult> UpdateAsync(MasterUserWarehouseMapping userWarehouseMapping)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter - XML
            dynamicParameters.Add("@XmlUserWarehouseMapping", (object)XmlUtility.XmlSerializeToString((object)userWarehouseMapping), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@UserId", null, new DbType?(DbType.Int16), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());

            // Execute Stored Procedure
            DataBaseFactory.QuerySP("[dbo].[Usp_MasterUserWarehouseMapping_Update]", dynamicParameters, "UserWarehouseMapping_Update");

            // Prepare Output Result
            var result = new UpdateResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                UserId = dynamicParameters.Get<short>("@UserId")
            };

            return result;
        }
    }
}

using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public class VehicleMappingRepository : IVehicleMappingRepository
    {
        public async Task<ResultList<MasterUserVehicleMapping>> GetAll(string? searchText, int pageNumber = 1, int pageSize = 10)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@PageNumber", (object)pageNumber, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SearchText", searchText, DbType.String);
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@TotalCount", null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            var mappings = DataBaseFactory.QuerySP<MasterUserVehicleMapping>("CL_Master_User_Vehicle_Mapping_GetAll", dynamicParameters, "TMS_MasterUserVehicleMapping_GetAll");
            var mappingList = mappings.ToList();

            var result = new ResultList<MasterUserVehicleMapping>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = mappingList
            };

            return result;
        }
      public async Task<ResultById<IEnumerable<dynamic>>> GetById(int userId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@userId", (object)userId, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            var userVehicleMapping = DataBaseFactory.QuerySP<dynamic>(
    "CL_Master_User_Vehicle_Mapping_GetById",
    dynamicParameters,
    "TMS_MasterUserVehicleMapping_GetById").ToList();

            var result = new ResultById<IEnumerable<dynamic>>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = userVehicleMapping
            };

            return result;
        }

            public async Task<Result> Update(MasterUserVehicleMapping masterUserVehicleMapping)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@XmlUserCompanyMapping", (object)XmlUtility.XmlSerializeToString((object)masterUserVehicleMapping), new DbType?(DbType.Xml), new ParameterDirection?(ParameterDirection.Input), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());

            DataBaseFactory.QuerySP("CL_Master_User_Vehicle_Mapping_Update",dynamicParameters,"TMS_MasterUserVehicleMapping_Update");
            var result = new Result()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };

            return result;
        }
    }


}

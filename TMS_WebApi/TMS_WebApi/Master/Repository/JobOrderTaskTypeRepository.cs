//namespace TMSWebAPI.Master.Repository
//{
//    public class JobOrderTaskTypeRepository
//    {
//    }
//}

using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public class JobOrderTaskTypeRepository : IJobOrderTaskTypeRepository
    {
        public async Task<InsertResult> CreateAsync(MasterJobOrderTaskType jobOrderTaskTypeMaster)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlTaskType", (object)XmlUtility.XmlSerializeToString((object)jobOrderTaskTypeMaster), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@TaskTypeId", null, new DbType?(DbType.Byte), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            DataBaseFactory.QuerySP("Usp_MasterJobOrderTaskType_Insert", dynamicParameters, "Insert JobOrderTaskType master");

            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<byte>("@TaskTypeId"),
            };

            return result;
        }

        public async Task<ResultList<dynamic>> GetAllAsync(string? searchText, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null,
  DateTime? endDate = null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameters
            dynamicParameters.Add("@PageNumber", (object)pageNumber, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SearchText", (object)searchText, new DbType?(DbType.String), new ParameterDirection?(), new int?(100), new byte?(), new byte?());
            dynamicParameters.Add("@StartDate", startDate, DbType.Date);
            dynamicParameters.Add("@EndDate", endDate, DbType.Date);
            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@TotalCount", null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            // Execute Stored Procedure
            var jobOrderTaskTypeMaster = DataBaseFactory.QuerySP<dynamic>("[Usp_MasterJobOrderTaskType_GetAll]", dynamicParameters, "JobOrderTaskTypeMasterList _GetAll");
            var jobOrderTaskTypeMasterList = jobOrderTaskTypeMaster.ToList();

            // Prepare Output Result
            var result = new ResultList<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = jobOrderTaskTypeMasterList
            };

            return result;
        }

        public async Task<ResultById<MasterJobOrderTaskType>> GetByIdAsync(string TaskTypeId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@TaskTypeId", (object)TaskTypeId, new DbType?(DbType.Byte), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());

            // Execute Stored Procedure
            var jobOrderTaskTypeMaster = DataBaseFactory.QuerySP<MasterJobOrderTaskType>("[Usp_MasterJobOrderTaskType_GetDetailById]", dynamicParameters, "JobOrderTaskTypeMaster_GetById").FirstOrDefault();

            // Prepare Output Result
            var result = new ResultById<MasterJobOrderTaskType>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = jobOrderTaskTypeMaster
            };

            return result;
        }

        public async Task<Result> UpdateAsync(MasterJobOrderTaskType jobOrderTaskTypeMaster)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@XmlTaskType", (object)XmlUtility.XmlSerializeToString((object)jobOrderTaskTypeMaster), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@DocumentId", null, new DbType?(DbType.Byte), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            // Execute Stored Procedure
            DataBaseFactory.QuerySP("[Usp_MasterJobOrderTaskType_Update]", dynamicParameters, "JobOrderTaskType_Master_Update");

            // Prepare Output Result
            var result = new Result()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };

            return result;
        }
    }
}
//namespace TMSWebAPI.Master.Repository
//{
//    public class JobOrderWorkGroupRepository
//    {
//    }
//}


// JobOrderWorkGroupRepository.cs
using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public class JobOrderWorkGroupRepository : IJobOrderWorkGroupRepository
    {

        public async Task<InsertResult> CreateAsync(MasterJobOrderWorkGroup workGroupMaster)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlWorkGroup", (object)XmlUtility.XmlSerializeToString((object)workGroupMaster), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(500), new byte?(), new byte?());
            dynamicParameters.Add("@WorkGroupId", null, new DbType?(DbType.Byte), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            DataBaseFactory.QuerySP("Usp_MasterJobOrderWorkGroup_Insert", dynamicParameters, "Insert WorkGroup master");

            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<byte?>("@WorkGroupId"),
            };

            return result;
        }


        public async Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10,
               DateTime? startDate = null,
        DateTime? endDate = null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameters
            dynamicParameters.Add("@PageNumber", (object)pageNumber, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SearchText", (object)SearchText, new DbType?(DbType.String), new ParameterDirection?(), new int?(200), new byte?(), new byte?());
            dynamicParameters.Add("@StartDate", startDate, DbType.Date);
            dynamicParameters.Add("@EndDate", endDate, DbType.Date);
            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(200), new byte?(), new byte?());
            dynamicParameters.Add("@TotalCount", null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            // Execute Stored Procedure
            var workGroupMaster = DataBaseFactory.QuerySP<dynamic>("[Usp_MasterJobOrderWorkGroup_GetAll]", dynamicParameters, "WorkGroupMasterList _GetAll");
            var workGroupMasterList = workGroupMaster.ToList();

            // Prepare Output Result
            var result = new ResultList<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = workGroupMasterList
            };

            return result;
        }



        public async Task<ResultById<MasterJobOrderWorkGroup>> GetByIdAsync(string WorkGroupId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@WorkGroupId", (object)Convert.ToByte(WorkGroupId), new DbType?(DbType.Byte), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(200), new byte?(), new byte?());

            // Execute Stored Procedure
            var workGroupMaster = DataBaseFactory.QuerySP<MasterJobOrderWorkGroup>("[Usp_MasterJobOrderWorkGroup_GetDetailById]", dynamicParameters, "WorkGroupMaster_GetById").FirstOrDefault();

            // Prepare Output Result
            var result = new ResultById<MasterJobOrderWorkGroup>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = workGroupMaster
            };

            return result;
        }




        public async Task<Result> UpdateAsync(MasterJobOrderWorkGroup workGroupMaster)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@XmlWorkGroup", (object)XmlUtility.XmlSerializeToString((object)workGroupMaster), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(200), new byte?(), new byte?());
            dynamicParameters.Add("@WorkGroupId", null, new DbType?(DbType.Byte), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            // Execute Stored Procedure
            DataBaseFactory.QuerySP("[Usp_MasterJobOrderWorkGroup_Update]", dynamicParameters, "WorkGroup_Master_Update");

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
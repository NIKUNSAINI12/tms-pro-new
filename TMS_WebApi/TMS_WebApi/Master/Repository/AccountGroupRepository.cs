using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public class AccountGroupRepository : IAccountGroupRepository
    {
        public async Task<InsertResult> CreateAsync(MasterAccountGroup accountGroup)

        {

          
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlAccountGroup", XmlUtility.XmlSerializeToString(accountGroup), DbType.Xml);
            dynamicParameters.Add("@AccountGroupId", null, DbType.Int16, ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 200);

            DataBaseFactory.QuerySP("Usp_MasterAccountGroup_Insert", dynamicParameters, "Insert Account Group");

            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool?>("@IsSuccessfull") ?? false,
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<short?>("@AccountGroupId") ?? 0
            };
            return result;
        }

        public async Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null,
       DateTime? endDate = null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@PageNumber", pageNumber, DbType.Int32);
            dynamicParameters.Add("@PageSize", pageSize, DbType.Int32);
            dynamicParameters.Add("@SearchText", SearchText, DbType.String, size: 200);
            dynamicParameters.Add("@StartDate", startDate, DbType.Date);
            dynamicParameters.Add("@EndDate", endDate, DbType.Date);
            dynamicParameters.Add("@TotalCount", null, DbType.Int32, ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 200);

            var list = DataBaseFactory.QuerySP<dynamic>("Usp_MasterAccountGroup_GetAll", dynamicParameters, "AccountGroup_GetAll").ToList();

            return new ResultList<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = list
            };
        }


        public async Task<ResultById<MasterAccountGroup>> GetByIdAsync(short AccountGroupId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@AccountGroupId", AccountGroupId, DbType.Int16);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 200);

            var resultData = DataBaseFactory.QuerySP<MasterAccountGroup>("Usp_MasterAccountGroup_GetById", dynamicParameters, "AccountGroup_GetById").FirstOrDefault();

            return new ResultById<MasterAccountGroup>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = resultData
            };
        }

        public async Task<Result> UpdateAsync(MasterAccountGroup accountGroup)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlAccountGroup", XmlUtility.XmlSerializeToString(accountGroup), DbType.Xml);
            dynamicParameters.Add("@AccountGroupId", null, DbType.Int16, ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 200);

            DataBaseFactory.QuerySP("Usp_MasterAccountGroup_Update", dynamicParameters, "Update Account Group");

            var result = new Result()
            {
                IsSuccessfull = dynamicParameters.Get<bool?>("@IsSuccessfull") ?? false,
                Message = dynamicParameters.Get<string>("@Message"),
            };
            return result;
        }
    }
}

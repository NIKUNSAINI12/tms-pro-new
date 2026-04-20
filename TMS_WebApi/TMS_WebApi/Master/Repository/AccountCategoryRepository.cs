using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public class AccountCategoryRepository : IAccountCategoryRepository
    {
        public async Task<InsertResult> CreateAsync(MasterAccountCategory accountCategory)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlAccountCategory", XmlUtility.XmlSerializeToString(accountCategory), DbType.Xml);
            dynamicParameters.Add("@AccountCategoryId", null, DbType.Int16, ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 200);

            DataBaseFactory.QuerySP("Usp_MasterAccountCategory_Insert", dynamicParameters, "Insert Account Category");

            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool?>("@IsSuccessfull") ?? false,
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<short?>("@AccountCategoryId") ?? 0
            };
            return result;
        }

        public async Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@PageNumber", pageNumber, DbType.Int32);
            dynamicParameters.Add("@PageSize", pageSize, DbType.Int32);
            dynamicParameters.Add("@SearchText", SearchText, DbType.String, size: 200);

            dynamicParameters.Add("@TotalCount", null, DbType.Int32, ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 200);

            var list = DataBaseFactory.QuerySP<dynamic>("Usp_MasterAccountCategory_GetAll", dynamicParameters, "AccountCategory_GetAll").ToList();

            return new ResultList<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = list.Count(),
                List = list
            };
        }

        public async Task<ResultById<MasterAccountCategory>> GetByIdAsync(short AccountCategoryId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@AccountCategoryId", AccountCategoryId, DbType.Int16);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 200);

            var resultData = DataBaseFactory.QuerySP<MasterAccountCategory>("Usp_MasterAccountCategory_GetById", dynamicParameters, "AccountCategory_GetById").FirstOrDefault();

            return new ResultById<MasterAccountCategory>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = resultData
            };
        }

        public async Task<Result> UpdateAsync(MasterAccountCategory accountCategory)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlAccountCategory", XmlUtility.XmlSerializeToString(accountCategory), DbType.Xml);
            dynamicParameters.Add("@AccountCategoryId", null, DbType.Int16, ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 200);
             
            DataBaseFactory.QuerySP("Usp_MasterAccountCategory_Update", dynamicParameters, "Update Account Category");

            var result = new Result()
            {
                IsSuccessfull = dynamicParameters.Get<bool?>("@IsSuccessfull") ?? false,
                Message = dynamicParameters.Get<string>("@Message"),
            };
            return result;
        }

      
    }
}

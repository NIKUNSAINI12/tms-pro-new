//namespace TMSWebAPI.Master.Repository
//{
//    public class AccountRepository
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
    public class AccountRepository : IAccountRepository
    {
        public async Task<InsertResult> CreateAsync(MasterAccount account)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

          
            dynamicParameters.Add("@XmlAccount", (object)XmlUtility.XmlSerializeToString((object)account), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessful", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@AccountId", null, new DbType?(DbType.Int64), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            DataBaseFactory.QuerySP("Usp_MasterAccount_Insert", dynamicParameters, "Insert Master Account");

            return new InsertResult
            {
                Id = dynamicParameters.Get<long>("@AccountId"),
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessful"),
                Message = dynamicParameters.Get<string>("@Message")
            };
        }

        public async Task<ResultList<dynamic>> GetAll(
         string? searchText,
         int pageNumber = 1,
         int pageSize = 10,
         DateTime? startDate = null,
         DateTime? endDate = null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@PageNumber", (object)pageNumber, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SearchText", (object)searchText, new DbType?(DbType.String), new ParameterDirection?(), new int?(100), new byte?(), new byte?());

            dynamicParameters.Add("@StartDate", startDate, DbType.Date);
            dynamicParameters.Add("@EndDate", endDate, DbType.Date);

            // OUTPUT params
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 255);
            dynamicParameters.Add("@TotalCount", null, DbType.Int32, ParameterDirection.Output);

            var accountList = DataBaseFactory
                .QuerySP<dynamic>("Usp_MasterAccount_GetAll", dynamicParameters, "MasterAccount GetAll").ToList();

            return new ResultList<dynamic>
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = accountList
            };
        }

        public async Task<ResultById<MasterAccount>> GetByIdAsync(string AccountId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            // Input Parameter
            dynamicParameters.Add("@AccountId", (object)AccountId, new DbType?(DbType.Int64), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessful", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());

            var account = DataBaseFactory.QuerySP<MasterAccount>("Usp_MasterAccount_GetById", dynamicParameters, "MasterAccount_GetById").FirstOrDefault();

            return new ResultById<MasterAccount>
            {
                Data = account,
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessful"),
                Message = dynamicParameters.Get<string>("@Message")
            };
        }

        public async Task<Result> UpdateAsync(MasterAccount account)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            //dynamicParameters.Add("@XmlAccount", XmlUtility.XmlSerializeToString(account), DbType.Xml);

            //dynamicParameters.Add("@AccountId", dbType: DbType.Int64, direction: ParameterDirection.Output);
            //dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            //dynamicParameters.Add("@Message", dbType: DbType.String, size: 255, direction: ParameterDirection.Output);


            dynamicParameters.Add("@XmlAccount", (object)XmlUtility.XmlSerializeToString((object)account), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessful", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@AccountId", null, new DbType?(DbType.Int64), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            DataBaseFactory.QuerySP("Usp_MasterAccount_Update", dynamicParameters, "Update Master Account");

            return new Result
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessful"),
                Message = dynamicParameters.Get<string>("@Message")
            };
        }


        public async Task<IEnumerable<ChartOfAccount>> GetChartOfAccountAsync()
        {
            return await Task.Run(() =>
            {
                return DataBaseFactory.QuerySP<ChartOfAccount>(
                    "Usp_MasterAccount_GetChartOfAccount", null, "Account Master - GetChartOfAccount"
                );
            });
        }



    }
}

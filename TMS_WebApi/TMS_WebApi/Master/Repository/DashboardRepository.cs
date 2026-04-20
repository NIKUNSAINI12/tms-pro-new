using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public class DashboardRepository: IDashboardRepository
    {
        public async Task<ResultById<dynamic>> GetMasterDashboardStats(
      long? companyId,
      long? locationId,
      long? userId,
      DateTime? fromDate = null,
      DateTime? toDate = null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@CompanyId", companyId, DbType.Int64);
            dynamicParameters.Add("@LocationId", locationId, DbType.Int64);
            dynamicParameters.Add("@UserId", userId, DbType.Int64);
            dynamicParameters.Add("@FromDate", fromDate, DbType.DateTime);
            dynamicParameters.Add("@ToDate", toDate, DbType.DateTime);
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 255);

            var dashboardData = DataBaseFactory.QuerySP<dynamic>(
                "USP_Get_Master_Dashboard_Statistics",
                dynamicParameters,
                "TMS_MasterDashboard_GetStats"
            ).ToList();

            var result = new ResultById<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = dashboardData
            };

            return result;
        }


    }
}

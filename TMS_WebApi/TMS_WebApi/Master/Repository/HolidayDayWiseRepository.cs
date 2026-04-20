using TMSWebAPI.Helper;
using TMSWebAPI.Models;
using Dapper;
using System.Data;

namespace TMSWebAPI.Repository
{
    public class HolidayDayWiseRepository : BaseRepository, IHolidayDayWiseRepository
    {
        // ✅ GET ALL
        public async Task<ResultList<MasterGenerals>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@PageNumber", pageNumber, DbType.Int32);
            dynamicParameters.Add("@PageSize", pageSize, DbType.Int32);
            dynamicParameters.Add("@SearchText", SearchText, DbType.String, size: 200);

            dynamicParameters.Add("@TotalCount", null, DbType.Int32, ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 200);

            var holidays = DataBaseFactory.QuerySP<MasterGenerals>(
                "Usp_MasterHolidayDayWise_GetAll",
                dynamicParameters,
                "HolidayDayWise - GetAll");

            var holidayList = holidays.ToList();

            var result = new ResultList<MasterGenerals>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = holidayList.Count(),
                List = holidayList
            };

            return result;
        }

        public async Task<InsertResult> InsertAsync(MasterHolidayDayWise objMasterHolidayDayWise)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@XmlHoliday", XmlUtility.XmlSerializeToString(objMasterHolidayDayWise), DbType.Xml);
            param.Add("@HolidayId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            param.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            param.Add("@Message", dbType: DbType.String, size: 255, direction: ParameterDirection.Output);

            // Execute SP
            DataBaseFactory.QuerySP(
                "Usp_MasterHolidayDayWise_Insert",
                param,
                "HolidayDayWise - Insert"
            );

            return new InsertResult
            {
                IsSuccessfull = param.Get<bool?>("@IsSuccessfull") ?? false,
                Message = param.Get<string>("@Message"),
                Id = param.Get<int?>("@HolidayId") ?? 0
            };
        }

    }
}

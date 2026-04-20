// Repository/RequestLogRepository.cs
using Dapper;
using System.Data;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public class RequestLogRepository : IRequestLogRepository
    {
        public async Task<InsertResult> InsertRequestLogAsync(RequestLog requestLog)
        {
            try
            {
                DynamicParameters dynamicParameters = new DynamicParameters();

                dynamicParameters.Add("@XmlRequestLog",
                    XmlUtility.XmlSerializeToString(requestLog),
                    DbType.Xml);

                dynamicParameters.Add("@LogId",
                    null,
                    DbType.Int64,
                    ParameterDirection.Output);

                dynamicParameters.Add("@IsSuccessful",
                    null,
                    DbType.Boolean,
                    ParameterDirection.Output);

                dynamicParameters.Add("@Message",
                    null,
                    DbType.String,
                    ParameterDirection.Output,
                    255);

                await Task.Run(() =>
                    DataBaseFactory.QuerySP("Usp_RequestLog_Insert",
                    dynamicParameters,
                    "RequestLog_Insert")
                );

                var result = new InsertResult
                {
                    IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessful"),
                    Message = dynamicParameters.Get<string>("@Message"),
                    Id = dynamicParameters.Get<long>("@LogId")
                };

                return result;
            }
            catch (Exception ex)
            {
                // Don't throw - logging should never crash the app
                return new InsertResult
                {
                    IsSuccessfull = false,
                    Message = $"Failed to log request: {ex.Message}",
                    Id = 0
                };
            }
        }
    }
}
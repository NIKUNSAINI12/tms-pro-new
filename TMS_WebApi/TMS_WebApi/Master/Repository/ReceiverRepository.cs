
using TMSWebAPI.Helper;
using TMSWebAPI.Models;

using Dapper;

using System.Data;


namespace TMSWebAPI.Repository
{
    public class ReceiverRepository : BaseRepository, IReceiverRepository
    {
        public async Task<ResultList<MasterReceiver>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@PageNumber", pageNumber, DbType.Int32);
            dynamicParameters.Add("@PageSize", pageSize, DbType.Int32);
            dynamicParameters.Add("@SearchText", SearchText, DbType.String, size: 200);

            dynamicParameters.Add("@TotalCount", null, DbType.Int32, ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 200);

            // Execute Stored Procedure
            var receivers = DataBaseFactory.QuerySP<MasterReceiver>("Usp_MasterReceiver_GetAll", dynamicParameters, "Receiver Master - GetAll");
            var receiverList = receivers.ToList();

            // Prepare Output Result
            var result = new ResultList<MasterReceiver>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = receiverList.Count,
                List = receiverList
            };

            return result;
        }

        public async Task<ResultById<MasterReceiver>> GetByIdAsync(short id)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@ReceiverId", id, DbType.Int16);

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 255);

            // Execute Stored Procedure
            var receiver = DataBaseFactory.QuerySP<MasterReceiver>("Usp_MasterReceiver_GetById", dynamicParameters, "Receiver Master - GetById").FirstOrDefault();

            // Prepare Output Result
            var result = new ResultById<MasterReceiver>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = receiver
            };

            return result;
        }

        public async Task<InsertResult> InsertAsync(MasterReceiver objMasterReceiver)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@XmlReceiver", XmlUtility.XmlSerializeToString(objMasterReceiver), DbType.Xml);

            // Output Parameters
            dynamicParameters.Add("@ReceiverId", null, DbType.Byte, ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 255);

            // Execute Stored Procedure
            DataBaseFactory.QuerySP("Usp_MasterReceiver_Insert", dynamicParameters, "Receiver Master - Insert");

            // Prepare Output Result
            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<byte>("@ReceiverId")
            };

            return result;
        }

        public async Task<Result> UpdateAsync(MasterReceiver objMasterReceiver)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@XmlReceiver", XmlUtility.XmlSerializeToString(objMasterReceiver), DbType.Xml);

            // Output Parameters
            dynamicParameters.Add("@ReceiverId", null, DbType.Byte, ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 255);

            // Execute Stored Procedure
            DataBaseFactory.QuerySP("Usp_MasterReceiver_Update", dynamicParameters, "Receiver Master - Update");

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
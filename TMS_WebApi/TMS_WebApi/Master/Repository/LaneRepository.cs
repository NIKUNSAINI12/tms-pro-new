using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public class LaneRepository: ILaneRepository
    {

        public IEnumerable<AutoCompleteResult> GetLaneCustomer(long CompanyId=1)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@CompanyId", (object)CompanyId, new DbType?(DbType.Byte), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            return DataBaseFactory.QuerySP<AutoCompleteResult>("Usp_MasterCustomer_GetLaneCustomer", (object)dynamicParameters, "LaneRepository - GetLaneCustomer");
        }



        // LaneMaster GetList
        public async Task<Result<List<LaneDetail>>> GetLaneListAsync(short customerId, bool? isActive, byte companyId=1)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameters
            dynamicParameters.Add("@CompanyId", companyId, DbType.Byte);
            dynamicParameters.Add("@CustomerId", customerId, DbType.Int16);
            if (isActive != null)
                dynamicParameters.Add("@IsActive", (object)isActive, new DbType?(DbType.Byte), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 500);

            // Execute Stored Procedure
            var laneList = await DataBaseFactory.QuerySPAsync<LaneDetail>("Usp_LaneMaster_GetList",dynamicParameters,"Lane Master - GetList");

            // Prepare Result
            var result = new Result<List<LaneDetail>>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = laneList.ToList()
            };

            return result;
        }


      
        public async Task<InsertResult> InsertLaneAsync(long CompanyId, long CustomerId, Lane lane)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameters
            dynamicParameters.Add("@CompanyId", CompanyId, DbType.Byte);
            dynamicParameters.Add("@CustomerId", CustomerId, DbType.Int16);
            dynamicParameters.Add("@XmlLane", XmlUtility.XmlSerializeToString(lane), DbType.Xml);

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            // Execute Stored Procedure (await is important)
            await DataBaseFactory.QuerySPAsync(
                "Usp_LaneMaster_Insert",
                dynamicParameters,
                "Lane Master - Insert"
            );

            // Prepare Result
            return new InsertResult
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };
        }



    }
}

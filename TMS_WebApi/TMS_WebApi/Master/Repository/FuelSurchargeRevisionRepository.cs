using TMSWebAPI.Helper;
using TMSWebAPI.Models;
using Dapper;
using System.Data;

namespace TMSWebAPI.Repository
{
    public class FuelSurchargeRevisionRepository : BaseRepository, IFuelSurchargeRevisionRepository
    {
        public async Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@PageNumber", pageNumber, DbType.Int32);
            dynamicParameters.Add("@PageSize", pageSize, DbType.Int32);
            dynamicParameters.Add("@SearchTerm", SearchText, DbType.String, size: 200);

            dynamicParameters.Add("@TotalCount", null, DbType.Int32, ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessful", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 200);

            // Execute Stored Procedure
            var fuelSurchargeRevisions = DataBaseFactory.QuerySP<dynamic>("Usp_FuelSurchargeRevision_GetAll", dynamicParameters, "FuelSurchargeRevision Master - GetAll");
            var fuelSurchargeRevisionList = fuelSurchargeRevisions.ToList();

            // Prepare Output Result
            var result = new ResultList<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessful"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = fuelSurchargeRevisionList.Count,
                List = fuelSurchargeRevisionList
            };

            return result;
        }

        public async Task<ResultById<dynamic>> GetByIdAsync(short id)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@RevisionId", id, DbType.Int16);

            // Output Parameters
            dynamicParameters.Add("@IsSuccessful", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 255);

            // Execute Stored Procedure
            var fuelSurchargeRevision = DataBaseFactory.QuerySP<dynamic>("Usp_FuelSurchargeRevision_GetById", dynamicParameters, "FuelSurchargeRevision Master - GetById").FirstOrDefault();

            // Prepare Output Result
            var result = new ResultById<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessful"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = fuelSurchargeRevision
            };

            return result;
        }

        public async Task<InsertResult> InsertAsync(FuelSurchargeRevision objFuelSurchargeRevision)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@XmlFuelSurchargeRevision", XmlUtility.XmlSerializeToString(objFuelSurchargeRevision), DbType.Xml);

            // Output Parameters
            dynamicParameters.Add("@RevisionId", dbType: DbType.Int16, direction: ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessful", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, size: -1, direction: ParameterDirection.Output); // -1 for NVARCHAR(MAX)

            //// Execute Stored Procedure
            //DataBaseFactory.QuerySP("Usp_FuelSurchargeRevision_Insert", dynamicParameters, "FuelSurchargeRevision Master - Insert");
            await DataBaseFactory.QuerySPAsync("Usp_FuelSurchargeRevision_Insert", dynamicParameters, "FuelSurchargeRevision Master - Insert");




            // Prepare Output Result
            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessful"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<short>("@RevisionId") 
            };
            return result;
        }

        public async Task<Result> UpdateAsync(FuelSurchargeRevision objFuelSurchargeRevision)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@XmlFuelSurchargeRevision", XmlUtility.XmlSerializeToString(objFuelSurchargeRevision), DbType.Xml);

            // Output Parameters
            dynamicParameters.Add("@RevisionId", null, DbType.Int16, ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessful", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 255);

            // Execute Stored Procedure
            DataBaseFactory.QuerySP("Usp_FuelSurchargeRevision_Update", dynamicParameters, "FuelSurchargeRevision Master - Update");

            // Prepare Output Result
            var result = new Result()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessful"),
                Message = dynamicParameters.Get<string>("@Message")
            };

            return result;
        }
    }
}
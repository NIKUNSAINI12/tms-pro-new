//namespace TMSWebAPI.Master.Repository
//{
//    public class VehicleColdChainRateRepository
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
    public class VehicleColdChainRateRepository : IVehicleColdChainRateRepository
    {
        public async Task<InsertResult> InsertUpdateAsync(MasterVehicleColdChainRate masterVehicleColdChainRate)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlVehicleColdChainRate", (object)XmlUtility.XmlSerializeToString((object)masterVehicleColdChainRate), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@VehicleId", (object)masterVehicleColdChainRate.VehicleId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(200), new byte?(), new byte?());

            DataBaseFactory.QuerySP("Usp_MasterVehicle_ColdChainRate_InsertUpdate", dynamicParameters, "InsertUpdate Vehicle ColdChain Rate");

            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };

            return result;
        }

        public async Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameters
            dynamicParameters.Add("@PageNo", (object)pageNumber, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SearchText", (object)SearchText, new DbType?(DbType.String), new ParameterDirection?(), new int?(100), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(200), new byte?(), new byte?());
            dynamicParameters.Add("@TotalCount", null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            // Execute Stored Procedure
            var vehicleColdChainRates = DataBaseFactory.QuerySP<dynamic>("[Usp_MasterVehicle_ColdChainRate_GetAll]", dynamicParameters, "VehicleColdChainRate _GetAll");
            var vehicleColdChainRateList = vehicleColdChainRates.ToList();

            // Prepare Output Result
            var result = new ResultList<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = vehicleColdChainRateList
            };

            return result;
        }

        public async Task<ResultById<MasterVehicleColdChainRate>> GetByIdAsync(string VehicleId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@VehicleId", (object)VehicleId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(200), new byte?(), new byte?());

            // Execute Stored Procedure
            var vehicleColdChainRate = DataBaseFactory.QuerySP<MasterVehicleColdChainRate>("[Usp_MasterVehicle_ColdChainRate_GetById]", dynamicParameters, "VehicleColdChainRate_GetById").FirstOrDefault();

            // Prepare Output Result
            var result = new ResultById<MasterVehicleColdChainRate>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = vehicleColdChainRate
            };

            return result;
        }
    }
}
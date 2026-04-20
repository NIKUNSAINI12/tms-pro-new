using TMSWebAPI.Helper;
using TMSWebAPI.Models;
using Dapper;
using System.Data;

namespace TMSWebAPI.Repository
{
    public class VehicleCapacityRateRepository : BaseRepository, IVehicleCapacityRateRepository
    {
        public async Task<ResultList<MasterVehicleCapacityRate>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@PageNumber", pageNumber, DbType.Int32);
            dynamicParameters.Add("@PageSize", pageSize, DbType.Int32);
            dynamicParameters.Add("@SearchText", SearchText, DbType.String, size: 200);
            dynamicParameters.Add("@TotalCount", null, DbType.Int32, ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 200);

            // Execute Stored Procedure
            var vehicleCapacityRates = DataBaseFactory.QuerySP<MasterVehicleCapacityRate>("Usp_MasterVehicle_CapacityRate_GetAll", dynamicParameters, "Vehicle Capacity Rate Master - GetAll");
            var vehicleCapacityRateList = vehicleCapacityRates.ToList();

            // Prepare Output Result
            var result = new ResultList<MasterVehicleCapacityRate>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = vehicleCapacityRateList.Count(),
                List = vehicleCapacityRateList
            };
            return result;
        }

        public async Task<ResultById<MasterVehicleCapacityRate>> GetByIdAsync(short id)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            // Input Parameter
            dynamicParameters.Add("@VendorId", id, DbType.Int16);
            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 255);

            // Execute Stored Procedure - This will return 2 result sets
            // Execute SP and get results in tuple
            var tuple = DataBaseFactory.QueryMultipleSP<MasterVehicleCapacityRate, VehicleCapacityRateDetail>(
                            "Usp_MasterVehicle_CapacityRate_GetById",
                            dynamicParameters,
                            "Vehicle Capacity Rate Master - GetById");

            // Extract master record
            var vehicleCapacityRate = tuple.Item1.FirstOrDefault();

            // Attach details
            if (vehicleCapacityRate != null)
                vehicleCapacityRate.Details = tuple.Item2.ToList();

            //return vehicleCapacityRate;


            // Prepare Output Result
            var result = new ResultById<MasterVehicleCapacityRate>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = vehicleCapacityRate
            };
            return result;
        }

        //public async Task<InsertResult> InsertAsync(MasterVehicleCapacityRate objMasterVehicleCapacityRate)
        //{
        //    DynamicParameters dynamicParameters = new DynamicParameters();
        //    // Input Parameter
        //    dynamicParameters.Add("@XmlVehicleCapacityRate", XmlUtility.XmlSerializeToString(objMasterVehicleCapacityRate), DbType.Xml);

        //    dynamicParameters.Add("@VendorId", (object)objMasterVehicleCapacityRate.VendorId, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //    // Output Parameters
        //   // dynamicParameters.Add("@VendorId", null, DbType.Int16, ParameterDirection.Output);
        //    dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
        //    dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 255);

        //    // Execute Stored Procedure
        //    DataBaseFactory.QuerySP("Usp_MasterVehicle_CapacityRate_InsertUpdate", dynamicParameters, "Vehicle Capacity Rate Master - Insert");

        //    // Prepare Output Result
        //    var result = new InsertResult()
        //    {
        //        IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
        //        Message = dynamicParameters.Get<string>("@Message")
        //    };
        //    return result;
        //}



        public async Task<InsertResult> InsertAsync(MasterVehicleCapacityRate objMasterVehicleCapacityRate)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input params
            dynamicParameters.Add("@XmlVehicleCapacityRate", XmlUtility.XmlSerializeToString(objMasterVehicleCapacityRate), DbType.Xml);
            dynamicParameters.Add("@VendorId", objMasterVehicleCapacityRate.VendorId, DbType.Int16);

            // Output params
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, size: 200, direction: ParameterDirection.Output);

            // Execute SP
            DataBaseFactory.QuerySP("Usp_MasterVehicle_CapacityRate_InsertUpdate", dynamicParameters);

            // Return result
            return new InsertResult
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };
        }


    }
}
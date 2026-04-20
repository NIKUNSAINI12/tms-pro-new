// VehicleRepository.cs
using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public class VehicleRepository : IVehicleRepository
    {
        public async Task<InsertResult> CreateAsync(MasterVehicle vehicleMaster)
        {

            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlVehicle", (object)XmlUtility.XmlSerializeToString((object)vehicleMaster), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            dynamicParameters.Add("@VehicleId", null, new DbType?(DbType.Int16), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(200), new byte?(), new byte?());

            DataBaseFactory.QuerySP("Usp_MasterVehicle_Insert", dynamicParameters, "Insert Vehicle master");

            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<short>("@VehicleId"),
            };

            return result;
        }

        public async Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null,
          DateTime? endDate = null,long?companyId=null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameters
            dynamicParameters.Add("@PageNumber", (object)pageNumber, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SearchText", (object)SearchText, new DbType?(DbType.String), new ParameterDirection?(), new int?(200), new byte?(), new byte?());
            dynamicParameters.Add("@StartDate", startDate, DbType.Date);
            dynamicParameters.Add("@EndDate", endDate, DbType.Date);
            dynamicParameters.Add("@LoginCompanyId", companyId, DbType.Int64);
            // Output Parameters
            dynamicParameters.Add("@TotalCount", null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(200), new byte?(), new byte?());

            // Execute Stored Procedure
            var vehicleMaster = DataBaseFactory.QuerySP<dynamic>("[Usp_MasterVehicle_GetAll]", dynamicParameters, "VehicleMasterList _GetAll");
            var vehicleMasterList = vehicleMaster.ToList();

            // Prepare Output Result
            var result = new ResultList<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),

                List = vehicleMasterList
            };

            return result;
        }

        public async Task<ResultById<MasterVehicle>> GetByIdAsync(short VehicleId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@VehicleId", (object)VehicleId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(200), new byte?(), new byte?());

            // Execute Stored Procedure (returns multiple result sets)
            var multipleResultSets = DataBaseFactory.QueryMultipleSP<MasterVehicle, MasterVehicleDetail>(
                "[Usp_MasterVehicle_GetById]",
                dynamicParameters,
                "VehicleMaster_GetById"
            );

            // Extract the first result set (Master data)
            MasterVehicle masterVehicle = multipleResultSets.Item1.FirstOrDefault();

            // Extract the second result set (Detail data)
            MasterVehicleDetail masterDetail = multipleResultSets.Item2.FirstOrDefault();

            // Assign detail into master
            if (masterVehicle != null)
            {
                masterVehicle.MasterVehicleDetail = masterDetail;
            }

            // Prepare Output Result
            var result = new ResultById<MasterVehicle>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = masterVehicle
            };

            return result;
        }


        public async Task<Result> UpdateAsync(MasterVehicle vehicleMaster)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@XmlVehicle", (object)XmlUtility.XmlSerializeToString((object)vehicleMaster), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@VehicleId", null, new DbType?(DbType.Int16), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(200), new byte?(), new byte?());

            // Execute Stored Procedure
            DataBaseFactory.QuerySP("[Usp_MasterVehicle_Update]", dynamicParameters, "Vehicle_Master_Update");

            // Prepare Output Result
            var result = new Result()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };

            return result;
        }
      
        
        public async Task<Result<bool>> IsVehicleNoAvailableAsync(string vehicleNo, short? vehicleId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input
            dynamicParameters.Add("@VehicleId", vehicleId, DbType.Int16);
            dynamicParameters.Add("@VehicleNo", vehicleNo, DbType.String);

            // Output
            dynamicParameters.Add("@IsAvailable", dbType: DbType.Boolean, direction: ParameterDirection.Output);

            // EXECUTE SP
            DataBaseFactory.QuerySP(
                "Usp_MasterVehicle_IsNameAvailable",
                dynamicParameters,
                "VehicleMaster_IsVehicleNoAvailable"
            );

            // Get Output
            bool isAvailable = dynamicParameters.Get<bool>("@IsAvailable");

            // Return Standard Result
            return new Result<bool>
            {
                IsSuccessfull = true,
                Message = isAvailable ? "Vehicle No is available" : "Vehicle No already exists",
                Data = isAvailable
            };



        }









        public async Task<ResultList<dynamic>> GetAutoCompleteVehicleList(string vehicleNo,long? companyId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input parameters
            dynamicParameters.Add("@VehicleNo", (object)vehicleNo, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@CompanyId", (object)companyId, new DbType?(DbType.Int64), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Execute SP
            var list = DataBaseFactory.QuerySP<dynamic>(
                            "Usp_MasterVehicle_GetAutoCompleteVehicleList",
                            dynamicParameters,
                            "Usp_MasterVehicle_GetAutoCompleteVehicleList")
                        .ToList();

            return new ResultList<dynamic>
            {
                Data = list
            };
        }




        public AutoCompleteResult IsVehicleNoExist(string vehicleNo)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("@VehicleNo", (object)vehicleNo, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            return DataBaseFactory
                .QuerySP<AutoCompleteResult>(
                    "Usp_MasterVehicle_IsVehicleNoExist",
                    parameters,
                    "Vehicle Master - IsVehicleNoExist")
                .FirstOrDefault();
        }



        //    public ModelResponse GetVehicleDetail(string vehicleNo)
        //    {
        //        ModelResponse result = new ModelResponse();

        //        try
        //        {
        //            string apiUrl = "https://tmsapis.cjdarcl.com/automate/autoapi/run/fe9dbb05-c8e9-41a5-8089-c998a90d4420";

        //            var headers = new Dictionary<string, string>
        //        {
        //            { "token", "zdWIiOiIxMjM0NTY3ODkwIiwibmFtZSI6IkpvaG4gRG9lIiwiaWF0IjoxNTE2MjM5MDIyfQ" }
        //        };

        //            ServicePointManager.SecurityProtocol =
        //                  SecurityProtocolType.Tls
        //                | SecurityProtocolType.Tls11
        //                | SecurityProtocolType.Tls12
        //                | SecurityProtocolType.Ssl3;

        //            // Prepare Request
        //            ModelResponse req = new ModelResponse
        //            {
        //                tag = "vehicle",
        //                licenseNo = "",
        //                dob = "",
        //                vehicleNo = vehicleNo
        //            };

        //            var json = JsonConvert.SerializeObject(req);

        //            WebtelSendingJsonData http = new WebtelSendingJsonData();
        //            string responseText = http.newRequest("POST", apiUrl, json, headers);


        //            // Case 1: Direct Data JSON
        //            if (!responseText.Contains("status"))
        //            {
        //                result = JsonConvert.DeserializeObject<MasterVehicleResponseApi>(responseText);

        //                if (string.IsNullOrEmpty(result.status))
        //                {
        //                    result.IsSuccessfull = true;
        //                }
        //                else
        //                {
        //                    result.IsSuccessfull = false;
        //                    result.ErrorMessage = "Data not found";
        //                }

        //                return result;
        //            }

        //            // Case 2: Error JSON
        //            var vehicleRoot = JsonConvert.DeserializeObject<VehicleRoot>(responseText);

        //            if (vehicleRoot?.error?.error != null)
        //            {
        //                result.IsSuccessfull = false;
        //                result.ErrorMessage = vehicleRoot.error.error;
        //            }
        //            else
        //            {
        //                result.IsSuccessfull = false;
        //                result.ErrorMessage = "Data not found";
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            result.IsSuccessfull = false;
        //            result.ErrorMessage = ex.Message;
        //        }

        //        return result;
        //    }
        //}




    }
}

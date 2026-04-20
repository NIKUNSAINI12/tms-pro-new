using Dapper;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public class DriverRepository : IDriverRepository
    {

        //public async Task<InsertResult> CreateAsync(MasterDriver masterDriver)
        //{
        //    DynamicParameters parameters = new DynamicParameters();
        //    parameters.Add("@XmlDriver", XmlUtility.XmlSerializeToString(masterDriver), DbType.Xml);

        //    var result = DataBaseFactory
        //        .QuerySP<InsertResult>("Usp_MasterDriver_Insert", parameters, "Driver Master - Insert")
        //        .FirstOrDefault();

        //    // ✅ Add logging
        //    Console.WriteLine($"Insert Result - IsSuccessfull: {result?.IsSuccessfull}, DocumentId: {result?.Id}");


        //    return result ?? new InsertResult
        //    {
        //        IsSuccessfull = false,
        //        Message = "Insert failed"
        //    };
        //}

        public async Task<InsertResult> CreateAsync(MasterDriver masterDriver)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // ✅ SAME XML serialization style
            dynamicParameters.Add(
                "@XmlDriver",
                XmlUtility.XmlSerializeToString(masterDriver),
                DbType.Xml
            );

            // Execute SP and READ SELECT RESULT
            var result = DataBaseFactory
                .QuerySP<InsertResult>(
                    "Usp_MasterDriver_Insert",
                    dynamicParameters,
                    "Insert Driver"
                )
                .FirstOrDefault();

            return new InsertResult
            {
                IsSuccessfull = result?.IsSuccessfull ?? false,
                documentId = result?.documentId ?? 0,   // ✅ NOW COMES CORRECT           // ✅ DriverId
                documentNo = result?.documentNo,   // ✅ NOW COMES CORRECT           // ✅ DriverId
                Message = result != null ? "Driver created successfully" : "Driver insert failed"
            };

        }




        public async Task<InsertResult> DocumentInsertAsync(DriverDocument driverDocument)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add(
                "@XmlDriverDocument",
                XmlUtility.XmlSerializeToString(driverDocument),
                DbType.Xml
            );

            // ✅ Execute SP (no result expected)
            DataBaseFactory.QuerySP(
                "Usp_MasterDriver_DocumentInsert",
                parameters,
                "Driver Master - Document Insert"
            );

            // ✅ If no exception → success
            return new InsertResult
            {
                IsSuccessfull = true,
                Message = "Driver document inserted successfully"
            };
        }


        public async Task<short> DocumentUpdateAsync(DriverDocument driverDocument)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@XmlDocumentUpdate", XmlUtility.XmlSerializeToString(driverDocument), DbType.Xml);
            dynamicParameters.Add("@DriverId", null, DbType.Int16, ParameterDirection.Output);

            DataBaseFactory.QuerySP("Usp_MasterDriver_DocumentUpdate", dynamicParameters, "Master Driver - DocumentUpdate");

            return dynamicParameters.Get<short>("@DriverId");
        }


        public async Task<InsertResult> UpdateAsync(MasterDriver masterDriver)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@XmlDriver", XmlUtility.XmlSerializeToString(masterDriver), DbType.Xml);


            // Execute SP and READ SELECT RESULT
            var result = DataBaseFactory
                .QuerySP<InsertResult>(
                    "Usp_MasterDriver_Update",
                    dynamicParameters,
                    "Insert Driver"
                )
                .FirstOrDefault();

            return new InsertResult
            {
                IsSuccessfull = result?.IsSuccessfull ?? false,
                documentId = result?.documentId ?? 0,   // ✅ NOW COMES CORRECT           // ✅ DriverId
                Message = result != null ? "Driver update successfully" : "Driver update failed"
            };


        }


        public async Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null, DateTime? endDate = null, long?companyId=null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@PageNumber", pageNumber, DbType.Int32);
            dynamicParameters.Add("@PageSize", pageSize, DbType.Int32);
            dynamicParameters.Add("@SearchText", SearchText, DbType.String, size: 200);
            dynamicParameters.Add("@StartDate", startDate, DbType.Date);
            dynamicParameters.Add("@EndDate", endDate, DbType.Date);
            dynamicParameters.Add("@LoginCompanyId", companyId, DbType.Int64);
            dynamicParameters.Add("@TotalCount", null, DbType.Int32, ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 200);

            var driverMaster = DataBaseFactory.QuerySP<dynamic>("Usp_MasterDriver_GetAll", dynamicParameters, "DriverMasterList_GetAll");
            var driverMasterList = driverMaster.ToList();

            return new ResultList<dynamic>
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = driverMasterList
            };
        }

        public async Task<Result<MasterDriver>> GetByIdAsync(short driverId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@DriverId", driverId, DbType.Int16);

            var result = DataBaseFactory
                .QueryMultipleSP<MasterDriver, DriverDocument>(
                    "Usp_MasterDriver_GetById",
                    parameters,
                    "Driver Master - GetById"
                );

            var driver = result?.Item1?.FirstOrDefault();

            if (driver != null)
            {
                driver.DocumentDetails = result.Item2?.ToList() ?? new List<DriverDocument>();

                return new Result<MasterDriver>
                {
                    IsSuccessfull = true,                 // ✅ IMPORTANT
                    Message = "Driver fetched successfully",
                    Data = driver
                };
            }

            return new Result<MasterDriver>
            {
                IsSuccessfull = false,
                Message = "Driver not found",
                Data = null
            };
        }


   
        public async Task<AutoCompleteResult> IsDriverNameExistByLocationAsync(string driverName, long locationId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@DriverName", driverName, DbType.String);
            dynamicParameters.Add("@LocationId", locationId, DbType.Int64);

            return DataBaseFactory.QuerySP<AutoCompleteResult>("Usp_MasterDriver_IsDriverNameExistByLocation", dynamicParameters, "Driver Master - IsDriverNameExistByLocation").FirstOrDefault();
        }

        public async Task<AutoCompleteResult> IsDriverCodeExistByLocationAsync(string driverCode, long locationId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@DriverName", driverCode, DbType.String);
            dynamicParameters.Add("@LocationId", locationId, DbType.Int64);

            return DataBaseFactory.QuerySP<AutoCompleteResult>("Usp_MasterDriver_IsDriverCodeExistByLocation", dynamicParameters, "Driver Master - IsDriverCodeExistByLocation").FirstOrDefault();
        }

        public async Task<IEnumerable<AutoCompleteResult>> GetAutoCompleteDriverListByLocationAsync(string driverName, long locationId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@DriverName", driverName, DbType.String);
            dynamicParameters.Add("@LocationId", locationId, DbType.Int64);
            return DataBaseFactory.QuerySP<AutoCompleteResult>("Usp_MasterDriver_GetAutoCompleteDriverListByLocation", dynamicParameters, "Driver Master - GetAutoCompleteDriverListByLocation");
        }

        public async Task<IEnumerable<AutoCompleteResult>> GetAutoCompleteDriverCodeListByLocationAsync(string driverName, long locationId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@DriverName", driverName, DbType.String);
            dynamicParameters.Add("@LocationId", locationId, DbType.Int64);

            return DataBaseFactory.QuerySP<AutoCompleteResult>("Usp_MasterDriver_GetAutoCompleteDriverCodeListByLocation", dynamicParameters, "Driver Master - GetAutoCompleteDriverCodeListByLocation");
        }

        public async Task<MasterDriver> GetDriverDetailByVehicleIdAsync(long locationId ,short vehicleId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@LocationId", locationId, DbType.Int64);
            dynamicParameters.Add("@VehicleId", vehicleId, DbType.Int16);

            return DataBaseFactory.QuerySP<MasterDriver>("Usp_MasterDriver_GetDriverDetailByVehicleId", dynamicParameters, "Driver Master - GetDriverDetailByVehicleId").FirstOrDefault();
        }

        public async Task<IEnumerable<AutoCompleteResult>> GetLocationListByDriverIdAsync(int driverId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@DriverId", driverId, DbType.Int32);

            return DataBaseFactory.QuerySP<AutoCompleteResult>("Usp_MasterDriver_GetLocationListByDriverId", dynamicParameters, "Driver Master - GetLocationListByDriverId");
        }

        public async Task<IEnumerable<AutoCompleteResult>> GetDriverListByLocationAsync(long locationId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@LocationId", locationId, DbType.Int64);

            return DataBaseFactory.QuerySP<AutoCompleteResult>("Usp_MasterDriver_GetDriverListByLocation", dynamicParameters, "Driver Master - GetDriverListByLocation");
        }

        public async Task<IEnumerable<AutoCompleteResult>> GetDriverListByTripSheetRuleAsync(long locationId, short? vehicleId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@LocationId", locationId, DbType.Int64);
            dynamicParameters.Add("@VehicleId", vehicleId, DbType.Int16);

            return DataBaseFactory.QuerySP<AutoCompleteResult>("Usp_MasterDriver_GetDriverListByTripSheetRule", dynamicParameters, "Driver Master - GetDriverListByTripSheetRule");
        }

        public async Task<IEnumerable<AutoCompleteResult>> GetAutoCompleteDriverListAsync(string driverName)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@DriverName", driverName, DbType.String);

            return DataBaseFactory.QuerySP<AutoCompleteResult>("Usp_MasterDriver_GetAutoCompleteDriverList", dynamicParameters, "Driver Master - GetAutoCompleteDriverList");
        }

        public async Task<AutoCompleteResult> IsDriverNameExistAsync(string driverName)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@DriverName", driverName, DbType.String);

            return DataBaseFactory.QuerySP<AutoCompleteResult>("Usp_MasterDriver_IsDriverNameExist", dynamicParameters, "Driver Master - IsDriverNameExist").FirstOrDefault();
        }

        public  AutoCompleteResult IsLocationCodeExist(string locationCode)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@LocationCode", locationCode, DbType.String);

            return DataBaseFactory.QuerySP<AutoCompleteResult>("Usp_MasterLocation_IsLocationCodeExist", dynamicParameters, "Driver Master - IsLocationCodeExist").FirstOrDefault();
        }



        public async Task<ResultList<dynamic>> GetAutoCompleteCityList(string cityName)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input parameters
            dynamicParameters.Add("@CityName", (object)cityName, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Execute SP
            var list = DataBaseFactory.QuerySP<dynamic>(
                            "Usp_MasterCity_GetAutoCompleteCityList",
                            dynamicParameters,
                            "Driver Master - GetAutoCompleteCityList")
                        .ToList();

            return new ResultList<dynamic>
            {
                Data = list
            };
        }




    }
}

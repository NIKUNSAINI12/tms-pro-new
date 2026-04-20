//namespace TMSWebAPI.Master.Repository
//{
//    public class CustomerAddressRepository
//    {
//    }
//}



using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public class CustomerAddressRepository : ICustomerAddressRepository
    {
        public async Task<Result> SaveMappingAsync(MasterCustomerAddressMapping customerAddressMapping)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // ✅ Serialize Model to XML
            dynamicParameters.Add("@XmlCustomerAddressMapping",
                XmlUtility.XmlSerializeToString(customerAddressMapping),
                DbType.Xml);

            // ✅ Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 500);

            // ✅ Execute SP
            DataBaseFactory.QuerySP("Usp_MasterCustomerAddressMapping",
                dynamicParameters,
                "Save Customer Address Mapping");

            // ✅ Prepare result
            var result = new Result
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };

            return result;
        }




        //public async Task<ResultList<dynamic>> GetAllAsync(string searchText = null, int pageNumber = 1, int pageSize = 10)
        //{
        //    DynamicParameters dynamicParameters = new DynamicParameters();

        //    // Input parameters
        //    dynamicParameters.Add("@PageNumber", (object)pageNumber, new DbType?(DbType.Int32),
        //        new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //    dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32),
        //        new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //    dynamicParameters.Add("@SearchText", (object)searchText, new DbType?(DbType.String),
        //        new ParameterDirection?(), new int?(200), new byte?(), new byte?());

        //    // Output parameters
        //    dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean),
        //        new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
        //    dynamicParameters.Add("@Message", null, new DbType?(DbType.String),
        //        new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
        //    dynamicParameters.Add("@TotalCount", null, new DbType?(DbType.Int32),
        //        new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

        //    // Execute stored procedure
        //    var mappingRecords = DataBaseFactory.QuerySP<dynamic>("[Usp_MasterCustomerAddressMapping_GetAll]",
        //        dynamicParameters, "Customer Address Mapping GetAll");
        //    var mappingRecordsList = mappingRecords.ToList();

        //    // Prepare result
        //    var result = new ResultList<dynamic>()
        //    {
        //        IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
        //        Message = dynamicParameters.Get<string>("@Message"),
        //        TotalCount = dynamicParameters.Get<int>("@TotalCount"),
        //        List = mappingRecordsList
        //    };

        //    return result;
        //}


        public async Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1,
        int pageSize = 10,
        DateTime? startDate = null,
        DateTime? endDate = null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input parameters
            dynamicParameters.Add("@PageNumber", (object)pageNumber, new DbType?(DbType.Int32),
                new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32),
                new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SearchTerm", (object)SearchText, new DbType?(DbType.String),
                new ParameterDirection?(), new int?(200), new byte?(), new byte?());
            dynamicParameters.Add("@StartDate", (object)startDate, new DbType?(DbType.Date), new ParameterDirection?(), new int?(200), new byte?(), new byte?());
            dynamicParameters.Add("@EndDate", (object)endDate, new DbType?(DbType.Date), new ParameterDirection?(), new int?(200), new byte?(), new byte?());


            // Output parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean),
                new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String),
                new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@TotalCount", null, new DbType?(DbType.Int32),
                new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            // Execute stored procedure
            var mappingRecords = DataBaseFactory.QuerySP<dynamic>("[Usp_MasterCustomerAddressMapping_GetAll]",
                dynamicParameters, "Customer Address Mapping GetAll");
            var mappingRecordsList = mappingRecords.ToList();

            // Prepare result
            var result = new ResultList<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = mappingRecordsList
            };

            return result;
        }

        public async Task<ResultById<dynamic>> GetMappingByCustomerIdCityIdAsync(short customerId, short StateId)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("@CustomerId", customerId, DbType.Int16);
            parameters.Add("@StateId", StateId, DbType.Int16);
            parameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 255, direction: ParameterDirection.Output);

            // MULTIPLE RESULT SETS (DYNAMIC)
            var tuple = DataBaseFactory.QueryMultipleSP<dynamic, dynamic>(
                "Usp_MasterCustomerAddressMapping_GetById",
                parameters,
                "Customer Address Mapping - GetByCustomerIdStateId"
            );

            // FIRST RESULT → ddlDetails
            var ddlDetails = tuple.Item1.FirstOrDefault();

            // SECOND RESULT → addressList
            var addressList = tuple.Item2.ToList();

            // Prepare dynamic final object
            var finalData = new
            {
                ddlDetails = ddlDetails,
                addressList = addressList
            };

            return new ResultById<dynamic>()
            {
                IsSuccessfull = parameters.Get<bool>("@IsSuccessfull"),
                Message = parameters.Get<string>("@Message"),
                Data = finalData
            };
        }
    }

}


//namespace TMSWebAPI.Master.Repository
//{
//    public class GstRepository
//    {
//    }
//}
using Dapper;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public class GstRepository : IGstRepository
    {
        public async Task<InsertResult> CreateAsync(GstRegistration gstRegistration)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Serialize the GST registration object to XML
            dynamicParameters.Add("@XmlGst", (object)XmlUtility.XmlSerializeToString((object)gstRegistration),
                new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output parameters
            dynamicParameters.Add("@DocumentId", null, new DbType?(DbType.Int64),
                new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean),
                new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String),
                new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());

            // Execute stored procedure
            DataBaseFactory.QuerySP("Usp_MasterGst_Insert", dynamicParameters, "Insert GST Registration");

            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<long?>("@DocumentId") ?? 0,
            };

            return result;
        }

        public async Task<ResultList<dynamic>> GetAllByOwnerIdAsync(byte ownerType, long ownerId, string searchText = null, int pageNumber = 1, int pageSize = 10)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input parameters
            dynamicParameters.Add("@OwnerType", (object)ownerType, new DbType?(DbType.Byte),
                new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@OwnerId", (object)ownerId, new DbType?(DbType.Int64),
                new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PageNo", (object)pageNumber, new DbType?(DbType.Int32),
                new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32),
                new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SearchText", (object)searchText, new DbType?(DbType.String),
                new ParameterDirection?(), new int?(100), new byte?(), new byte?());

            // Output parameters
            dynamicParameters.Add("@TotalCount", null, new DbType?(DbType.Int32),
                new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean),
                new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String),
                new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());

            // Execute stored procedure
            var gstRecords = DataBaseFactory.QuerySP<dynamic>("[Usp_MasterGst_GetGstRegistrationByOwnerId]",
                dynamicParameters, "GST Registration GetByOwnerId");
            var gstRecordsList = gstRecords.ToList();

            // Prepare result
            var result = new ResultList<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = gstRecordsList
            };

            return result;
        }

        //public async Task<ResultById<GstRegistration>> GetByIdAsync(long gstId)
        //{
        //    DynamicParameters dynamicParameters = new DynamicParameters();

        //    // Input parameter
        //    dynamicParameters.Add("@GstId", (object)gstId, new DbType?(DbType.Int64),
        //        new ParameterDirection?(), new int?(), new byte?(), new byte?());

        //    // Output parameters
        //    dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean),
        //        new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
        //    dynamicParameters.Add("@Message", null, new DbType?(DbType.String),
        //        new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());

        //    // Execute stored procedure
        //    var gstRegistration = DataBaseFactory.QuerySP<GstRegistration>("[Usp_MasterGst_GetById]",
        //        dynamicParameters, "GST Registration GetById").FirstOrDefault();

        //    // Prepare result
        //    var result = new ResultById<GstRegistration>()
        //    {
        //        IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
        //        Message = dynamicParameters.Get<string>("@Message"),
        //        Data = gstRegistration
        //    };

        //    return result;
        //}



        public async Task<ResultById<dynamic>> GetByIdAsync(long gstId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@GstId", gstId, DbType.Int64);

            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean,
                ParameterDirection.Output);

            dynamicParameters.Add("@Message", null, DbType.String,
                ParameterDirection.Output, size: 255);

            // 👇 SAME helper, SAME repo
            var resultSets =
                DataBaseFactory.QueryMultipleSP<dynamic, dynamic>(
                    "[Usp_MasterGst_GetById]",
                    dynamicParameters,
                    "GST Registration GetById"
                );

            // RESULT SET 1
            var gst = resultSets.Item1.FirstOrDefault();

            // RESULT SET 2
            var plantLocations = resultSets.Item2.ToList();

            // MERGE
            if (gst != null)
                gst.PlantLocations = plantLocations;

            return new ResultById<dynamic>
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = gst
            };
        }

        public async Task<InsertResult> UpdateAsync(GstRegistration gstRegistration)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Serialize the GST registration object to XML
            dynamicParameters.Add("@XmlGst", (object)XmlUtility.XmlSerializeToString((object)gstRegistration),
                new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output parameters
            dynamicParameters.Add("@DocumentId", null, new DbType?(DbType.Int64),
                new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean),
                new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String),
                new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());

            // Execute stored procedure
            DataBaseFactory.QuerySP("[Usp_MasterGst_Update]", dynamicParameters, "GST Registration Update");

            // Prepare result
            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<long?>("@DocumentId") ?? 0
            };

            return result;
        }


        public async Task<ResultList<dynamic>> GetAutoCompleteCompanyList(string CompanyCode)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input
            dynamicParameters.Add("@CompanyCode", CompanyCode);

            // Execute SP
            var list = DataBaseFactory.QuerySP<dynamic>(
                "Usp_MasterCompany_GetAutoCompleteCompanyList",
                dynamicParameters,
                "Usp_MasterCompany_GetAutoCompleteCompanyList").ToList();

            return new ResultList<dynamic>
            {
                Data = list,
                //IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessful"),
                //Message = dynamicParameters.Get<string>("@Message")
            };
        }

        public async Task<Result> ValidateGSTStateAsync(
    long gstId,
    long ownerId,
    long stateId,
    byte ownerType)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@GstId", gstId);
            parameters.Add("@OwnerId", ownerId);
            parameters.Add("@StateId", stateId);
            parameters.Add("@OwnerType", ownerType);

            var resultSet = DataBaseFactory.QuerySP<dynamic>(
     "Usp_MasterGst_ValidateGSTState",
     parameters,
     "GST Master - Validate GST State");

            var spResult = resultSet.FirstOrDefault();


            return new Result
            {
                IsSuccessfull = spResult != null && Convert.ToBoolean(spResult.IsSuccessfull),
                Message = spResult != null ? Convert.ToString(spResult.ErrorMessage) : null
            };
        }



        public async Task<ResultList<dynamic>> GetAutoCompleteCityNameListByStateId(
             short StateId,
             string CityName)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input params
            dynamicParameters.Add("@StateId", StateId);
            dynamicParameters.Add("@CityName", CityName);

            // Execute SP
            var list = DataBaseFactory.QuerySP<dynamic>(
                        "Usp_MasterCity_GetAutoCompleteCityNameListByStateId",
                        dynamicParameters,
                        "Usp_MasterCity_GetAutoCompleteCityNameListByStateId").ToList();

            return new ResultList<dynamic>
            {
                Data = list,
                IsSuccessfull = true,
                Message = list.Count > 0 ? "Success" : "Not Found"
            };
        }

        public AutoCompleteResult IsCityNameExist(string cityName)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@CityName", cityName, DbType.String);

            return DataBaseFactory
                .QuerySP<AutoCompleteResult>(
                    "Usp_MasterCity_IsCityNameExist",
                    parameters,
                    "City Master - IsCityNameExist")
                .FirstOrDefault();
        }



      

    }
}
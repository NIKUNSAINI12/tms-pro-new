//namespace TMSWebAPI.Master.Repository
//{
//    public class PartRepository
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
    public class PartRepository : IPartRepository
    {
        public async Task<InsertResult> CreateAsync(MasterPart masterPart)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlPart", (object)XmlUtility.XmlSerializeToString((object)masterPart), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PartId", null, new DbType?(DbType.Int64), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessful", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(500), new byte?(), new byte?());

            DataBaseFactory.QuerySP("Usp_MasterPart_Insert", dynamicParameters, "Insert Master Part");

            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessful"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<long?>("@PartId"),
            };

            return result;
        }

        //public async Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10)
        //{
        //    DynamicParameters dynamicParameters = new DynamicParameters();

        //    // Input Parameters
        //    dynamicParameters.Add("@PageNumber", (object)pageNumber, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //    dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
        //    dynamicParameters.Add("@SearchText", (object)(SearchText ?? ""), new DbType?(DbType.String), new ParameterDirection?(), new int?(200), new byte?(), new byte?());

        //    // Output Parameters
        //    dynamicParameters.Add("@IsSuccessful", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
        //    dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(500), new byte?(), new byte?());

        //    // Execute Stored Procedure
        //    using var multi = DataBaseFactory.QueryMultipleSP("Usp_MasterPart_GetAll", dynamicParameters, "MasterPart GetAll");

        //    // Read the paged data
        //    var masterParts = multi.Read<dynamic>().ToList();

        //    // Read the metadata (TotalCount, PageSize, etc.)
        //    var metadata = multi.Read<dynamic>().FirstOrDefault();

        //    // Prepare Output Result
        //    var result = new ResultList<dynamic>()
        //    {
        //        IsSuccessfull = (bool)metadata?.IsSuccessful,
        //        Message = metadata?.Message?.ToString(),
        //        TotalCount = (int)(metadata?.TotalCount ?? 0),
        //        List = masterParts
        //    };

        //    return result;
        //}

        //public async Task<ResultById<MasterPartResponse>> GetByIdAsync(long PartId)
        //{
        //    DynamicParameters dynamicParameters = new DynamicParameters();

        //    // Input Parameter
        //    dynamicParameters.Add("@PartId", (object)PartId, new DbType?(DbType.Int64), new ParameterDirection?(), new int?(), new byte?(), new byte?());

        //    // Output Parameters
        //    dynamicParameters.Add("@IsSuccessful", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
        //    dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(500), new byte?(), new byte?());

        //    // Execute Stored Procedure
        //    using var multi = DataBaseFactory.QueryMultipleSP("Usp_MasterPart_GetById", dynamicParameters, "MasterPart GetById");

        //    // Read header data
        //    var masterPartHeader = multi.Read<MasterPartResponse>().FirstOrDefault();

        //    // Read detail data
        //    var masterPartDetails = multi.Read<MasterPartDetailResponse>().ToList();

        //    // Combine header and details
        //    if (masterPartHeader != null)
        //    {
        //        masterPartHeader.PartDetails = masterPartDetails;
        //    }

        //    // Prepare Output Result
        //    var result = new ResultById<MasterPartResponse>()
        //    {
        //        IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessful"),
        //        Message = dynamicParameters.Get<string>("@Message"),
        //        Data = masterPartHeader
        //    };

        //    return result;
        //}




        public async Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameters
            dynamicParameters.Add("@PageNumber", (object)pageNumber, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SearchText", (object)SearchText, new DbType?(DbType.String), new ParameterDirection?(), new int?(100), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@TotalCount", null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            // Execute Stored Procedure
            var partMaster = DataBaseFactory.QuerySP<dynamic>("[Usp_MasterPart_GetAll]", dynamicParameters, "PartMasterList _GetAll");
            var partMasterList = partMaster.ToList();

            // Prepare Output Result
            var result = new ResultList<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                //TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = partMasterList
            };

            return result;
        }



        public async Task<ResultById<MasterPart>> GetByIdAsync(string PartId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@PartId", (object)PartId, new DbType?(DbType.Int64), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessful", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());

            // Execute Stored Procedure
            var partMaster = DataBaseFactory.QuerySP<MasterPart>("[Usp_MasterPart_GetById]", dynamicParameters, "LSP_BranchMaster_GetById").FirstOrDefault();


            var tuple = DataBaseFactory.QueryMultipleSP<MasterPart, MasterPartDetail>(
                  "Usp_MasterPart_GetById",
                  dynamicParameters,
                  "Usp_MasterPart_GetById - GetById");

            // Extract master record
            var MasterPart = tuple.Item1.FirstOrDefault();

            // Attach details
            if (MasterPart != null)
                MasterPart.PartDetails = tuple.Item2.ToList();

            //return vehicleCapacityRate;





            // Prepare Output Result
            var result = new ResultById<MasterPart>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessful"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = MasterPart
            };

            return result;
        }



        public async Task<Result> UpdateAsync(MasterPart masterPart)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameters
            dynamicParameters.Add("@XmlPart", (object)XmlUtility.XmlSerializeToString((object)masterPart), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PartId", (object)masterPart.PartId, new DbType?(DbType.Int64), new ParameterDirection?(ParameterDirection.InputOutput), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessful", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(500), new byte?(), new byte?());

            // Execute Stored Procedure
            DataBaseFactory.QuerySP("Usp_MasterPart_Update", dynamicParameters, "Master Part Update");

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
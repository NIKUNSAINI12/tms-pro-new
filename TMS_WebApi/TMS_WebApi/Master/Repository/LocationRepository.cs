using Dapper;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public class LocationRepository : ILocationRepository
    {
        public async Task<InsertResult> Create(MasterLocation masterLocation)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@LocationXML", (object)XmlUtility.XmlSerializeToString((object)masterLocation), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@LocationId", null, new DbType?(DbType.Int16), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

             DataBaseFactory.QuerySP("Usp_MasterLocation_Insert", dynamicParameters, "Insert LocationMaster");  // Change to await if async

            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool?>("@IsSuccessfull") ?? false,
                Message = dynamicParameters.Get<string?>("@Message") ?? "Unknown error",
                Id = dynamicParameters.Get<short?>("@LocationId") ?? 0
            };

            return result;
        }

        public async Task<ResultList<MasterLocation>> GetAll(string? searchText, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null,
      DateTime? endDate = null,long? loginCompanyId=null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@PageNumber", (object)pageNumber, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SearchText", searchText, DbType.String);
            dynamicParameters.Add("@StartDate", startDate, DbType.Date);
            dynamicParameters.Add("@EndDate", endDate, DbType.Date);
            dynamicParameters.Add("LoginCompanyId", loginCompanyId, DbType.Int64);
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@TotalCount", null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            var locations = DataBaseFactory.QuerySP<MasterLocation>("Usp_MasterLocation_GetAll", dynamicParameters, "TMS_LocationMaster GetAll");
            var locationList = locations.ToList();

            var result = new ResultList<MasterLocation>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = locationList
            };

            return result;
        }

        public async Task<ResultById<MasterLocation>> GetById(short LocationId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@LocationId", (object)LocationId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());

            var locationMaster = DataBaseFactory.QuerySP<MasterLocation>(
                "Usp_MasterLocation_GetById",
                dynamicParameters,
                "TMS_LocationMaster GetById]").FirstOrDefault();

            var result = new ResultById<MasterLocation>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = locationMaster
            };

            return result;
        }

        public async Task<InsertResult> Update(MasterLocation masterLocation)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@LocationXML", (object)XmlUtility.XmlSerializeToString((object)masterLocation),DbType.Xml, ParameterDirection.Input);
            dynamicParameters.Add("@LocationId", masterLocation.LocationId, DbType.Int16, ParameterDirection.InputOutput);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 500);

             DataBaseFactory.QuerySP("Usp_MasterLocation_Update",
                dynamicParameters,
                "TMS_LocationMaster Update");

            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<short>("@LocationId") // capture updated id
            };

            return result;
        }



    }
}

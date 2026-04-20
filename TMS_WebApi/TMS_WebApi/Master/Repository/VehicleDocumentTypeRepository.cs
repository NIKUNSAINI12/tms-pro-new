using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public class VehicleDocumentTypeRepository : IVehicleDocumentTypeRepository
    {
        public async Task<ResultList<MasterVehicleDocumentType>> GetAll(string? searchText, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null,
      DateTime? endDate = null,long?companyId=null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@PageNumber", (object)pageNumber, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SearchText", searchText, DbType.String);
            dynamicParameters.Add("@StartDate", startDate, DbType.Date);
            dynamicParameters.Add("@EndDate", endDate, DbType.Date);
            dynamicParameters.Add("@LoginCompanyId", companyId, DbType.Int64);
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@TotalCount", null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            var masterVehicleDocumentList = DataBaseFactory.QuerySP<MasterVehicleDocumentType>("Usp_MasterVehicleDocument_GetAll", dynamicParameters, "Usp_MasterVehicleDocument_GetAll").ToList();

            var result = new ResultList<MasterVehicleDocumentType>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = masterVehicleDocumentList
            };

            return result;
        }

        public async Task<ResultById<MasterVehicleDocumentType>> GetById(short vehicleDocumentId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@VehicleDocumentId", (object)vehicleDocumentId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());

            var vehicleDocument = DataBaseFactory.QuerySP<MasterVehicleDocumentType>("Usp_MasterVehicleDocument_GetById", dynamicParameters, "Usp_TMS_MasterVehicleDocument_GetById").FirstOrDefault();
            var result = new ResultById<MasterVehicleDocumentType>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = vehicleDocument
            };

            return result;
        }

        public async Task<InsertResult> create(MasterVehicleDocumentType vehicleDocument)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@XmlVehicleDocument", (object)XmlUtility.XmlSerializeToString((object)vehicleDocument), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@VehicleDocumentId", null, new DbType?(DbType.Int16), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            DataBaseFactory.QuerySP("Usp_MasterVehicleDocument_Insert", (object)dynamicParameters, "Vehicle Document - Insert");
            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<short>("@VehicleDocumentId"),
            };
            return result;
        }

        public async Task<Result> Update(MasterVehicleDocumentType vehicleDocument)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@XmlVehicleDocument", XmlUtility.XmlSerializeToString(vehicleDocument), DbType.Xml, ParameterDirection.Input);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 255);
            dynamicParameters.Add("@VehicleDocumentId", null, DbType.Int16, ParameterDirection.Output);

            // Use Execute instead of Query for SP with output parameters only
            DataBaseFactory.QuerySP("Usp_MasterVehicleDocument_Update", (object)dynamicParameters, "Vehicle Document - Update");

            var result = new Result()
            {
                IsSuccessfull = dynamicParameters.Get<bool?>("@IsSuccessfull") ?? false,
                Message = dynamicParameters.Get<string>("@Message") ?? ""
                //Id = dynamicParameters.Get<short?>("@VehicleDocumentId") ?? 0
            };
            return result;
        }


    }
}

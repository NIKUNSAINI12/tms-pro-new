

// Repository/VehicleTypeRepository.cs
using Dapper;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;
using System.Data;

namespace TMSWebAPI.Repository
{
    public class VehicleTypeRepository : IVehicleTypeRepository
    {
        public async Task<ResultList<dynamic>> GetAllAsync(int pageNumber = 1, int pageSize = 10, string? searchTerm = null, DateTime? startDate = null, DateTime? endDate = null,long?companyId=null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameters
            dynamicParameters.Add("@PageNumber", (object)pageNumber, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@@SearchText", (object)searchTerm, new DbType?(DbType.String), new ParameterDirection?(), new int?(200), new byte?(), new byte?());
            dynamicParameters.Add("@StartDate", (object)startDate, new DbType?(DbType.Date), new ParameterDirection?(), new int?(200), new byte?(), new byte?());
            dynamicParameters.Add("@EndDate", (object)endDate, new DbType?(DbType.Date), new ParameterDirection?(), new int?(200), new byte?(), new byte?());
            dynamicParameters.Add("@LoginCompanyId", (object)companyId, new DbType?(DbType.String), new ParameterDirection?(), new int?(200), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@TotalCount", null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(200), new byte?(), new byte?());

            // Execute Stored Procedure
            var vehicleType = DataBaseFactory.QuerySP<dynamic>("[dbo].[Usp_MasterVehicleType_GetAll]", dynamicParameters, "VehicleType_GetAll");
            var vehicleTypeList = vehicleType.ToList();

            // Prepare Output Result
            var result = new ResultList<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = vehicleTypeList
            };

            return result;
        }


        public async Task<ResultById<MasterVehicleType>> GetByIdAsync(byte VehicleTypeId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@VehicleTypeId", (object)VehicleTypeId, new DbType?(DbType.Byte), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());

            // Execute Stored Procedure
            var vehicleType = DataBaseFactory.QuerySP<MasterVehicleType>("[dbo].[Usp_MasterVehicleType_GetById]", dynamicParameters, "VehicleType_GetById").FirstOrDefault();

            // Prepare Output Result
            var result = new ResultById<MasterVehicleType>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = vehicleType
            };

            return result;
        }

        public async Task<InsertResult> InsertAsync(MasterVehicleType vehicleType)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter - XML
            dynamicParameters.Add("@XmlVehicleType", (object)XmlUtility.XmlSerializeToString((object)vehicleType), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@VehicleTypeId", null, new DbType?(DbType.Byte), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());

            // Execute Stored Procedure
            DataBaseFactory.QuerySP("[dbo].[Usp_MasterVehicleType_Insert]", dynamicParameters, "VehicleType_Insert");

            // Prepare Output Result
            // FIXED: Changed from DocumentId to Id to match existing InsertResult class structure
            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<byte>("@VehicleTypeId") // InsertResult has Id property, not DocumentId
            };

            return result;
        }

        public async Task<UpdateResult> UpdateAsync(MasterVehicleType vehicleType)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter - XML
            dynamicParameters.Add("@XmlVehicleType", (object)XmlUtility.XmlSerializeToString((object)vehicleType), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@VehicleTypeId", null, new DbType?(DbType.Byte), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());

            // Execute Stored Procedure
            DataBaseFactory.QuerySP("[dbo].[Usp_MasterVehicleType_Update]", dynamicParameters, "VehicleType_Update");

            // Prepare Output Result
            // FIXED: Looking at UserWarehouseMapping example, UpdateResult only has UserId property
            // Based on your existing structure, UpdateResult likely has UserId property, not Id or VehicleTypeId
            var result = new UpdateResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                UserId = (short)dynamicParameters.Get<byte>("@VehicleTypeId") // Converting byte to short to match UserId type
            };

            return result;
        }
    }
}
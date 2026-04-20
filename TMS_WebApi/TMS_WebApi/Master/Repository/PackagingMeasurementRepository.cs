//namespace TMSWebAPI.Master.Repository
//{
//    public class PackagingMeasurementRepository
//    {
//    }
//}
using TMSWebAPI.Models;
using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public class PackagingMeasurementRepository : IPackagingMeasurementRepository
    {
        public async Task<InsertResult> CreateAsync(MasterPackagingMeasurement packagingMeasurement)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@XmlPackagingMeasurement", (object)XmlUtility.XmlSerializeToString((object)packagingMeasurement), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@DocumentId", null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(500), new byte?(), new byte?());

            // Execute Stored Procedure
            DataBaseFactory.QuerySP("[dbo].[Usp_MasterPackagingMeasurement_Insert]", dynamicParameters, "PackagingMeasurement_Insert");

            // Prepare Output Result
            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<int?>("@DocumentId")
            };

            return result;
        }

        public async Task<ResultById<MasterPackagingMeasurement>> GetByIdAsync(string packagingMeasurementId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@PackagingMeasurementId", packagingMeasurementId, new DbType?(DbType.Byte), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(500), new byte?(), new byte?());

            // Execute Stored Procedure
            var data = DataBaseFactory.QuerySP<MasterPackagingMeasurement>("[dbo].[Usp_MasterPackagingMeasurement_GetById]", dynamicParameters, "PackagingMeasurement_GetById");

            // Prepare Output Result
            var result = new ResultById<MasterPackagingMeasurement>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = data?.FirstOrDefault()
            };

            return result;
        }

        public async Task<ResultList<MasterPackagingMeasurement>> GetAllAsync(string searchText, int pageNumber, int pageSize)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameters
            dynamicParameters.Add("@PageNumber", pageNumber, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PageSize", pageSize, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SearchText", searchText, new DbType?(DbType.String), new ParameterDirection?(), new int?(100), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@TotalCount", null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(500), new byte?(), new byte?());

            // Execute Stored Procedure
            var data = DataBaseFactory.QuerySP<MasterPackagingMeasurement>("[dbo].[Usp_MasterPackagingMeasurement_GetAll]", dynamicParameters, "PackagingMeasurement_GetAll");

            // Prepare Output Result
            var result = new ResultList<MasterPackagingMeasurement>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                List = data?.ToList() ?? new List<MasterPackagingMeasurement>(),
                TotalCount = dynamicParameters.Get<int>("@TotalCount")
            };

            return result;
        }

        public async Task<Result> UpdateAsync(MasterPackagingMeasurement packagingMeasurement)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@XmlPackagingMeasurement", (object)XmlUtility.XmlSerializeToString((object)packagingMeasurement), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(500), new byte?(), new byte?());
            dynamicParameters.Add("@DocumentId", null, new DbType?(DbType.Int16), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            // Execute Stored Procedure
            DataBaseFactory.QuerySP("[dbo].[Usp_MasterPackagingMeasurement_Update]", dynamicParameters, "PackagingMeasurement_Update");

            // Prepare Output Result
            var result = new Result()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };

            return result;
        }
    }
}

using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public class ConsignorConsigneeRepository: IConsignorConsigneeRepository
    {
        public async Task<ResultList<MasterConsignorConsigneeMapping>> GetAll(string? searchText, int pageNumber = 1, int pageSize = 10)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@PageNumber", (object)pageNumber, DbType.Int32);
            dynamicParameters.Add("@PageSize", (object)pageSize, DbType.Int32);
            dynamicParameters.Add("@SearchText", (object)searchText, DbType.String, size: 100);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 255);
            dynamicParameters.Add("@TotalCount", null, DbType.Int32, ParameterDirection.Output);

            var mappings = DataBaseFactory.QuerySP<MasterConsignorConsigneeMapping>(
                "Usp_MasterConsignorConsigneeMapping_GetAll",
                dynamicParameters,
                "ConsignorConsigneeMapping Master - GetAll"
            ).ToList();

            return new ResultList<MasterConsignorConsigneeMapping>
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = mappings
            };
        }

        public async Task<ResultById<MasterConsignorConsigneeMapping>> GetById(short mappingId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@MappingId", mappingId, DbType.Int16);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 255);

            var mapping = DataBaseFactory.QuerySP<MasterConsignorConsigneeMapping>(
                "Usp_MasterConsignorConsigneeMapping_GetById",
                dynamicParameters,
                "ConsignorConsigneeMapping Master - GetById"
            ).FirstOrDefault();

            return new ResultById<MasterConsignorConsigneeMapping>
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = mapping
            };
        }

        public async Task<InsertResult> Insert(MasterConsignorConsigneeMapping objMapping)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@XmlCosignorConsignee", XmlUtility.XmlSerializeToString(objMapping), DbType.Xml);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 255);
            dynamicParameters.Add("@MappingId", null, DbType.Int16, ParameterDirection.Output);

            DataBaseFactory.QuerySP("Usp_MasterCosignorConsigneeMapping_Insert", dynamicParameters, "ConsignorConsigneeMapping Master - Insert");

            return new InsertResult
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<short>("@MappingId")
            };
        }

        public async Task<Result> Update(MasterConsignorConsigneeMapping objMapping)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@XmlCosignorConsignee", XmlUtility.XmlSerializeToString(objMapping), DbType.Xml);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 255);
            dynamicParameters.Add("@MappingId", null, DbType.Int16, ParameterDirection.Output);

            DataBaseFactory.QuerySP("Usp_MasterConsignorConsigneeMapping_Update", dynamicParameters, "ConsignorConsigneeMapping Master - Update");

            return new Result
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };
        }

    }
}

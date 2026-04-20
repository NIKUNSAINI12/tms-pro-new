using Dapper;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;
using System.Data;

namespace TMSWebAPI.Repository
{
    public class AddressMasterRepository:IAddressMasterRepository
    {

        public async Task<InsertResult> CreateAsync(AddressMasterMst addressMaster)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlAddress", (object)XmlUtility.XmlSerializeToString((object)addressMaster), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@AddressId", null, new DbType?(DbType.Int64), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            DataBaseFactory.QuerySP("Usp_MasterAddress_Insert",dynamicParameters, "Insert Address master");

            var result = new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<long>("@AddressId"),
            };

            return result;
        }


        public async Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10, DateTime? startDate = null,
      DateTime? endDate = null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameters
            dynamicParameters.Add("@PageNumber", (object)pageNumber, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PageSize", (object)pageSize, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@SearchText", (object)SearchText, new DbType?(DbType.String), new ParameterDirection?(), new int?(100), new byte?(), new byte?());
            dynamicParameters.Add("@StartDate", startDate, DbType.Date);
            dynamicParameters.Add("@EndDate", endDate, DbType.Date);
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@TotalCount", null, new DbType?(DbType.Int32), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            // Execute Stored Procedure
            var addressMaster = DataBaseFactory.QuerySP<dynamic>("[Usp_MasterAddress_GetAll]", dynamicParameters, "AddressMasterList _GetAll");
            var addressMasterList = addressMaster.ToList();

            // Prepare Output Result
            var result = new ResultList<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = addressMasterList
            };

            return result;
        }



        public async Task<ResultById<AddressMasterMst>> GetByIdAsync(string AddressId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@AddressId", (object)AddressId, new DbType?(DbType.Int64), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());

            // Execute Stored Procedure
            var addressMaster = DataBaseFactory.QuerySP<AddressMasterMst>("[Usp_MasterAddress_GetById]", dynamicParameters, "LSP_BranchMaster_GetById").FirstOrDefault();

            // Prepare Output Result
            var result = new ResultById<AddressMasterMst>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = addressMaster
            };

            return result;
        }




        public async Task<Result> UpdateAsync(AddressMasterMst addressMaster)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@XmlAddress", (object)XmlUtility.XmlSerializeToString((object)addressMaster), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            // Output Parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@AddressId", null, new DbType?(DbType.Int64), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());

            // Execute Stored Procedure
            DataBaseFactory.QuerySP("[Usp_MasterAddress_Update]",dynamicParameters, "Address_Master_Update");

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

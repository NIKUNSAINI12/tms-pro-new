using Dapper;
using System.Data;

using TMSWebAPI.Helper;
using TMSWebAPI.Models;
using static Dapper.SqlMapper;


namespace TMSWebAPI.Master.Repository
{
    public class PincodeRepository : IPincodeRepository
    {
        public async Task<InsertResult> Insert(MasterPincode masterPincode)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@XmlPincode", XmlUtility.XmlSerializeToString(masterPincode), DbType.Xml);
            param.Add("@PincodeId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            param.Add("@IsSuccessful", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            param.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await DataBaseFactory.QuerySPAsync("Usp_MasterPincode_Insert", param, "Pincode - Insert");

            return new InsertResult
            {
                IsSuccessfull = param.Get<bool>("@IsSuccessful"),
                Message = param.Get<string>("@Message"),
                Id = param.Get<int>("@PincodeId")
            };
        }

        public async Task<InsertResult> Update(MasterPincode masterPincode)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@XmlPincode", XmlUtility.XmlSerializeToString(masterPincode), DbType.Xml);
            param.Add("@PincodeId", dbType: DbType.Int32, direction: ParameterDirection.Output);
            param.Add("@IsSuccessful", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            param.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            await DataBaseFactory.QuerySPAsync("Usp_MasterPincode_Update", param, "Pincode - Update");

            return new InsertResult
            {
                IsSuccessfull = param.Get<bool>("@IsSuccessful"),
                Message = param.Get<string>("@Message"),
                Id = param.Get<int>("@PincodeId")
            };
        }

        public async Task<ResultList<MasterPincode>> GetAll(string? searchText, string? cityId,
            string? pinCode, int pageIndex, int pageSize, DateTime? startDate = null,
        DateTime? endDate = null)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@CityId", cityId);
            param.Add("@PinCode", pinCode);
            param.Add("@PageIndex", pageIndex);
            param.Add("@PageSize", pageSize);
            param.Add("@StartDate", startDate, DbType.Date);
            param.Add("@EndDate", endDate, DbType.Date);
            param.Add("@SearchText", searchText);
            param.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);
            param.Add("@IsSuccessful", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            param.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            var list =  DataBaseFactory.QuerySP<MasterPincode>("Usp_MasterPincode_GetAll", param, "Pincode - GetAll");

            return new ResultList<MasterPincode>
            {
                IsSuccessfull = param.Get<bool>("@IsSuccessful"),
                Message = param.Get<string>("@Message"),
                List = list.ToList(),
                TotalCount = param.Get<int>("@TotalCount")
            };
        }

        public async Task<ResultById<MasterPincode>> GetById(int pincodeId)
        {
            DynamicParameters param = new DynamicParameters();
            param.Add("@PincodeId", pincodeId);
            param.Add("@IsSuccessful", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            param.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            var data = DataBaseFactory.QuerySP<MasterPincode>("Usp_MasterPincode_GetById", param, "Pincode - GetById").FirstOrDefault();

            return new ResultById<MasterPincode>
            {
                IsSuccessfull = param.Get<bool>("@IsSuccessful"),
                Message = param.Get<string>("@Message"),
                Data = data
            };
        }
    }
}

using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public class CustomerGroupRepository: ICustomerGroupRepository
    {



        public async Task<ResultList<dynamic>> GetAll(string? SearchText, int pageNumber = 1,
                int pageSize = 10,
                DateTime? startDate = null,
                DateTime? endDate = null,long?companyid=null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@PageNumber", pageNumber, DbType.Int32);
            dynamicParameters.Add("@PageSize", pageSize, DbType.Int32);
            dynamicParameters.Add("@StartDate", startDate, DbType.Date);
            dynamicParameters.Add("@EndDate", endDate, DbType.Date);
            dynamicParameters.Add("@LoginCompanyId", companyid, DbType.Int64);
            dynamicParameters.Add("@SearchText", SearchText, DbType.String, size: 100);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 255);
            dynamicParameters.Add("@TotalCount", null, DbType.Int32, ParameterDirection.Output);

            var customerGroups = DataBaseFactory.QuerySP<dynamic>(
                "Usp_MasterCustomerGroup_GetAll",
                dynamicParameters,
                "CustomerGroup Master - GetAll");

            var result = new ResultList<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = customerGroups.ToList()
            };
            return result;
        }

        public async Task<ResultById<MasterCustomerGroup>> GetById(string id)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@GroupCode", id, DbType.String);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 255);

            var customerGroup = DataBaseFactory.QuerySP<MasterCustomerGroup>(
                "Usp_MasterCustomerGroup_GetById",
                dynamicParameters,
                "CustomerGroup Master - GetById").FirstOrDefault();

            var result = new ResultById<MasterCustomerGroup>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = customerGroup
            };
            return result;
        }

        public async Task<InsertResult> Insert(MasterCustomerGroup objMasterCustomerGroup)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@XmlCustomerGroup", XmlUtility.XmlSerializeToString(objMasterCustomerGroup), DbType.Xml);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 255);
            dynamicParameters.Add("@GroupCode", null, DbType.String, ParameterDirection.Output, size: 5);

            DataBaseFactory.QuerySP("Usp_MasterCustomerGroup_Insert", dynamicParameters, "CustomerGroup Master - Insert");

            return new InsertResult()
            {   
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                GroupCode = dynamicParameters.Get<string>("@GroupCode")
            };
        }

        public async Task<Result> Update(MasterCustomerGroup objMasterCustomerGroup)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@XmlCustomerGroup", XmlUtility.XmlSerializeToString(objMasterCustomerGroup), DbType.Xml);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 255);

            DataBaseFactory.QuerySP("Usp_MasterCustomerGroup_Update", dynamicParameters, "CustomerGroup Master - Update");

            return new Result()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };
        }


    }
}

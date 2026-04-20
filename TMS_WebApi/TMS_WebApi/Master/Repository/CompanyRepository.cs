//namespace TMSWebAPI.Master.Repository
//{
//    public class CompanyMasterRepository
//    {
//    }
//}


using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;
using static Dapper.SqlMapper;

namespace TMSWebAPI.Master.Repository
{
    public class CompanyRepository : ICompanyRepository
    {
        public async Task<InsertResult> CreateCompanyAsync(CompanyMasterMst company)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();



            dynamicParameters.Add("@XmlCompany", (object)XmlUtility.XmlSerializeToString((object)company), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
            dynamicParameters.Add("@CompanyId", null, new DbType?(DbType.Int16), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            DataBaseFactory.QuerySP("Usp_MasterCompany_Insert", dynamicParameters, "Insert Address master");



            return new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<short>("@CompanyId")
            };
        }

        public async Task<ResultList<dynamic>> GetAllCompanyAsync(int pageNumber = 1, 
            int pageSize = 10, string? searchText = null,
            DateTime? startDate = null,
        DateTime? endDate = null,   long ?decryptedCompanyId=null)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("@PageNumber", pageNumber, DbType.Int32);
            parameters.Add("@PageSize", pageSize, DbType.Int32);
            parameters.Add("@SearchText", searchText, DbType.String, size: 100);
            parameters.Add("@StartDate", startDate, DbType.Date);
            parameters.Add("@EndDate", endDate, DbType.Date);
            parameters.Add("@LoginCompanyId", decryptedCompanyId, DbType.Int64);
            parameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 255, direction: ParameterDirection.Output);
            parameters.Add("@TotalCount", dbType: DbType.Int32, direction: ParameterDirection.Output);

            var companyList = DataBaseFactory.QuerySP<dynamic>("Usp_MasterCompany_GetAll", parameters, "Company_GetAll").ToList();

            return new ResultList<dynamic>()
            {
                IsSuccessfull = parameters.Get<bool>("@IsSuccessfull"),
                Message = parameters.Get<string>("@Message"),
                TotalCount = parameters.Get<int>("@TotalCount"),
                List = companyList
            };
        }

        public async Task<ResultById<CompanyMasterMst>> GetCompanyByIdAsync(string companyId)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("@CompanyId", Convert.ToInt32(companyId), DbType.Int32);
            parameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 255, direction: ParameterDirection.Output);

            var company = DataBaseFactory.QuerySP<CompanyMasterMst>("Usp_MasterCompany_GetById", parameters, "Company_GetById").FirstOrDefault();

            return new ResultById<CompanyMasterMst>()
            {
                IsSuccessfull = parameters.Get<bool>("@IsSuccessfull"),
                Message = parameters.Get<string>("@Message"),
                Data = company
            };
        }

        public async Task<Result> UpdateCompanyAsync(CompanyMasterMst company)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("@XmlCompany", XmlUtility.XmlSerializeToString(company), DbType.Xml);
            parameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, size: 255, direction: ParameterDirection.Output);
            parameters.Add("@CompanyId", dbType: DbType.Int32, direction: ParameterDirection.Output);

            DataBaseFactory.QuerySP("Usp_MasterCompany_Update", parameters, "Company_Update");

            return new Result()
            {
                IsSuccessfull = parameters.Get<bool>("@IsSuccessfull"),
                Message = parameters.Get<string>("@Message")
            };
        }



    }
}

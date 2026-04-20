using TMSWebAPI.Helper;
using TMSWebAPI.Models;
using TMSWebAPI.Repository;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Text;

namespace TMSWebAPI.Repository
{
    public class UserCompanyMappingRepository : BaseRepository, IUserCompanyMappingRepository
    {
        public async Task<ResultList<MasterUserCompanyMapping>>GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@PageNumber", pageNumber, DbType.Int32);
            dynamicParameters.Add("@PageSize", pageSize, DbType.Int32);
            dynamicParameters.Add("@SearchText", SearchText, DbType.String, size: 200);

            dynamicParameters.Add("@TotalCount", null, DbType.Int32, ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessful", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, size: 200);

            // Execute Stored Procedure
            var userCompanyMappings = DataBaseFactory.QuerySP<MasterUserCompanyMapping>("Usp_MasterUserCompanyMapping", dynamicParameters, "User Company Mapping - GetAll");
            var mappingList = userCompanyMappings.ToList();

            // Prepare Output Result
            var result = new ResultList<MasterUserCompanyMapping>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessful"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = mappingList.Count,
                List = mappingList
            };

            return result;
        }

        public async Task<ResultList<UserCompanyMappingDetail>> GetByIdAsync(short userId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input Parameter
            dynamicParameters.Add("@UserId", userId, DbType.Int16);

            // Output Parameters
            dynamicParameters.Add("@IsSuccessful", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 255);

            // Execute Stored Procedure
            var userCompanyDetails = DataBaseFactory.QuerySP<UserCompanyMappingDetail>("Usp_MasterUserCompanyMapping_GetById", dynamicParameters, "User Company Mapping - GetById");
            var detailsList = userCompanyDetails.ToList();

            // Prepare Output Result
            var result = new ResultList<UserCompanyMappingDetail>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessful"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = detailsList.Count,
                List = detailsList
            };

            return result;
        }

        public async Task<Result> UpdateAsync(UserCompanyMappingUpdate objUserCompanyMapping)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Create XML for the update operation
            string xmlData = CreateXmlForUpdate(objUserCompanyMapping);

            // Input Parameter
            dynamicParameters.Add("@XmlUserCompanyMapping", xmlData, DbType.Xml);

            // Output Parameters
            dynamicParameters.Add("@IsSuccessful", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 255);

            // Execute Stored Procedure
            DataBaseFactory.QuerySP("Usp_MasterUserCompanyMapping_Update", dynamicParameters, "User Company Mapping - Update");

            // Prepare Output Result
            var result = new Result()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessful"),
                Message = dynamicParameters.Get<string>("@Message")
            };

            return result;
        }

        private string CreateXmlForUpdate(UserCompanyMappingUpdate mapping)
        {
            var xml = new StringBuilder();
            xml.Append("<MasterUserCompanyMapping>");
            xml.Append($"<UserId>{mapping.UserId}</UserId>");
            xml.Append($"<UpdateBy>{mapping.UpdateBy}</UpdateBy>");
            xml.Append("<CompanyList>");

            foreach (var company in mapping.CompanyList)
            {
                xml.Append("<MasterUserCompanyMapping>");
                xml.Append($"<UserId>{company.UserId}</UserId>");
                xml.Append($"<CompanyId>{company.CompanyId}</CompanyId>");
                xml.Append($"<IsActive>{(company.IsActive ? 1 : 0)}</IsActive>");
                xml.Append($"<UpdateBy>{company.UpdateBy}</UpdateBy>");
                xml.Append("</MasterUserCompanyMapping>");
            }

            xml.Append("</CompanyList>");
            xml.Append("</MasterUserCompanyMapping>");

            return xml.ToString();
        }
    }
}


using TMSWebAPI.Helper;
using Dapper;
using System.Data;
using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public class MenuRepository : BaseRepository, IMenuRepository
    {



        public async Task<ResultList<NameValue>> GetSubModulesByModuleId(int moduleId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@ModuleId", moduleId, DbType.Int32);
            parameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);

            var subModules = DataBaseFactory.QuerySP<NameValue>(
                "Usp_Master_GetSubModulesByModuleId",
                parameters,
                "MenuRepository - GetSubModulesByModuleId"
            ).ToList();

            return new ResultList<NameValue>
            {
                IsSuccessfull = parameters.Get<bool>("@IsSuccessfull"),
                Message = parameters.Get<string>("@Message"),
                List = subModules
            };
        }
        public async Task<ResultList<MasterMenu>> GetByRoleId(byte roleId, long companyId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@RoleId", roleId, DbType.Byte);
            parameters.Add("@CompanyId", companyId, DbType.Int64);
            parameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);

            var menus = DataBaseFactory.QuerySP<MasterMenu>(
                "Usp_MasterMenu_GetMenuAccessListByRoleId",
                parameters,
                "MasterMenu - GetByRoleId"
            ).ToList();

            return new ResultList<MasterMenu>
            {
                IsSuccessfull = parameters.Get<bool>("@IsSuccessfull"),
                Message = parameters.Get<string>("@Message"),
                List = menus
            };
        

        
        }

        // Get menus by UserId
        public async Task<ResultList<MasterMenu>> GetByUserId(long userId, long companyId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@UserId", userId, DbType.Int64);
            parameters.Add("@CompanyId", companyId, DbType.Int64);
            parameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);

            var menus = DataBaseFactory.QuerySP<MasterMenu>(
                "Usp_MasterMenu_GetMenuAccessListByUserId",
                parameters,
                "MasterMenu - GetByUserId"
            ).ToList();

            return new ResultList<MasterMenu>
            {
                IsSuccessfull = parameters.Get<bool>("@IsSuccessfull"),
                Message = parameters.Get<string>("@Message"),
                List = menus
            };
        }

        // Update MasterMenu Access
            public async Task<InsertResult> UpdateAccess(MenuAccessDTO obj)
            {
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@XmlMasterMenuAccess", XmlUtility.XmlSerializeToString(obj), DbType.Xml);
                parameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
                parameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);

                DataBaseFactory.QuerySP(
                    "Usp_MasterMenu_Update",
                    parameters,
                    "MasterMenu - UpdateAccess"
                );

                return new InsertResult
                {
                    IsSuccessfull = parameters.Get<bool>("@IsSuccessfull"),
                    Message = parameters.Get<string>("@Message"),
                };
            }


    }
}

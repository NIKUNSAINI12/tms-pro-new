//namespace TMSWebAPI.Master.Repository
//{
//    public class AccountOpeningPartyRepository
//    {
//    }
//}


using Dapper;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Security.Principal;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public class AccountOpeningPartyRepository : IAccountOpeningPartyRepository
    {
        public async Task<InsertResult> CreateAsync(MasterAccountOpeningParty accountOpeningParty)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlAccountOpeningParty", (object)XmlUtility.XmlSerializeToString((object)accountOpeningParty), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            // Output params
            //dynamicParameters.Add("@XmlAccount", (object)XmlUtility.XmlSerializeToString((object)account), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());
           
            
            
            DataBaseFactory.QuerySP("Usp_MasterAccountOpeningParty_InsertUpdate", dynamicParameters, "Insert/Update Account Opening Party");

            return new InsertResult
            {
                Id = 0, // SP does not return PartyId
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };
        }

        //public async Task<Result> UpdateAsync(MasterAccountOpeningParty accountOpeningParty)
        //{
        //    DynamicParameters dynamicParameters = new DynamicParameters();

        //    dynamicParameters.Add("@XmlAccountOpeningParty",
        //        XmlUtility.XmlSerializeToString(accountOpeningParty), DbType.Xml);

        //    dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
        //    dynamicParameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

        //    DataBaseFactory.QuerySP("Usp_MasterAccountOpeningParty_InsertUpdate", dynamicParameters, "Update Account Opening Party");

        //    return new Result
        //    {
        //        IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
        //        Message = dynamicParameters.Get<string>("@Message")
        //    };
        //}

        public async Task<IEnumerable<dynamic>> GetAllAsync(AccountOpeningPartyCreditDebitRequest request)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@PartType", (object)request.PartType, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@PartyId", (object)request.PartyId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@LocationId", (object)request.LocationId, new DbType?(DbType.Byte), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@AccountId", (object)request.AccountId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@FinYear", (object)request.FinYear, new DbType?(DbType.String), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            var partyData = DataBaseFactory.QuerySP<dynamic>(
                "[Usp_MasterAccountOpeningParty_GetCreditDebit]", dynamicParameters, "AccountOpeningParty_GetAll");
            var accountOpeningList = partyData.ToList();

            return accountOpeningList;
        }



        public async Task<ResultList<dynamic>> GetAutoCompleteUserList(string UserName, string UserTypeId = null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input parameters
            dynamicParameters.Add("@UserName", UserName);
            dynamicParameters.Add("@UserTypeId", UserTypeId);

            // Execute SP
            var list = DataBaseFactory.QuerySP<dynamic>(
                            "Usp_MasterUser_GetAutoCompleteUserList",
                            dynamicParameters,
                            "MasterUser_GetAutoCompleteUserList")
                        .ToList();

            return new ResultList<dynamic>
            {
                Data = list
            };
        }

        public async Task<ResultList<dynamic>> GetAutoCompleteVendorList(
        string vendorCode,
        byte vendorTypeId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input params
            dynamicParameters.Add("@VendorCode", vendorCode);
            dynamicParameters.Add("@VendorTypeId", vendorTypeId);

            // Execute SP
            var list = DataBaseFactory.QuerySP<dynamic>(
                        "Usp_MasterVendor_GetAutoCompleteVendorList",
                        dynamicParameters,
                        "MasterVendor_GetAutoCompleteVendorList").ToList();

            return new ResultList<dynamic>
            {
                Data = list,
                IsSuccessfull = true,
                Message = list.Count > 0 ? "Success" : "Not Found"
            };
        }
        public async Task<ResultList<dynamic>> GetAutoCompleteDriverList(string driverName)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input param
            dynamicParameters.Add("@DriverName", driverName);

            // Execute stored procedure
            var list = DataBaseFactory.QuerySP<dynamic>(
                            "Usp_MasterDriver_GetAutoCompleteDriverList",
                            dynamicParameters,
                            "MasterDriver_GetAutoCompleteDriverList"
                       ).ToList();

            return new ResultList<dynamic>
            {
                Data = list,
                IsSuccessfull = true,
                Message = list.Count > 0 ? "Success" : "Not Found"
            };
        }


    }
}


using Dapper;
using Org.BouncyCastle.Asn1.Ocsp;
using System.Data;
using System.Security.Principal;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;


namespace TMSWebAPI.Master.Repository
{
    public class AccountOpeningRepository: IAccountOpeningRepository
    {



        public async Task<InsertResult> CreateAsync(MasterAccountOpening accountOpening)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Pass XML model
            dynamicParameters.Add("@XmlAccountOpening",XmlUtility.XmlSerializeToString(accountOpening), DbType.Xml);

            // Correct Output parameters
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            // Call your SP
            DataBaseFactory.QuerySP("Usp_MasterAccountOpening_InsertUpdate", dynamicParameters, "Insert/Update Account Opening");

            return new InsertResult
            {
                Id = 0, // SP does not return AccountId
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };
        }

        public async Task<Result> UpdateAsync(MasterAccountOpening accountOpening)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlAccountOpening",
                XmlUtility.XmlSerializeToString(accountOpening), DbType.Xml);

            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, size: 500, direction: ParameterDirection.Output);

            DataBaseFactory.QuerySP("Usp_MasterAccountOpening_InsertUpdate", dynamicParameters, "Update Account Opening");

            return new Result
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };
        }



     public async Task<IEnumerable<AccountOpeningDetail>> GetAllAsync(AccountOpeningRequest request)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            // Input Parameters
            dynamicParameters.Add("@IsLocationWise", (object)request.IsLocationWise, new DbType?(DbType.Boolean), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Id", (object)request.Id, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@AccountCategoryId", (object)request.AccountCategoryId, new DbType?(DbType.Byte), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@AccountId", (object)request.AccountId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@LocationId", (object)request.LocationId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@FinYear", (object)request.FinYear, new DbType?(DbType.String), new ParameterDirection?(), new int?(10), new byte?(), new byte?());
          
            // Execute Stored Procedure
            var accountOpeningData = DataBaseFactory.QuerySP<AccountOpeningDetail>("Usp_MasterAccountOpening_GetAll", dynamicParameters, "AccountOpeningMasterList_GetAll");
            var accountOpeningList = accountOpeningData.ToList();

            // Prepare Output Result
          

            return accountOpeningList;
        }


        //add Anchal for autocomplete location

        public async Task<ResultList<dynamic>> GetAutoCompleteLocationList(string LocationCode, string OwnershipTypeId=null)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            // Input
            dynamicParameters.Add("@LocationCode", LocationCode);
            dynamicParameters.Add("@OwnershipTypeId", OwnershipTypeId);

            // Execute SP
            var list = DataBaseFactory.QuerySP<dynamic>(
                "Usp_MasterLocation_GetAutoCompleteLocationList",
                dynamicParameters,
                "MasterLocation_GetAutoCompleteLocationList").ToList();

            return new ResultList<dynamic>
            {
                Data = list,
                //IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessful"),
                //Message = dynamicParameters.Get<string>("@Message")
            };
        }


        public async Task<ResultList<dynamic>> GetAutoCompleteAccountList(string accountCode, long locationId)
        {
            DynamicParameters param = new DynamicParameters();

            param.Add("@AccountCode", accountCode);
            param.Add("@LocationId", locationId);

            var list = DataBaseFactory.QuerySP<dynamic>(
                "Usp_MasterAccount_GetAccountAutoCompleteList",
                param,
                "MasterAccount_GetAutoCompleteList"
            ).ToList();

            return new ResultList<dynamic>
            {
                Data = list,
                IsSuccessfull = true,
                Message = "Success"
            };
        }


    }
}


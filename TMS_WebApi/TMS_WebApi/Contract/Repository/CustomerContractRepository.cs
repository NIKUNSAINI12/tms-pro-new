using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Models;

namespace TMSWebAPI.Contract.Repository
{
    public class CustomerContractRepository:ICustomerContractRepository
    {
        public async Task<RateInquiry> GetRateInquiryAsync(
      short customerId,
      byte matrixTypeId,
      short fromLocationId,
      short toLocationId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@CustomerId",(object)customerId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@MatrixType", (object)matrixTypeId, new DbType?(DbType.Byte), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@FromLocation", (object)fromLocationId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@ToLocation" , (Object)toLocationId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            //      dynamicParameters.Add("@IsCustomerContract", (object) null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            //      DataBaseFactory.QuerySP<RateInquiry>("Usp_CustomerContract_RateInquiry", (object) dynamicParameters, "CustomerContract Master - GetRateInquiry");
            // return dynamicParameters.Get<bool>("@IsCustomerContract");
            //return DataBaseFactory.QuerySP<RateInquiry>("Usp_CustomerContract_RateInquiry", (object)dynamicParameters, "CustomerContract Master - GetOdaDetail").FirstOrDefault<RateInquiry>();

            var result = DataBaseFactory.QuerySP<RateInquiry>(
                   "Usp_CustomerContract_RateInquiry",
                   dynamicParameters,
                   "CustomerContract Master - GetRateInquiry"
               ).FirstOrDefault();

            return result;
        }
    }
 }


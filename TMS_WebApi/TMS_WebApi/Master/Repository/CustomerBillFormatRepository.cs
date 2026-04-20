using System.Data;
using Dapper;
using TMSWebAPI.Helper;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;


namespace TMSWebAPI.Repositories
{
    public class CustomerBillFormatRepository:ICustomerBillFormatRepository
    {
        public async Task<InsertResult>BillFormatMapping(MasterCustomerBillFormat obj)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@XmlCustomerBillFormatMapping", XmlUtility.XmlSerializeToString(obj), DbType.Xml);
            dynamicParameters.Add("@IsSuccessfull", dbType: DbType.Boolean, direction: ParameterDirection.Output);
            dynamicParameters.Add("@Message", dbType: DbType.String, direction: ParameterDirection.Output, size: 500);

            DataBaseFactory.QuerySP("Usp_MasterCustomerBillFormat_InsertNEW", dynamicParameters, "CustomerBillFormat - Insert");

            return new InsertResult
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),

            };
        }
    }
}

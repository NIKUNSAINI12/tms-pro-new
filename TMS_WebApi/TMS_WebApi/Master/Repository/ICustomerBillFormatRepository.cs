using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Repository
{
    public interface ICustomerBillFormatRepository
    {
        Task<InsertResult> BillFormatMapping(MasterCustomerBillFormat obj);
    }
}

using TMSWebAPI.Models;
namespace TMSWebAPI.Contract.Repository
{
    public interface ICustomerContractRepository
    {
        Task<RateInquiry> GetRateInquiryAsync(
              short customerId,
              byte matrixTypeId,
              short fromLocationId,
              short toLocationId);
    }
}

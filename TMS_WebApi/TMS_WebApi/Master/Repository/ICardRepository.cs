//namespace TMSWebAPI.Master.Repository
//{
//    public interface ICardRepository
//    {
//    }
//}


using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public interface ICardRepository
    {
        Task<InsertResult> CreateAsync(MasterCard card);
        Task<Result> UpdateAsync(MasterCard card);
        Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10);
        Task<ResultById<MasterCard>> GetByIdAsync(int CardId);
         Task<IEnumerable<MasterCard>> GetCardListByCardTypeAsync(int isFuelCard, string AccountId);
        Task<InsertResult> Deposite(CardDeposit card);


    }
}

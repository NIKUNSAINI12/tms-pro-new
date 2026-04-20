//namespace TMSWebAPI.Master.Repository
//{
//    public class CardRepository
//    {
//    }
//}

using Dapper;
using System.Data;
using TMSWebAPI.Helper;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Repository
{
    public class CardRepository : ICardRepository
    {
        public async Task<InsertResult> CreateAsync(MasterCard card)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlCard", XmlUtility.XmlSerializeToString(card), DbType.Xml);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 255);
            dynamicParameters.Add("@DocumentId", null, DbType.Int32, ParameterDirection.Output);

            DataBaseFactory.QuerySP("Usp_MasterCard_Insert", dynamicParameters, "Insert Card");

            return new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Id = dynamicParameters.Get<int>("@DocumentId"),
            };
        }

        public async Task<Result> UpdateAsync(MasterCard card)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlCard", XmlUtility.XmlSerializeToString(card), DbType.Xml);
            dynamicParameters.Add("@DocumentId", null, DbType.Int32, ParameterDirection.Output);
            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 255);

            DataBaseFactory.QuerySP("Usp_MasterCard_Update", dynamicParameters, "Update Card");

            return new Result()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message")
            };
        }

        public async Task<ResultList<dynamic>> GetAllAsync(string? SearchText, int pageNumber = 1, int pageSize = 10)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@PageNumber", pageNumber, DbType.Int32);
            dynamicParameters.Add("@PageSize", pageSize, DbType.Int32);
            dynamicParameters.Add("@SearchText", SearchText, DbType.String, size: 100);

            dynamicParameters.Add("@IsSuccessfull", null, DbType.Boolean, ParameterDirection.Output);
            dynamicParameters.Add("@Message", null, DbType.String, ParameterDirection.Output, 255);
            dynamicParameters.Add("@TotalCount", null, DbType.Int32, ParameterDirection.Output);

            var cardList = DataBaseFactory.QuerySP<dynamic>("Usp_MasterCard_GetAll", dynamicParameters, "Card_GetAll").ToList();

            return new ResultList<dynamic>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                TotalCount = dynamicParameters.Get<int>("@TotalCount"),
                List = cardList
            };
        }

        public async Task<ResultById<MasterCard>> GetByIdAsync(int CardId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
          //  dynamicParameters.Add("@CardId", CardId, DbType.Int32);
            dynamicParameters.Add("@CardId", (object)CardId, new DbType?(DbType.Int32), new ParameterDirection?(), new int?(), new byte?(), new byte?());

            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());

            var card = DataBaseFactory.QuerySP<MasterCard>("Usp_MasterCard_GetDetailById", dynamicParameters, "Card_GetById").FirstOrDefault();

            return new ResultById<MasterCard>()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
                Data = card
            };
        }



        public async Task<IEnumerable<MasterCard>> GetCardListByCardTypeAsync(int isFuelCard, string AccountId)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();
            dynamicParameters.Add("@IsFuelCard", (object)isFuelCard, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@AccountId", (object)AccountId, new DbType?(DbType.Int16), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            return DataBaseFactory.QuerySP<MasterCard>("Usp_MasterCard_GetCardListByCardType", (object)dynamicParameters, "Cash Card Master - GetCardListByCardType");
        }



        public async Task<InsertResult> Deposite(CardDeposit card)
        {
            DynamicParameters dynamicParameters = new DynamicParameters();

            dynamicParameters.Add("@XmlCardDeposit", (object)XmlUtility.XmlSerializeToString((object)card), new DbType?(DbType.Xml), new ParameterDirection?(), new int?(), new byte?(), new byte?());
            // Output parameters
            dynamicParameters.Add("@IsSuccessfull", null, new DbType?(DbType.Boolean), new ParameterDirection?(ParameterDirection.Output), new int?(), new byte?(), new byte?());
            dynamicParameters.Add("@Message", null, new DbType?(DbType.String), new ParameterDirection?(ParameterDirection.Output), new int?(255), new byte?(), new byte?());

            await DataBaseFactory.QuerySPAsync("Usp_MasterCard_Deposit", dynamicParameters, "Insert Card");

            //DataBaseFactory.QuerySPAsync("Usp_MasterCard_Deposit", dynamicParameters, "Insert Card");

            return new InsertResult()
            {
                IsSuccessfull = dynamicParameters.Get<bool>("@IsSuccessfull"),
                Message = dynamicParameters.Get<string>("@Message"),
            };
        }

    }
}

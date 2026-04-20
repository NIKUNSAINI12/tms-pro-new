//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;

//namespace TMSWebAPI.Master.Controller
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class CardController : ControllerBase
//    {
//    }
//}


using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;
using TMSWebAPI.Repository;

namespace TMSWebAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class CardController : ControllerBase
    {
        private readonly ICardRepository cardRepository;

        public CardController(ICardRepository _cardRepository)
        {
            cardRepository = _cardRepository;
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> CreateCardAsync([FromBody] MasterCard card)
        {
            ModelResponse response = new ModelResponse();

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                card.EntryBy = decryptedUserId.ToString();

                var result = await cardRepository.CreateAsync(card);

                response.IsSuccess = result.IsSuccessfull;
                response.StatusCode = result.IsSuccessfull ? 200 : 400;
                response.Message = result.Message;
                response.DocumentId = result.IsSuccessfull ? result.Id.ToString() : null;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.StatusCode = 500;
                response.Message = $"Error: {ex.Message}";
                return Ok(response);
            }
        }

        [Authorize]
        [HttpPut]
        public async Task<IActionResult> UpdateCardAsync([FromBody] MasterCard card)
        {
            ModelResponse response = new ModelResponse();

            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
                card.UpdateBy = decryptedUserId.ToString();
                card.EntryBy = decryptedUserId.ToString();

                var result = await cardRepository.UpdateAsync(card);

                response.IsSuccess = result.IsSuccessfull;
                response.StatusCode = result.IsSuccessfull ? 200 : 400;
                response.Message = result.Message;

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.StatusCode = 500;
                response.Message = $"Error: {ex.Message}";
                return Ok(response);
            }
        }

        [Authorize]
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllAsync(string? SearchText = null, int pageNumber = 1, int pageSize = 10)
        {
            ModelResponse response = new ModelResponse();

            try
            {
                var result = await cardRepository.GetAllAsync(SearchText, pageNumber, pageSize);

                response.IsSuccess = result.IsSuccessfull;
                response.StatusCode = result.IsSuccessfull ? 200 : 400;
                response.Message = result.Message;
                response.TotalCount = result.TotalCount;
                response.Data = result.List;

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.StatusCode = 500;
                response.Message = $"Error: {ex.Message}";
                return Ok(response);
            }
        }

        [Authorize]
        [HttpGet("{CardId}")]
        public async Task<IActionResult> GetByIdAsync([FromRoute] int CardId)
        {
            ModelResponse response = new ModelResponse();

            try
            {
                var result = await cardRepository.GetByIdAsync(CardId);

                response.IsSuccess = result.IsSuccessfull;
                response.StatusCode = result.IsSuccessfull ? 200 : 400;
                response.Message = result.Message;
                response.Data = result.Data;

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.StatusCode = 500;
                response.Message = $"Error: {ex.Message}";
                return Ok(response);
            }
        }



        [Authorize]
        [HttpGet("GetCardListByCardType")]
        public async Task<IActionResult> GetCardListByCardTypeAsync([FromQuery] int isFuelCard, [FromQuery] string AccountId)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                var result = await cardRepository.GetCardListByCardTypeAsync(isFuelCard, AccountId);

                modelResponse.IsSuccess = true;
                modelResponse.Message = "Data fetched successfully";
                modelResponse.Data = result;
                modelResponse.StatusCode = 200;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message = $"An error occurred: {ex.Message}";
                modelResponse.StatusCode = 500; // Internal Server Error

                return Ok(modelResponse);
            }
        }

        [Authorize]
        [HttpPost("Deposite")]
        public async Task<IActionResult> CreateCardDepositAsync([FromBody] CardDeposit cardDeposit)
    {
        ModelResponse response = new ModelResponse();

        try
        {

            var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
             //cardDeposit.EntryBy = decryptedUserId.ToString();



                cardDeposit.CardDetailList.ForEach(m =>
                {
                    m.EntryBy = decryptedUserId.ToString();
                    m.LocationId = 1;
                    m.CompanyId = 1;
                    m.FinYear = "2025";  // Here Location ,Company and FineYear is hardCode
                });



                var result = await cardRepository.Deposite(cardDeposit);


            response.IsSuccess = result.IsSuccessfull;
            response.StatusCode = result.IsSuccessfull ? 200 : 400;
            response.Message = result.Message;
            response.DocumentId = result.IsSuccessfull ? result.Id.ToString() : null;


            return Ok(response);
        }
        catch (Exception ex)
        {
            response.IsSuccess = false;
            response.StatusCode = 500;
            response.Message = $"Error: {ex.Message}";
            return Ok(response);
        }
    }

}
}

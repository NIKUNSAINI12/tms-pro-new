//FuelController

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Master.Repository;
using TMSWebAPI.Models;

namespace TMSWebAPI.Master.Controller
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class FuelBrandController : ControllerBase
    {
        private readonly IFuelBrandRepository fuelBrandRepository;

        public FuelBrandController(IFuelBrandRepository _fuelBrandRepository)
        {
            this.fuelBrandRepository = _fuelBrandRepository;
        }

        //[Authorize]
        //[HttpPost]
        //public async Task<IActionResult> Create([FromBody] MasterFuelBrand masterFuelBrand)
        //{
        //    ModelResponse modelResponse = new ModelResponse();
        //    try
        //    {
        //        var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
        //        masterFuelBrand.EntryBy = decryptedUserId.ToString();
        //        var response = await fuelBrandRepository.Create(masterFuelBrand);

        //        modelResponse.IsSuccess = response.IsSuccessfull;
        //        modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
        //        modelResponse.Message = response.Message;
        //        modelResponse.DocumentId = response.IsSuccessfull ? response.Id.ToString() : null;

        //        return Ok(modelResponse);
        //    }
        //    catch (Exception ex)
        //    {
        //        modelResponse.IsSuccess = false;
        //        modelResponse.Message = $"An error occurred: {ex.Message}";
        //        modelResponse.StatusCode = 500;
        //        return Ok(modelResponse);
        //    }
        //}



        //[Authorize]
        //[HttpPost]
        //public async Task<IActionResult> Create([FromBody] MasterFuelBrand masterFuelBrand)
        //{
        //    ModelResponse modelResponse = new ModelResponse();

        //    try
        //    {
        //        // 1️⃣ Model validation (equivalent to ModelState.IsValid)
        //        if (!ModelState.IsValid)
        //        {
        //            modelResponse.IsSuccess = false;
        //            modelResponse.StatusCode = 400;
        //            modelResponse.Message = "Invalid model data.";
        //            return Ok(modelResponse);
        //        }

        //        // 2️⃣ Checkbox → Boolean mapping (FuelType logic)
        //        if (masterFuelBrand.FuelType != null)
        //        {
        //            foreach (var multiCheckBox in masterFuelBrand.FuelType)
        //            {
        //                if (multiCheckBox.Value == "1" && multiCheckBox.IsChecked)
        //                    masterFuelBrand.IsDiesel = true;

        //                if (multiCheckBox.Value == "2" && multiCheckBox.IsChecked)
        //                    masterFuelBrand.IsPetrol = true;

        //                if (multiCheckBox.Value == "3" && multiCheckBox.IsChecked)
        //                    masterFuelBrand.IsCng = true;
        //            }
        //        }

        //        // 3️⃣ Logged-in user (API equivalent of SessionUtility.LoginUserId)
        //        var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

        //        CommonResponse response;

        //        // 4️⃣ Insert or Update decision
        //        if (masterFuelBrand.FuelBrandId > 0)
        //        {
        //            // UPDATE
        //            masterFuelBrand.UpdateBy = decryptedUserId.ToString();
        //            response = await fuelBrandRepository.Update(masterFuelBrand);
        //        }
        //        else
        //        {
        //            // INSERT
        //            masterFuelBrand.EntryBy = decryptedUserId.ToString();
        //            response = await fuelBrandRepository.Create(masterFuelBrand);
        //        }

        //        // 5️⃣ API response mapping
        //        modelResponse.IsSuccess = response.IsSuccessfull;
        //        modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
        //        modelResponse.Message = response.Message;
        //        modelResponse.DocumentId = response.IsSuccessfull ? response.Id.ToString() : null;

        //        return Ok(modelResponse);
        //    }
        //    catch (Exception ex)
        //    {
        //        modelResponse.IsSuccess = false;
        //        modelResponse.StatusCode = 500;
        //        modelResponse.Message = $"An error occurred: {ex.Message}";
        //        return Ok(modelResponse);
        //    }
        //}



        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] MasterFuelBrand masterFuelBrand)
        {
            ModelResponse modelResponse = new ModelResponse();

            try
            {
                // 1️⃣ Model validation
                if (!ModelState.IsValid)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.StatusCode = 400;
                    modelResponse.Message = "Invalid model data.";
                    return Ok(modelResponse);
                }

                // 2️⃣ FuelType checkbox → boolean flags
                if (masterFuelBrand.FuelType != null)
                {
                    foreach (var item in masterFuelBrand.FuelType)
                    {
                        if (item.Value == "1" && item.IsChecked)
                            masterFuelBrand.IsDiesel = true;

                        if (item.Value == "2" && item.IsChecked)
                            masterFuelBrand.IsPetrol = true;

                        if (item.Value == "3" && item.IsChecked)
                            masterFuelBrand.IsCng = true;
                    }
                }

                // 3️⃣ Logged-in user
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                // 4️⃣ Insert / Update logic
                if (masterFuelBrand.FuelBrandId > 0)
                {
                    // UPDATE
                    masterFuelBrand.UpdateBy = decryptedUserId.ToString();

                    Result updateResult = await fuelBrandRepository.Update(masterFuelBrand);

                    modelResponse.IsSuccess = updateResult.IsSuccessfull;
                    modelResponse.StatusCode = updateResult.IsSuccessfull ? 200 : 400;
                    modelResponse.Message = updateResult.Message;
                    modelResponse.DocumentId = masterFuelBrand.FuelBrandId.ToString();
                }
                else
                {
                    // INSERT
                    masterFuelBrand.EntryBy = decryptedUserId.ToString();

                    InsertResult insertResult = await fuelBrandRepository.Create(masterFuelBrand);

                    modelResponse.IsSuccess = insertResult.IsSuccessfull;
                    modelResponse.StatusCode = insertResult.IsSuccessfull ? 200 : 400;
                    modelResponse.Message = insertResult.Message;
                    modelResponse.DocumentId = insertResult.IsSuccessfull
                        ? insertResult.Id.ToString()
                        : null;
                }

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.StatusCode = 500;
                modelResponse.Message = $"An error occurred: {ex.Message}";
                return Ok(modelResponse);
            }
        }


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? searchTerm = null, [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10, [FromQuery] DateTime? startDate = null,
        [FromQuery] DateTime? endDate = null)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await fuelBrandRepository.GetAll(searchTerm, pageNumber, pageSize, startDate, endDate);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.Message = result.Message;
                modelResponse.Data = result.List;
                modelResponse.TotalCount = result.TotalCount;
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message = $"An error occurred: {ex.Message}";
                modelResponse.StatusCode = 500;
                return Ok(modelResponse);
            }
        }

        [Authorize]
        [HttpGet("{fuelBrandId}")]
        public async Task<IActionResult> GetById([FromRoute] byte fuelBrandId)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await fuelBrandRepository.GetById(fuelBrandId);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.Message = result.Message;
                modelResponse.Data = result.Data;
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message = $"An error occurred: {ex.Message}";
                modelResponse.StatusCode = 500;
                return Ok(modelResponse);
            }
        }

        //    [Authorize]
        //    [HttpPut("{fuelBrandId}")]
        //    public async Task<IActionResult> Update([FromRoute] byte fuelBrandId, [FromBody] MasterFuelBrand masterFuelBrand)
        //    {
        //        ModelResponse modelResponse = new ModelResponse();

        //        if (fuelBrandId == 0 || masterFuelBrand.FuelBrandId == 0 || fuelBrandId != masterFuelBrand.FuelBrandId)
        //        {
        //            modelResponse.IsSuccess = false;
        //            modelResponse.StatusCode = 400;
        //            modelResponse.Message = "FuelBrandId mismatched. Update failed.";
        //            return Ok(modelResponse);
        //        }

        //        try
        //        {
        //            var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
        //            masterFuelBrand.UpdateBy = decryptedUserId.ToString();
        //            var response = await fuelBrandRepository.Update(masterFuelBrand);

        //            modelResponse.IsSuccess = response.IsSuccessfull;
        //            modelResponse.StatusCode = response.IsSuccessfull ? 200 : 400;
        //            modelResponse.Message = response.Message;

        //            return Ok(modelResponse);
        //        }
        //        catch (Exception ex)
        //        {
        //            modelResponse.IsSuccess = false;
        //            modelResponse.Message = $"An error occurred: {ex.Message}";
        //            modelResponse.StatusCode = 500;
        //            return Ok(modelResponse);
        //        }
        //    }
        //}
    }
}
// Controllers/UserCompanyMappingController.cs
using TMSWebAPI.Repository;
using TMSWebAPI.Models;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Helper;
using Microsoft.AspNetCore.Authorization;

namespace TMSWebAPI.Controller
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class UserCompanyMappingController : ControllerBase
    {
        private readonly IUserCompanyMappingRepository userCompanyMappingRepository;
        private readonly IUserRepository userRepository;

        public UserCompanyMappingController(IUserCompanyMappingRepository _userCompanyMappingRepository, IUserRepository _userRepository)
        {
            this.userCompanyMappingRepository = _userCompanyMappingRepository;
            this.userRepository = _userRepository;
        }

        /// <summary>
        /// Get all user company mappings
        /// </summary>
        /// <returns>List of all user company mappings</returns>
        [HttpGet("GetAll")]
        [Authorize]
        public async Task<IActionResult> GetAllAsync(string? SearchText = null, int pageNumber = 1, int pageSize = 10)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await this.userCompanyMappingRepository.GetAllAsync(SearchText,pageNumber,pageSize);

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

        /// <summary>
        /// Get company mappings for a specific user
        /// </summary>
        /// <param name="userId">User ID</param>
        /// <returns>List of companies mapped to the user</returns>
        [HttpGet("GetByUserId/{userId}")]
        [Authorize]
        public async Task<IActionResult> GetByUserIdAsync(short userId)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                var result = await this.userCompanyMappingRepository.GetByIdAsync(userId);

                if (result.List == null || !result.List.Any())
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "No company mappings found for this user.";
                    modelResponse.StatusCode = 404;
                    return Ok(modelResponse);
                }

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

        /// <summary>
        /// Update user company mappings
        /// </summary>
        /// <param name="objUserCompanyMapping">User company mapping data</param>
        /// <returns>Update result</returns>
        [HttpPut("Update")]
        [ValidateModel]
        [Authorize]
        public async Task<IActionResult> UpdateAsync([FromBody] UserCompanyMappingUpdate objUserCompanyMapping)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                if (!this.ModelState.IsValid)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Updated data is not valid.";
                    modelResponse.StatusCode = 400;
                    return Ok(modelResponse);
                }

                // Get user information from context
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                // Set UpdateBy for main object and all company items
                objUserCompanyMapping.UpdateBy = (short)decryptedUserId;

                foreach (var companyItem in objUserCompanyMapping.CompanyList)
                {
                    companyItem.UpdateBy = (short)decryptedUserId;
                    companyItem.UserId = objUserCompanyMapping.UserId; // Ensure consistency
                }

                var result = await this.userCompanyMappingRepository.UpdateAsync(objUserCompanyMapping);

                modelResponse.IsSuccess = result.IsSuccessfull;
                modelResponse.StatusCode = result.IsSuccessfull ? 200 : 400;
                modelResponse.Message = result.Message;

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
    }
}
using TMSWebAPI.Repository;
using TMSWebAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;


namespace TMSWebAPI.Controllers
{
    [Route("api/v1/[controller]")]
    [ApiController]
    public class MenuController : ControllerBase
    {
        private readonly IMenuRepository menuRepository;
        private readonly IRoleRepository roleRepository;

        public MenuController(IMenuRepository _menuRepository, IRoleRepository _roleRepository)
        {
            this.menuRepository = _menuRepository;
            this.roleRepository = _roleRepository;
        }



        [Authorize]
        [HttpGet("SubModulesByModule")]
        public async Task<IActionResult> GetSubModulesByModule(int moduleId)
        {
            ModelResponse response = new ModelResponse();
            try
            {
                var result = await menuRepository.GetSubModulesByModuleId(moduleId);
                response.IsSuccess = result.IsSuccessfull;
                response.Message = result.Message;
                response.Data = result.List;
                response.StatusCode = result.IsSuccessfull ? 200 : 400;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = $"An error occurred: {ex.Message}";
                response.StatusCode = 500;
                return Ok(response);
            }
        }
        [Authorize]
        [HttpGet("ByRole")]
        public async Task<IActionResult> GetByRole(byte roleId)
        {
            ModelResponse response = new ModelResponse();
            try
            {

                var decryptedCompanyId = (long)HttpContext.Items["DecryptedCompanyId"]!;
                //var decryptedLocationId = (long)HttpContext.Items["DecryptedLocationId"]!;
                //var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;
             
                var result = await menuRepository.GetByRoleId(roleId, decryptedCompanyId);
                response.IsSuccess = result.IsSuccessfull;
                response.Message = result.Message;
                response.Data = result.List;
                response.StatusCode = result.IsSuccessfull ? 200 : 400;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = $"An error occurred: {ex.Message}";
                response.StatusCode = 500;
                return Ok(response);
            }
        }

        [Authorize]
        [HttpGet("ByUser")]
        public async Task<IActionResult> GetByUser()
        {
            ModelResponse response = new ModelResponse();
            try
            {
                var decryptedCompanyId = (long)HttpContext.Items["DecryptedCompanyId"]!;
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                var result = await menuRepository.GetByUserId(decryptedUserId, decryptedCompanyId);
                response.IsSuccess = result.IsSuccessfull;
                response.Message = result.Message;
                response.Data = result.List;
                response.StatusCode = result.IsSuccessfull ? 200 : 400;
                return Ok(response);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = $"An error occurred: {ex.Message}";
                response.StatusCode = 500;
                return Ok(response);
            }
        }

        [Authorize]
        [HttpPut("UpdateAccess")]
        public async Task<IActionResult> UpdateAccess([FromBody] MenuAccessDTO masterMenuAccess)
        {
            ModelResponse response = new ModelResponse();
            try
            {
                var decryptedUserId = (long)HttpContext.Items["DecryptedUserId"]!;

                var decryptedCompanyId = Convert.ToByte(HttpContext.Items["DecryptedCompanyId"]!);
                masterMenuAccess.CompanyId = decryptedCompanyId;


                masterMenuAccess.EntryBy = decryptedUserId.ToString();
                masterMenuAccess.MasterMenuList.RemoveAll((MenuDTO m) => !m.IsActive);
                masterMenuAccess.MasterMenuList.ForEach((MenuDTO m) =>
                {
                    m.RoleId = masterMenuAccess.RoleId;
                    m.EntryBy = masterMenuAccess.EntryBy;

                });

                var result = await menuRepository.UpdateAccess(masterMenuAccess);

                response.IsSuccess = result.IsSuccessfull;
                response.Message = result.Message;
                response.StatusCode = result.IsSuccessfull ? 200 : 400;

                return Ok(response);
            }
            catch (Exception ex)
            {
                response.IsSuccess = false;
                response.Message = $"An error occurred: {ex.Message}";
                response.StatusCode = 500;
                return Ok(response);
            }
        }
    }
}

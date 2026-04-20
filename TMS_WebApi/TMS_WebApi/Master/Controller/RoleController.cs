using TMSWebAPI.Repository;
using TMSWebAPI.Models;
using System.Net;
using Microsoft.AspNetCore.Mvc;
using TMSWebAPI.Helper;

namespace TMSWebAPI.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoleController : ControllerBase
    {
        private readonly IRoleRepository roleRepository;
        private readonly IUserRepository userRepository;

        public RoleController(IRoleRepository _roleRepository, IUserRepository _userRepository)
        {
            this.roleRepository = _roleRepository;
            this.userRepository = _userRepository;
        }


        [HttpGet("GetRoleList")]
        public IActionResult GetRoleList()
        {
            var RoleList = this.roleRepository.GetRoleList();

            return Ok(RoleList);
        }


        [HttpGet("GetAll")]
        public IActionResult Index()
        {
            var res = this.roleRepository.GetAll();
            return Ok(res);
        }

        [HttpPost("Insert")]
        [ValidateModel]
        public IActionResult Insert([FromBody] MasterRole objMasterRole)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
                if (!this.ModelState.IsValid)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Inserted data is not valid.";
                    return Ok(modelResponse);
                }
           
                var rolename = this.roleRepository.IsRoleNameAvailable(objMasterRole.RoleName, objMasterRole.RoleId);
                if (!rolename)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Inserted Role Name is already exist.";
                    return Ok(modelResponse);
                }
                this.roleRepository.Insert(objMasterRole);
                modelResponse.IsSuccess = true;
                modelResponse.Message = "Record insert is successfuly.";
                return Ok(modelResponse);
            }
            catch (Exception ex)
            {

                modelResponse.IsSuccess = false;
                modelResponse.Message = ex.Message;
                return StatusCode(500, modelResponse); // Return 500 status code for unexpected errors

            }
        }
        [HttpGet("GetById/{id}")]
        public IActionResult View(short? id)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {

                var res = this.roleRepository.GetById((byte)id.Value);
                if (res == null)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Record is not found.";
                    return Ok(modelResponse);
                }
                modelResponse.IsSuccess = true;
                modelResponse.Data = res;
                return Ok(modelResponse);
            }
            catch (Exception ex)
            {

                modelResponse.IsSuccess = false;
                modelResponse.Message = ex.Message;
                return StatusCode(500, modelResponse); // Return 500 status code for unexpected errors

            }
        }

        [HttpPut("Update/{id}")]
        [ValidateModel]
        public IActionResult Update([FromBody] MasterRole objMasterRole)
        {
            ModelResponse modelResponse = new ModelResponse();
            try
            {
              //  objMasterRole.UpdateBy = Encryption_Class.Decrypt(objMasterRole.UpdateBy);
                if (!this.ModelState.IsValid)
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message = "Inserted data is not valid.";
                    return Ok(modelResponse);
                }
             
                this.roleRepository.Update(objMasterRole);
                modelResponse.IsSuccess = true;
                modelResponse.Message = "Record Update is Successfuly.";

                return Ok(modelResponse);
            }
            catch (Exception ex)
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message = ex.Message;
                return StatusCode(500, modelResponse); // Return 500 status code for unexpected errors

            }
        }

        }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Xml.Serialization;

namespace TMSWebAPI.Models
{
    /// <summary>
    /// This is the DTO (Data Transfer Object) for creating a user.
    /// It should be the ONLY definition of UserCreateModel in your project.
    /// </summary>
    public class UserCreateModel
    {
        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string UserName { get; set; }

        [Required]
        [StringLength(25, MinimumLength = 6)]
        public string Password { get; set; }

        public int? LocationId { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 3)]
        public string Name { get; set; }

        [Required]
        [RegularExpression(@"^[0-9]{10}$", ErrorMessage = "Mobile number must be 10 digits.")]
        public string MobileNo { get; set; }

        [Required]
        [EmailAddress]
        public string EmailId { get; set; }

        [Required]
        public bool Gender { get; set; } // true for Male, false for Female

        public DateTime? DoB { get; set; }
        public DateTime? DoJ { get; set; }
        public string? Address { get; set; }
        public bool IsActive { get; set; } = true;
        public int? UserTypeId { get; set; }
        public string? UserStatus { get; set; }
        public string? ManagerName { get; set; }

        [Required]
        public int? RoleId { get; set; }

        [Required]
        public int? UserCompanyId { get; set; }
    }


    /// <summary>
    /// This class acts as a container for your internal database/entity models.
    /// </summary>
    public class MasterUser
    {
     
        public class UserMaster : BaseModel
        {

            public string? UserId { get; set; }
            public string UserName { get; set; }
            public string Password { get; set; }
            public string Name { get; set; }
            public int? LocationId { get; set; }
            public string MobileNo { get; set; }
            public string EmailId { get; set; }
            public string? RoleName { get; set; }
            public short RoleId { get; set; }
            public bool Gender { get; set; }
            public string? Genderstring { get; set; }

            public DateTime? DoB { get; set; }
            public DateTime? DoJ { get; set; }
            public string? Address { get; set; }
            public string? UserStatus { get; set; }
            public short? UserStatusId { get; set; }
            public int? UserTypeId { get; set; }
            public string? ManagerName { get; set; }

            [XmlIgnore]
            public IFormFile? PhotoPath { get; set; }
            public string? Photo { get; set; }
            public bool IsActive { get; set; }
            public int? UserCompanyId { get; set; }
            public long? DefaultCompanyId { get; set; } 
            public long? DefaultWarehouseId { get; set; }

            public string? DefaultWarehouseName { get; set; }
            public string? DefaultCompanyName { get; set; }

            public int? ManagerId { get; set; }
            public string? UserType { get; set; }

            public string? LocationCode { get; set; }
            public string? UserCompany { get; set; }

        }
        public class ChangePasswordModel
        {
            [Required]
            [StringLength(25, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 25 characters.")]
            public string NewPassword { get; set; }
            public string OldPassword { get; set; }
        }
        public class UserMasterModel : BaseModel
        {
            public string? UserId { get; set; }
            public string UserName { get; set; }
            public string UserEmail { get; set; }
            public string PhoneNumber { get; set; }
            public string? Password { get; set; }
            public short RoleId { get; set; }
            public string? RoleName { get; set; }
            public long DefaultCompanyId { get; set; }
            public string CompanyName { get; set; }
            public bool Status { get; set; }
            public int LocationId { get; set; }
            public string LocationCode { get; set; }
            public int LocationHierarchyId { get; set; }
            public string DefaultCompanyCode { get; set; }
            public string DefaultCompanyName { get; set; }
            public int DefaultWarehouseId { get; set; }
            public string DefaultWarehouseName { get; set; }
            public bool IsActive { get; set; }
        }
        public class UserUpdateModel
        {
            [Required]
            public string Name { get; set; }

            [Required]
            [EmailAddress]
            public string EmailId { get; set; }

            [Required]
            public string MobileNo { get; set; }

            // This will only be set if the user wants to change the password


            public int? LocationId { get; set; }
            public bool Gender { get; set; }
            public DateTime? DoB { get; set; }
            public DateTime? DoJ { get; set; }
            public string? Address { get; set; }
            public bool IsActive { get; set; }
            public int? UserTypeId { get; set; }
            public string? UserStatus { get; set; }
            public int? ManagerId { get; set; }





        }
        // Add this class to your Models
        public class UserListViewModel:BaseModel
        {
            public int UserId { get; set; }
            public string Name { get; set; }
            public string UserName { get; set; }
            public string MobileNo { get; set; }
            public bool IsActive { get; set; }
            public string LocationCode { get; set; }
            public string ManagerName { get; set; }
            public int RoleId { get; set; } // This is now a single int, not a list
            public string RoleName { get; set; }
            public string EmailId { get; set; }
            public string UserType { get; set; }
            public string UserStatus { get; set; }
            public string? Photo { get; set; }
        }

        public class UserRole
        {
            public short RoleId { get; set; }
            public string RoleName { get; set; }
        }
    }
}
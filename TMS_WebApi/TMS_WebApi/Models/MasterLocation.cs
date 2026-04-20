

using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
namespace TMSWebAPI.Models
{
    public class MasterLocation : BaseModel
    {
        [Required(ErrorMessage = "Please enter Location Id")]
        public short LocationId { get; set; }
        public short DataEntryLocationId { get; set; }

        [Required(ErrorMessage = "Please enter Location Hierarchy Id")]
        public byte LocationHierarchyId { get; set; }
        public byte? LocationHierarchyReportingToId { get; set; }
        public string? LocationHierarchyName { get; set; }
        public string? ReportLocationHierarchy { get; set; }
        public string? ReportLocationHierarchyName { get; set; }
        public string? Reportlocation { get; set; }
        public string? ownershipLocationId { get; set; }
        public string? OwnershipLocation { get; set; }

        [Required(ErrorMessage = "Please enter Location Code")]
        [StringLength(10, ErrorMessage = "Location Code must be minimum 2 and maximum 10 character long", MinimumLength = 2)]
        public string LocationCode { get; set; }

        [Required(ErrorMessage = "Please enter Location Name")]
        [StringLength(50, ErrorMessage = "Location Name must be minimum 2 and maximum 50 character long", MinimumLength = 2)]
        public string LocationName { get; set; }

        public string? CountryNameId { get; set; }
        public string? CountryName { get; set; }
        public string? StateNameId { get; set; }
        public string? StateName { get; set; }
        public string? StateId { get; set; }
        public string? ReportLocationId { get; set; }
        public string? CountryId { get; set; }

        [Required(ErrorMessage = "Please enter City Id")]
        public string CityId { get; set; }

        public string? CityName { get; set; }

        [Required(ErrorMessage = "Please enter Pincode")]
        [StringLength(10, ErrorMessage = "Pincode must be minimum 4 and maximum 10 character long", MinimumLength = 4)]
        public string Pincode { get; set; }

        [Required(ErrorMessage = "Please enter Address")]
        [StringLength(300, ErrorMessage = "Address must be minimum 5 and maximum 300 character long", MinimumLength = 5)]
        public string Address { get; set; }

        [Required(ErrorMessage = "Please enter Mobile Number")]
        [StringLength(15, ErrorMessage = "Mobile Number must be minimum 10 and maximum 15 character long", MinimumLength = 10)]
        public string MobileNo { get; set; }

        [Required(ErrorMessage = "Please enter Email Id")]
        [StringLength(50, ErrorMessage = "Email Id must be minimum 5 and maximum 50 character long", MinimumLength = 5)]
        [EmailAddress(ErrorMessage = "Please enter valid Email Id")]
        public string EmailId { get; set; }

        [Required(ErrorMessage = "Please enter Start Date")]
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        [Required(ErrorMessage = "Please specify if location is computerized")]
        public bool IsComputerized { get; set; }

        [Required(ErrorMessage = "Please enter Ownership Type Id")]
        public short OwnershipTypeId { get; set; }
        public string? OwnershipTypeName { get; set; }
        public string? DataEntryLocation { get; set; }
        public string? SavedDataEntryLocation { get; set; }
        public byte? LocationType { get; set; }
        public string? LocationTypeName { get; set; }
        public string? LocationQuality { get; set; }
        public Decimal? Length { get; set; }
        public Decimal? Breadth { get; set; }
        public Decimal? Height { get; set; }
        public Decimal? Area { get; set; }
        public string? rMessage { get; set; }

        [StringLength(50, ErrorMessage = "Longitude must be maximum 50 character long")]
        public string? Longitude { get; set; }

        [StringLength(50, ErrorMessage = "Latitude must be maximum 50 character long")]
        public string? Latitude { get; set; }
        public bool? IsEnableEwaybill { get; set; }
    }
}

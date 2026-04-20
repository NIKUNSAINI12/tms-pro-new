using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class GeoMaster : BaseModel
    {
        public string? GeoId { get; set; }


        public short CountryId { get; set; }

 
        public short StateId { get; set; }

  
        public short CityId { get; set; }

       
        public string PostalCode { get; set; }

        public short Zone { get; set; }

        public string SubZone { get; set; }

       
        public string Region { get; set; }
        public string? CityName { get; set; }
        public string? StateName { get; set; }
        public string? CountryName { get; set; }
        public string? ZoneName { get; set; }

    }


    public class MasterCity : BaseModel
    {
        public string? CityId { get; set; }            // Optional for insert, used in update
        public short StateId { get; set; }
        public short ZoneId { get; set; }
        public short CountryId { get; set; }

        [Required(ErrorMessage = "City Name is required")]
        [StringLength(50, ErrorMessage = "City Name cannot exceed 50 characters")]
        public string CityName { get; set; }
        public string? StateName { get; set; }
        public string? ZoneName { get; set; }

        public string? CountryName { get; set; }
        public bool? IsPermitRequired { get; set; }
        public bool? IsOdaApplicable { get; set; }
        public decimal? OdaKm { get; set; }

    }


    //public class MasterState : BaseModel
    //{
    //    public string? StateId { get; set; }            // Optional for insert, used in update
    //    public short CountryId { get; set; }

    //    [Required(ErrorMessage = "Please enter State Name")]
    //    [StringLength(50, ErrorMessage = "State Name must be minimum 2 and maximum 50 character long", MinimumLength = 2)]

    //    public string StateName { get; set; }
    //    [Required(ErrorMessage = "Please select Country Name")]

    //    public string? CountryName { get; set; }
    //}





    ///Location master
    ///
    public class LocationMaster : BaseModel
    {
        public string? LocationId { get; set; }
        [Required]
        public short StateId { get; set; }
        [Required]
        public short CityId { get; set; }

        [PostalCodeAnnotation]
        [Required]
        public string PostalCode { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "LocationCode must be minimum 2 and maximum 100 character long", MinimumLength = 2)]
        public string LocationCode { get; set; }

        [Required]
        [StringLength(100, ErrorMessage = "LocationName must be minimum 2 and maximum 100 character long", MinimumLength = 2)]
        public string LocationName { get; set; }

        [Required]
        [StringLength(250, ErrorMessage = "Region must be minimum 2 and maximum 100 character long", MinimumLength = 2)]
        public string ServicesOffered { get; set; }
        public string? CityName { get; set; }
        public string? StateName { get; set; }
        [StringLength(250, ErrorMessage = "Address 1 must be  maximum 200 character long", MinimumLength = 0)]

        public string Address1 { get; set; }
        [StringLength(250, ErrorMessage = "Address 2 must be maximum 200 character long", MinimumLength = 0)]

        public string Address2 { get; set; }
        [StringLength(250, ErrorMessage = "Contact Person must be maximum 200 character long", MinimumLength = 0)]

        public string ContactPerson { get; set; }

    }

    //Driver Master
    public class DriverMaster : BaseModel
    {
        public string? DriverId { get; set; }
        public string? DriverCode { get; set; }
        [Required]
        [StringLength(50, ErrorMessage = "FirstName must be minimum 2 and maximum 50 character long", MinimumLength = 2)]

        public string FirstName { get; set; }
        [Required]
        [StringLength(50, ErrorMessage = "LastName must be minimum 2 and maximum 50 character long", MinimumLength = 2)]

        public string LastName { get; set; }
        public DateTime? DateOfBirth { get; set; }
        [Required]
        [StringLength(250, ErrorMessage = "Address must be minimum 2 and maximum 250 character long", MinimumLength = 2)]

        public string Address { get; set; }
        [Required]
        //[StringLength(50, ErrorMessage = "DLNumber must be minimum  and maximum 50 character long", MinimumLength = 10)]

        public string DLNumber { get; set; }
        [Required]
        //[StringLength(50, ErrorMessage = "UlipLicenseNumber must be minimum 10 and maximum 50 character long", MinimumLength = 10)]

        public string UlipLicenseNumber { get; set; }
        public DateTime? UlipValidationDate { get; set; }

    }




}


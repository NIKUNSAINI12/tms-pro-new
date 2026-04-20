////namespace TMSWebAPI.Models
////{
////    public class MasterAirport
////    {
////    }
////}


////  
//// Type: CodeLock.Models.MasterAirport
////  
////  
////  

//using Microsoft.AspNetCore.Mvc;
//using System.ComponentModel.DataAnnotations;


//namespace TMSWebAPI.Models
//{
//    public class MasterAirport : BaseModel
//    {
//        public byte AirportId { get; set; }

//        public string AirportNo { get; set; }

//        public string AirportName { get; set; }

//        public byte CountryId { get; set; }

//        public string CountryName { get; set; }


//        public short StateId { get; set; }

//        public string StateName { get; set; }


//        public int CityId { get; set; }

//        public string CityName { get; set; }


//        public int AlternateCityId { get; set; }

//        public string AlternateCityName { get; set; }
//    }
//}


using System;
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class MasterAirport : BaseModel
    {
    
        public byte? AirportId { get; set; }

        [Required(ErrorMessage = "AirportNo is required.")]
        [StringLength(25, ErrorMessage = "AirportNo cannot exceed 25 characters.")]
        public string AirportNo { get; set; }

        [Required(ErrorMessage = "AirportName is required.")]
        [StringLength(25, ErrorMessage = "AirportName cannot exceed 25 characters.")]
        public string AirportName { get; set; }

        [Required(ErrorMessage = "CityId is required.")]
        public long CityId { get; set; }

        [Required(ErrorMessage = "AlternateCityId is required.")]
        public long AlternateCityId { get; set; }

        [Required(ErrorMessage = "CountryId is required.")]
        [Range(1, byte.MaxValue, ErrorMessage = "CountryId must be between 1 and 255.")]
        public byte CountryId { get; set; }

        [Required(ErrorMessage = "CountryName is required.")]
        public string CountryName { get; set; }

        [Required(ErrorMessage = "StateId is required.")]
        [Range(1, short.MaxValue, ErrorMessage = "StateId must be greater than 0.")]
        public short StateId { get; set; }

        [Required(ErrorMessage = "StateName is required.")]
        public string StateName { get; set; }

        [Required(ErrorMessage = "CityName is required.")]
        public string CityName { get; set; }

        [Required(ErrorMessage = "AlternateCityName is required.")]
        public string AlternateCityName { get; set; }

        // Optional tracking fields
    }
}

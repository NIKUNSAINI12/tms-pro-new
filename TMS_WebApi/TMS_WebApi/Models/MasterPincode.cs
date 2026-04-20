using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class MasterPincode : BaseModel
    {
       
        public string? FromLocationCode { get; set; }
        public short? FromLocationId { get; set; }

       
        public string? LocationCode { get; set; }

        public int PincodeId { get; set; }

        [Required(ErrorMessage = "Please select Country Name")]
       
        public byte CountryId { get; set; }

       
        [Required(ErrorMessage = "Please select State Name")]
        public short StateId { get; set; }

       
        [Required(ErrorMessage = "Please select City Name")]
        public int CityId { get; set; }

      
        public string? CountryName { get; set; }

        
        public string? StateName { get; set; }

      
        public string? CityName { get; set; }

     
        [Required(ErrorMessage = "Please Enter Pincode")]
        [StringLength(10, ErrorMessage = "Pincode must be minimum 6 and maximum 10 character long", MinimumLength = 6)]
        [Remote("IsPincodeAvailable", "Pincode", AdditionalFields = "PincodeId,_PincodeIdToken", ErrorMessage = "Pincode already exists.", HttpMethod = "POST")]
        public string Pincode { get; set; }

        [Required(ErrorMessage = "Please select Area")]
        public string Area { get; set; }
        public short? LocationId { get; set; }
        public string? LocationName { get; set; }
        public string Latitude { get; set; }
        public string Longitude { get; set; }

       
        public bool IsODAApp { get; set; }

       
        [Range(0, 5000, ErrorMessage = "ODA KM must be a greater than or equal to zero")]
        public int ODAKm { get; set; }


    }

}

//using System.ComponentModel.DataAnnotations;


//namespace TMSWebAPI.Models
//{
//    //public class GstRegistration
//    //{
//    //}




//    public class GstRegistration : BaseModel
//    {
//        public long GstId { get; set; }

//        public byte OwnerType { get; set; }

//        public long OwnerId { get; set; }

//        public string OwnerCode { get; set; }

//        public string OwnerName { get; set; }

//        public short CustomerId { get; set; }

//        public string CustomerCode { get; set; }


//        public string CustomerName { get; set; }


//        public bool IsGstRegistered { get; set; }


//        public string DeclarationDocumentName { get; set; }

//        public short StateId { get; set; }

//        public string StateName { get; set; }
//        public string Address { get; set; }

//        public int CityId { get; set; }

//        public string CityName { get; set; }


//        public string ProvisionalId { get; set; }


//        public string? GstTinNo { get; set; }

//        public string GstType { get; set; }


//        public string? Pincode { get; set; }

//        public string? RegistrationType { get; set; }


//        public string PanNo { get; set; }

//    }


//    }



using System;
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class GstRegistration : BaseModel
    {
       // [Required(ErrorMessage = "GstId is required.")]
        public long? GstId { get; set; }

        [Required(ErrorMessage = "OwnerType is required.")]
        [Range(1, byte.MaxValue, ErrorMessage = "OwnerType must be between 1 and 255.")]
        public byte OwnerType { get; set; }

        [Required(ErrorMessage = "OwnerId is required.")]
        public long OwnerId { get; set; }

        public string? OwnerCode { get; set; }

        public string? OwnerName { get; set; }

        [Range(1, short.MaxValue, ErrorMessage = "CustomerId must be greater than 0.")]
        public short? CustomerId { get; set; }

        public string? CustomerCode { get; set; }

        public string? CustomerName { get; set; }

        public bool IsGstRegistered { get; set; }

        public string? DeclarationDocumentName { get; set; }

        [Range(1, short.MaxValue, ErrorMessage = "StateId must be greater than 0.")]
        public short StateId { get; set; }

        public string ? StateName { get; set; }

        [StringLength(300, ErrorMessage = "Address cannot exceed 300 characters.")]
        public string Address { get; set; }

        [Required(ErrorMessage = "CityId is required.")]
        public long CityId { get; set; }

        public string? CityName { get; set; }

        //[StringLength(10, ErrorMessage = "ProvisionalId cannot exceed 10 characters.")]
        public string? ProvisionalId { get; set; }

        [StringLength(15, ErrorMessage = "GstTinNo cannot exceed 15 characters.")]
        public string? GstTinNo { get; set; }

        public string? GstType { get; set; }

        [StringLength(10, ErrorMessage = "Pincode cannot exceed 10 characters.")]
        public string? Pincode { get; set; }

        [StringLength(10, ErrorMessage = "RegistrationType cannot exceed 10 characters.")]
        public string? RegistrationType { get; set; }

        public string? PanNo { get; set; }

        // Add plant locations
        public List<PlantLocation>? PlantLocations { get; set; }


    }

    public class PlantLocation
    {
        public short CityId { get; set; }
        public string Address { get; set; }
        public string Pincode { get; set; }
    }
    public class CityNameRequest
    {
        public string? CityName { get; set; }
    }

}


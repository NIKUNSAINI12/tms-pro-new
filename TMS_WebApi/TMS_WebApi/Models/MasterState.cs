using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    //public class MasterState:BaseModel
    //{


        public class MasterState : BaseModel
        {
            //public MasterState()
            //{
            //    this.MasterStateDocumentList = new List<MasterStateDocument>();
            //}

            [Required(ErrorMessage = "Please select Country Name")]
            public byte CountryId { get; set; }

            public string? StateId { get; set; }

            [Required(ErrorMessage = "Please enter State Name")]
            [StringLength(50, ErrorMessage = "State Name must be minimum 2 and maximum 50 character long", MinimumLength = 2)]
          
            public string StateName { get; set; }
            [Required(ErrorMessage ="Please Enter State Code")]
            [Range(1, 50, ErrorMessage = "State Code must be between 1 and 50")]

            public byte StateCode { get; set; }

            public bool IsServiceTaxExempted { get; set; }

            public bool IsUnionTerritory { get; set; }

            [Required(ErrorMessage = " Please select Country Name")]
            public string CountryName { get; set; }

            //public List<MasterStateDocument> MasterStateDocumentList { get; set; }
        }

    public class CheckIsState
    {
        public bool IsState { get; set; }
        public bool IsUnionTerritory { get; set; }
    }



}


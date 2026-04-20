using Microsoft.AspNetCore.Mvc;
using System;
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    //    public class MasterReceiver:BaseModel
    //    {
    //        public byte? ReceiverId { get; set; }
    //        public short LocationId { get; set; }
    //        public string ReceiverName { get; set; }

    //        // For display purposes
    //        public string? LocationCode { get; set; }
    //        public string? EntryByName { get; set; }
    //        public string? UpdateByName { get; set; }



    //    }



    public class MasterReceiver : BaseModel
    {
        public short ReceiverId { get; set; }

        [Required(ErrorMessage = "Please select Location")]
        public short LocationId { get; set; }

        [StringLength(50, ErrorMessage = "Receiver Name must be minimum 2 and maximum 50 character long", MinimumLength = 2)]
        [Required(ErrorMessage = "Please enter Receiver Name")]
        public string ReceiverName { get; set; }

       
        public string LocationCode { get; set; }
    }
}






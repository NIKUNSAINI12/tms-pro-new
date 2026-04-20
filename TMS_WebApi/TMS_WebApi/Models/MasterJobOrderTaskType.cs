////namespace TMSWebAPI.Models
////{
////    public class MasterJobOrderTaskType
////    {
////    }
////}

//using System.ComponentModel.DataAnnotations;

//namespace TMSWebAPI.Models
//{
//    public class MasterJobOrderTaskType : BaseModel
//    {
//        public byte TaskTypeId { get; set; }
//        public string TaskType { get; set; }

//        public short AccountId { get; set; }


//        public string AccountCode { get; set; }
//    }
//}



using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class MasterJobOrderTaskType : BaseModel
    {
        //[Required(ErrorMessage = "Task Type ID is required")]
        public byte? TaskTypeId { get; set; }

        [Required(ErrorMessage = "Task Type is required")]
        [StringLength(100, ErrorMessage = "Task Type cannot exceed 100 characters")]
        public string TaskType { get; set; }

        [Required(ErrorMessage = "Account ID is required")]
        public short AccountId { get; set; }

        public string? AccountCode { get; set; }
    }
}
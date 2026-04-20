//using System.ComponentModel.DataAnnotations;
//namespace TMSWebAPI.Models
//{
//    public class MasterJobOrderTask : BaseModel
//    {
//        public byte WorkGroupId { get; set; }
//        public string WorkGroup { get; set; }
//        public byte TaskTypeId { get; set; }
//        public string TaskType { get; set; }
//        public short TaskId { get; set; }
//        public string Task { get; set; }
//        public byte EstimatedLabourHours { get; set; }
//    }
//}

using System.ComponentModel.DataAnnotations;
namespace TMSWebAPI.Models
{
    public class MasterJobOrderTask : BaseModel
    {
        [Required(ErrorMessage = "Please enter Work Group Id")]
        public byte WorkGroupId { get; set; }

        public string? WorkGroup { get; set; }

        [Required(ErrorMessage = "Please enter Task Type Id")]
        public byte TaskTypeId { get; set; }

        public string? TaskType { get; set; }

        [Required(ErrorMessage = "Please enter Task Id")]
        public short TaskId { get; set; }

        [Required(ErrorMessage = "Please enter Task")]
        [StringLength(200, ErrorMessage = "Task must be minimum 2 and maximum 200 character long", MinimumLength = 2)]
        public string Task { get; set; }
        //public string Active { get; set; }

        [Required(ErrorMessage = "Please enter Estimated Labour Hours")]
        [Range(1, 255, ErrorMessage = "Estimated Labour Hours must be between 1 and 255")]
        public byte EstimatedLabourHours { get; set; }
    }
}

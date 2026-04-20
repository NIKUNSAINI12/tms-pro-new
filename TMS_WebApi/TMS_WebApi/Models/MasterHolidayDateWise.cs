//namespace TMSWebAPI.Models
//{
//    public class MasterHolidayDateWise : Base
//    {
//        public short HolidayId { get; set; }
//        public DateTime HolidayDate { get; set; }
//        public string HolidayName { get; set; }
//    }
//}

using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class MasterHolidayDateWise : Base
    {
        [Required(ErrorMessage = "Please enter Holiday Id")]
        public short HolidayId { get; set; }

        [Required(ErrorMessage = "Please enter Holiday Date")]
        public DateTime HolidayDate { get; set; }

        [Required(ErrorMessage = "Please enter Holiday Name")]
        [StringLength(50, ErrorMessage = "Holiday Name must be minimum 2 and maximum 50 character long", MinimumLength = 2)]
        public string HolidayName { get; set; }
    }
}
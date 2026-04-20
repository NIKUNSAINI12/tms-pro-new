
using System.ComponentModel.DataAnnotations;
namespace TMSWebAPI.Models
{
    public class MasterHolidayDayWise : BaseModel
    {
        
        public MasterGenerals[] DayOfHoliday { get; set; }
    }
}

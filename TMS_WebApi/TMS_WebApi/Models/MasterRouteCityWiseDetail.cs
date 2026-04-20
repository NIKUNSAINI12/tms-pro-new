//namespace TMSWebAPI.Models
//{
//    public class MasterRouteCityWiseDetail
//    {
//    }
//}


//  
// Type: CodeLock.Models.MasterRouteCityWiseDetail
//  
//  
//  

using System;
using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class MasterRouteCityWiseDetail
    {
        public short RouteId { get; set; }

        public int CityId { get; set; }

        [Display(Name = "Dist (In Km)")]
        public Decimal Distance { get; set; }

        [Display(Name = "Transition Time(Hours)")]
        public byte TransitTimeHour { get; set; }

        [Display(Name = "Transition Time(Min)")]
        public byte TransitTimeMin { get; set; }

        [Display(Name = "Stoppage Time(Hours)")]
        public byte StoppageTimeHour { get; set; }

        [Display(Name = "Stoppage Time(Min)")]
        public byte StoppageTimeMin { get; set; }

        [Display(Name = "City")]
        public string CityName { get; set; }

        public byte RouteIndex { get; set; }
    }
}

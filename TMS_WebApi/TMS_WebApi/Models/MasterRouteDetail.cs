using System.ComponentModel.DataAnnotations;


namespace TMSWebAPI.Models
{
    public class MasterRouteDetail
    {
        public short RouteId { get; set; }

        public short LocationId { get; set; }

        
        public Decimal Distance { get; set; }

       
        public byte TransitTimeHour { get; set; }

        
        public byte TransitTimeMin { get; set; }

        
        public byte StoppageTimeHour { get; set; }

       
        public byte StoppageTimeMin { get; set; }

        public string LocationCode { get; set; }

        public byte RouteIndex { get; set; }
    }

}





//namespace TMSWebAPI.Models
//{
//    public class MasterRouteDetail
//    {
//        public short RouteId { get; set; }

//        public short LocationId { get; set; }

//        public decimal Distance { get; set; }

//        public byte TransitTimeHour { get; set; }

//        public byte TransitTimeMin { get; set; }

//        public byte StoppageTimeHour { get; set; }

//        public byte StoppageTimeMin { get; set; }

//        public string LocationCode { get; set; }

//        public byte RouteIndex { get; set; }
//    }
//}

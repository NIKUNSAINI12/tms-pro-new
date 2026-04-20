using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class MasterRoute : BaseModel
    {

        public MasterRoute()
        {
            this.RouteDetailList = new List<MasterRouteDetail>();
        }

        public short RouteId { get; set; }

        [Required(ErrorMessage = "Route Name cannot be blank")]
        public string RouteName { get; set; }

        [Required(ErrorMessage = "Please select Route Mode")]
        public byte TransportModeId { get; set; }

        [Required(ErrorMessage = "Please select Route Category")]
        public byte RouteCategoryIsLongHaul { get; set; }

        public DateTime DepartureTime { get; set; }

        //[Required(ErrorMessage = "Please select Controlling Location")]
        public string? LocationCode { get; set; }

        public short ControlLocationId { get; set; }

        public short? Dist { get; set; }

        public string Transit { get; set; }

        public short? NumberOfRows { get; set; }

        public string? TransportMode { get; set; }

        public string? Category { get; set; }

        public short? OriginLocationId { get; set; }

        public short? DestinationLocationId { get; set; }

        public bool IsUseRouteContractAmount { get; set; }

        //[Range(1.0, 9999999999.0, ErrorMessage = "Please enter From Amount must be greater then 0")]
        //[Required(ErrorMessage = "Please enter From Amount")]
        public decimal? FromAmount { get; set; }

        //[Range(1.0, 9999999999.0, ErrorMessage = "Please enter To Amount must be greater then 0")]
        //[Required(ErrorMessage = "Please enter To Amount")]
        public decimal? ToAmount { get; set; }

        public List<MasterRouteDetail> RouteDetailList { get; set; }
    }
}









//namespace TMSWebAPI.Models
//{
//    public class MasterRoute : BaseModel
//    {
//        public MasterRoute()
//        {
//            this.RouteDetailList = new List<MasterRouteDetail>();
//        }

//        public short RouteId { get; set; }

//        public string RouteName { get; set; }

//        public byte TransportModeId { get; set; }

//        public byte RouteCategoryIsLongHaul { get; set; }

//        public DateTime DepartureTime { get; set; }

//        public string LocationCode { get; set; }

//        public short ControlLocationId { get; set; }

//        public short Dist { get; set; }

//        public string Transit { get; set; }

//        public short NumberOfRows { get; set; }

//        public string TransportMode { get; set; }

//        public string Category { get; set; }

//        public short OriginLocationId { get; set; }

//        public short DestinationLocationId { get; set; }

//        public bool IsUseRouteContractAmount { get; set; }

//        public decimal FromAmount { get; set; }

//        public decimal ToAmount { get; set; }

//        public List<MasterRouteDetail> RouteDetailList { get; set; }
//    }
//}

using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    public class MasterFlight : BaseModel
    {
        public short FlightId { get; set; }

        [Required(ErrorMessage = "Please enter Flight No")]
        [StringLength(25, ErrorMessage = "Flight No must be minimum 2 and maximum 25 character long", MinimumLength = 2)]
        public string FlightNo { get; set; }

        [Required(ErrorMessage = "Please select Airline")]
        public byte AirlineId { get; set; }

        public string Airline { get; set; }

        public bool IsNRoute { get; set; }

        public byte FromAirportId { get; set; }

        [Required(ErrorMessage = "Please enter From Airport")]
        public string FromAirport { get; set; }

        public byte ToAirportId { get; set; }

        [Required(ErrorMessage = "Please enter To Airport")]
        public string ToAirport { get; set; }

        public MasterGeneral[] Day { get; set; }

        public List<FlightDetail> Details { get; set; }
    }
}




//using Microsoft.AspNetCore.Mvc;
//using System.Collections.Generic;

//namespace TMSWebAPI.Models
//{
//    public class MasterFlight : BaseModel
//    {
//        public short FlightId { get; set; }

//        public string FlightNo { get; set; }

//        public byte AirlineId { get; set; }

//        public string Airline { get; set; }

//        public bool IsNRoute { get; set; }

//        public byte FromAirportId { get; set; }

//        public string FromAirport { get; set; }

//        public byte ToAirportId { get; set; }

//        public string ToAirport { get; set; }

//        public MasterGeneral[] Day { get; set; }

//        public List<FlightDetail> Details { get; set; }
//    }
//}

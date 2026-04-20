using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
    //public class RateInquiry
    //{

        public class RateInquiry : BaseModel
        {

            public short CustomerId { get; set; }

            public string CustomerName { get; set; }

            public string CustomerCode { get; set; }

         
            public byte MatrixType { get; set; }

            public short FromLocationId { get; set; }

         
            public string FromLocation { get; set; }

            public short ToLocationId { get; set; }

            public string ToLocation { get; set; }

            public string Rate { get; set; }

            public string Paybas { get; set; }
        }


    }


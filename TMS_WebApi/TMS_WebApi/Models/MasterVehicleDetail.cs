using System.ComponentModel.DataAnnotations;

namespace TMSWebAPI.Models
{
   
        public class MasterVehicleDetail : BaseModel
        {
            public MasterVehicleDetail()
            {
                this.VehicleId = (short)0;
            }

            public short VehicleId { get; set; }

            
            public Decimal NoOfDrivers { get; set; }


            
            public bool IsGpsEnabled { get; set; }

            
            public string GpsDeviceId { get; set; }

           
            public string VehicleBroker { get; set; }

            
            public Decimal NoOfTyres { get; set; }

            
            public string RcBookNo { get; set; }

            public string RegistrationNo { get; set; }

           
            public DateTime RegistrationDate { get; set; }

          
            public string InsuranceNo { get; set; }

            
            public DateTime InsuranceIssueDate { get; set; }

            
            public DateTime InsuranceExpiryDate { get; set; }

            public string FitnessCertificateNo { get; set; }

           
            public DateTime FitnessCertificateIssueDate { get; set; }

           
            public string NationalPermitNo { get; set; }

           
            public DateTime NationalPermitIssueDate { get; set; }

            public DateTime NationalPermitExpiryDate { get; set; }

           
            public DateTime AttachingDate { get; set; }

            
            public string ChasisNo { get; set; }

          
            public string EngineNo { get; set; }

            public string RtoName { get; set; }

            
            public string PollutionCertificateNo { get; set; }

            
            public DateTime PollutionCertificateIssueDate { get; set; }

            
            public DateTime PollutionCertificateExpiryDate { get; set; }

            
            public string RoadTaxNo { get; set; }

            
            public DateTime RoadTaxIssueDate { get; set; }

            
            public DateTime RoadTaxExpiryDate { get; set; }

            
            public string AuthorisationNo { get; set; }

           
            public DateTime AuthorisationIssueDate { get; set; }

            
            public DateTime AuthorisationExpiryDate { get; set; }

            
            public string LocalPermitNo { get; set; }

            
            public DateTime LocalPermitIssueDate { get; set; }

            
            public DateTime LocalPermitExpiryDate { get; set; }

            public DateTime FitnessCertificateExpiryDate { get; set; }

            
            public Decimal VehicleMileage { get; set; }
        }
    
}

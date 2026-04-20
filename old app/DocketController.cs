using BarcodeLib;
using CodeLock.Areas.FMS.Repository;
using CodeLock.Areas.Master.Repository;
using CodeLock.Areas.Operation.Repository;
using CodeLock.Models;
using DocumentFormat.OpenXml.Drawing.Diagrams;
using DocumentFormat.OpenXml.Office2013.Excel;
using DocumentFormat.OpenXml.Vml;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNet.SignalR;
using Microsoft.AspNet.SignalR.Hosting;
using Newtonsoft.Json;
using OfficeOpenXml.Drawing.Slicer.Style;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Database;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
//using System.Web.Mvc;
using System.Web.Services;
using System.Xml;
//using System.Web.Mvc;
using ITrackingRepository = CodeLock.Areas.Operation.Repository.ITrackingRepository;

namespace CodeLock.Areas.Operation.Api
{
    [RoutePrefix("api/Docket")]
    public class DocketController : ApiController
    {
        private readonly IDocketRepository docketRepository;
        private readonly ITrackingRepository trackingRepository;
        private readonly ITripsheetRepository tripsheetRepository;
        private readonly ICustomerRepository customerRepository;
        private readonly IVehicleRepository vehicleRepository;
        private readonly IPincodeRepository pincodeRepository;
        private readonly ILocationRepository locationRepository;
        private readonly ICityRepository cityRepository;
        private readonly IGeneralRepository generalRepository;
        private readonly IDcrRepository dcrRepository;
        private readonly IDelhiveryService delhiveryService;
        private readonly ISmartRAPIRepsitory smartRAPIRepsitory;
        private readonly IRulesRepository rulesRepository;
        public DocketController(IDocketRepository _docketRepository, ITrackingRepository _trackingRepository,
            ITripsheetRepository _tripsheetRepository, ICustomerRepository _customerRepository, 
            IVehicleRepository _vehicleRepository, IPincodeRepository _pincodeRepository, ILocationRepository _locationRepository,
            CityRepository _cityRepository, IGeneralRepository _generalRepository, IDcrRepository _dcrRepository, 
            IDelhiveryService _delhiveryService, ISmartRAPIRepsitory _smartRAPIRepsitory, IRulesRepository _rulesRepository)
        {
            docketRepository = _docketRepository;
            trackingRepository = _trackingRepository;
            tripsheetRepository = _tripsheetRepository;
            customerRepository=_customerRepository;
            this.vehicleRepository=_vehicleRepository;
            this.pincodeRepository=_pincodeRepository;
            this.locationRepository = _locationRepository;
            this.cityRepository = _cityRepository;
            this.generalRepository = _generalRepository;
            this.dcrRepository= _dcrRepository;
            this.delhiveryService = _delhiveryService;
            this.smartRAPIRepsitory = _smartRAPIRepsitory;
            this.rulesRepository = _rulesRepository;
        }


        [Route(nameof(CheckLatestFile))]
        [HttpGet]
        public ArrayList CheckLatestFile()
        {

            ArrayList fileList = new ArrayList();
            string ftpServerUri = "ftp://103.205.64.110";
            string ftpUsername = "pollution";
            string ftpPassword = "emp@#2024";

            //string ftpServerUri = "ftp://mgorder.abfrl.com";
            //string ftpUsername = "1313551";
            //string ftpPassword = "pass@123";


            // Create the FTP request
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpServerUri);
            request.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
            request.Credentials = new NetworkCredential(ftpUsername, ftpPassword);

            // Get the response
            FtpWebResponse response = (FtpWebResponse)request.GetResponse();
            Stream responseStream = response.GetResponseStream();
            StreamReader reader = new StreamReader(responseStream);

            // Parse the directory listing to find the latest file
            string latestFileName = null;
            DateTime latestFileDate = DateTime.MinValue;
            string line = reader.ReadLine();
            while (!string.IsNullOrEmpty(line))
            {
                string[] tokens = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                string fileName = tokens[tokens.Length - 1];
                tokens[1] = tokens[1].Replace("PM", " PM");
                tokens[1] = tokens[1].Replace("AM", " AM");
                string[] dates = tokens[0].Split('-');

                //                string dt = dates[0]+"/"+dates[1]+"/20"+dates[2];
                string dt = "20"+dates[2]+"/"+ dates[0]+"/"+dates[1];

                //DateTime fileDate = DateTime.Parse(dt + " " + tokens[1]);
                DateTime fileDate = DateTime.Parse(dt);
                DateTime currentDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);

                if (fileDate  == currentDate && !fileName.EndsWith(".") && !fileName.EndsWith(".."))
                {
                    fileList.Add(fileName);
                }

                line = reader.ReadLine();
            }

            if (string.IsNullOrEmpty(latestFileName))
            {
                latestFileName = "";
            }

            return fileList;
        }


        [Route(nameof(DelhiveryGetManifestAPI))]
        [HttpGet]
        public HttpResponseMessage DelhiveryGetManifestAPI(string Job_Id)
        {
            HttpResponseMessage response = null;
            DocketStatusApi docketStatusApiResponse = new DocketStatusApi();
            string json = string.Empty;

            try
            {
                Task<DelhiveryGetManifestModelResponse> taskManifest = Task.Run<DelhiveryGetManifestModelResponse>(async () => await this.delhiveryService.GetManifestAPI(Job_Id));
                DelhiveryGetManifestModelResponse modelResponseManifest = taskManifest.Result;
            }
            catch (Exception ex)
            {
                docketStatusApiResponse.IsSuccess = false;
                docketStatusApiResponse.Message=ex.Message;
            }


            json = JsonConvert.SerializeObject(docketStatusApiResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }





        [Route(nameof(SendSMS))]
        [HttpGet]
        public HttpResponseMessage SendSMS()
        {
            HttpResponseMessage response = null;
            DocketStatusApi docketStatusApiResponse = new DocketStatusApi();
            string json = string.Empty;

            try
            {
                Task<string> taskauthToken = Task.Run<string>(async () => await this.docketRepository.SendSMS(2));
                string authToken = taskauthToken.Result;
            }
            catch (Exception ex)
            {
                docketStatusApiResponse.IsSuccess = false;
                docketStatusApiResponse.Message=ex.Message;
            }


            json = JsonConvert.SerializeObject(docketStatusApiResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }


        [Route(nameof(DarclGetEwayBill))]
        [HttpGet]
        public HttpResponseMessage DarclGetEwayBill()
        {
            HttpResponseMessage response = null;
            DocketStatusApi docketStatusApiResponse = new DocketStatusApi();
            string json = string.Empty;

            try
            {
                Task<CJGetEwayBill> taskDistance = Task.Run<CJGetEwayBill>(async () => await this.docketRepository.DarclGetEwayBill("381835584207", "6","FCM",""));
                CJGetEwayBill objDistance = taskDistance.Result;
                docketStatusApiResponse.IsSuccess = true;
                docketStatusApiResponse.Message = objDistance.errorMsg;

            }
            catch (Exception ex)
            {
                docketStatusApiResponse.IsSuccess = false;
                docketStatusApiResponse.Message=ex.Message;
            }


            json = JsonConvert.SerializeObject(docketStatusApiResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }


        [Route(nameof(GetTaxProGetAuthDetail))]
        [HttpGet]
        public HttpResponseMessage GetTaxProGetAuthDetail()
        {
            HttpResponseMessage response = null;
            DocketStatusApi docketStatusApiResponse = new DocketStatusApi();
            string json = string.Empty;

            try
            {
                Task<string> taskauthToken = Task.Run<string>(async () => await this.docketRepository.GetTaxProGetAuthDetail());
                string authToken = taskauthToken.Result;
                docketStatusApiResponse.IsSuccess = true;
                docketStatusApiResponse.Message= authToken;

            }
            catch (Exception ex)
            {
                docketStatusApiResponse.IsSuccess = false;
                docketStatusApiResponse.Message=ex.Message;
            }


            json = JsonConvert.SerializeObject(docketStatusApiResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }


        [Route(nameof(DarclExtendValidity))]
        [HttpGet]
        public HttpResponseMessage DarclExtendValidity()
        {
            HttpResponseMessage response = null;
            DocketStatusApi docketStatusApiResponse = new DocketStatusApi();
            string json = string.Empty;

            try
            {

                IEnumerable<TaxProEwayExtendValidityRequest> req = this.docketRepository.GetEWayBillForExtensionList("1");

                foreach (var transporterRequest in req)
                {

                    Task<CJGetEwayBill> taskDistance = Task.Run<CJGetEwayBill>(async () => await this.docketRepository.DarclGetEwayBill(transporterRequest.ewbNo, "6", "FCM",""));
                    CJGetEwayBill objDistance = taskDistance.Result;

                }

            }
            catch (Exception ex)
            {
                docketStatusApiResponse.IsSuccess = false;
                docketStatusApiResponse.Message=ex.Message;
            }


            json = JsonConvert.SerializeObject(docketStatusApiResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [Route(nameof(ImportTripsheetForAdityaBirla))]
        [HttpGet]
        public HttpResponseMessage ImportTripsheetForAdityaBirla()
        {
            HttpResponseMessage response = null;
            DocketStatusApi docketStatusApiResponse = new DocketStatusApi();
            string json = string.Empty;

            try
            {

                List<TripsheetForAdityaBirla> tripsheetList = new List<TripsheetForAdityaBirla>();
                List<TripsheetForAdityaBirlaSummary> SummaryList = new List<TripsheetForAdityaBirlaSummary>();
                List<TripsheetForAdityaBirlaEWBN> EWBNList = new List<TripsheetForAdityaBirlaEWBN>();

                string fileName = "";
                String Username = System.Configuration.ConfigurationManager.AppSettings["FTPUsername"].ToString();// "1313551";
                String Password = System.Configuration.ConfigurationManager.AppSettings["FTPPassword"].ToString();// "pass@123";
                String ftpServerIP = System.Configuration.ConfigurationManager.AppSettings["FTPServerIP"].ToString();// "ftp://mgorder.abfrl.com";
                String filePath = "";// "D://MUJ_REGR_1560_2022_0001.pdfFTPServerIP

                ArrayList fileList = GetLatestFile(ftpServerIP, Username, Password);
                foreach (String file in fileList)
                {
                    fileName = file;
                    String ftpFilePath = fileName;

                    string path = HttpContext.Current.Server.MapPath("~/Storage/AdityaBirla)/");

                    if (System.IO.Directory.Exists(path)) { }
                    else
                    {
                        System.IO.Directory.CreateDirectory(path);
                    }
                    filePath = path + fileName;

                    WebClient request = new WebClient();
                    request.Credentials = new NetworkCredential(Username, Password);
                    byte[] fileData = request.DownloadData(
                    String.Format("{0}/{1}", ftpServerIP, ftpFilePath));
                    System.IO.File.WriteAllBytes(filePath, fileData);

                    if(!fileName.Contains("Summary") && !fileName.Contains("EWBN"))
                    {
                        List<TripsheetForAdityaBirla> obj1 = ReadTripsheet(filePath);

                        if (obj1 != null)
                        {
                            TripsheetForAdityaBirlaMain tripsheetForAdityaBirlaMain = new TripsheetForAdityaBirlaMain();
                            tripsheetForAdityaBirlaMain.TripsheetList = obj1;
                            docketStatusApiResponse = docketRepository.InsertTripsheetForAdityaBirla(tripsheetForAdityaBirlaMain);
                        }
                    }
                    else if (fileName.Contains("Summary"))
                    {
                        List<TripsheetForAdityaBirlaSummary> obj2 =  ReadTripsheetSummary(filePath);
                        if (obj2 != null)
                        {
                            TripsheetForAdityaBirlaMain tripsheetForAdityaBirlaMain = new TripsheetForAdityaBirlaMain();
                            tripsheetForAdityaBirlaMain.SummaryList = obj2;
                            docketStatusApiResponse = docketRepository.InsertTripsheetForAdityaBirlaSummary(tripsheetForAdityaBirlaMain);
                        }

                    }
                    else if (fileName.Contains("EWBN"))
                    {
                        List<TripsheetForAdityaBirlaEWBN> obj3 = ReadTripsheetEWBN(filePath);
                        if (obj3 != null)
                        {
                            TripsheetForAdityaBirlaMain tripsheetForAdityaBirlaMain = new TripsheetForAdityaBirlaMain();
                            tripsheetForAdityaBirlaMain.EWBNList = obj3;
                            docketStatusApiResponse = docketRepository.InsertTripsheetForAdityaBirlaEWBN(tripsheetForAdityaBirlaMain);
                        }
                    }

                }

                docketStatusApiResponse.IsSuccess = true;
                docketStatusApiResponse.Message="Get Eway bill successfully";
            }
            catch (Exception ex) {
                docketStatusApiResponse.IsSuccess = false;
                docketStatusApiResponse.Message=ex.Message;
            }

            json = JsonConvert.SerializeObject(docketStatusApiResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }
        private List<TripsheetForAdityaBirla> ReadTripsheet(string csvFilePath)
        {
            List<TripsheetForAdityaBirla> tripsheetList = new List<TripsheetForAdityaBirla>();
            try
            {
                using (var reader = new StreamReader(csvFilePath))
                {
                    int index = 0;

                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                       
                        if (index > 0)
                        {
                            line = line.Replace("\",", "~");
                            line = line.Replace("\"", "");

                            var values = line.Split('~');

                            if (values.Length>0)
                            {
                                TripsheetForAdityaBirla obj = new TripsheetForAdityaBirla();
                                obj.tripsheetdate = values[0];
                                obj.whseid = values[1];
                                obj.fromcity = values[2];
                                obj.tripsheetno = values[3];
                                obj.dcno = values[4];
                                obj.lrno = values[5];
                                obj.cartonno = values[6];
                                obj.noofpieces = values[7];
                                obj.custtype = values[8];
                                obj.shroomno = values[9];
                                obj.shroomname = values[10];
                                obj.shroomaddress1 = values[11];
                                obj.shroomaddress2 = values[12];
                                obj.shroomcity = values[13];
                                obj.shroompin = values[14];
                                obj.shroomphone = values[15];
                                obj.shroommail = values[16];
                                obj.transportername = values[17];
                                obj.transcode = values[18];
                                tripsheetList.Add(obj);
                            }

                        }
                        index = 1;
                    }
                }
            }
            catch (Exception ex)
            {
                return null;

            }
            return tripsheetList;
        }
        private List<TripsheetForAdityaBirlaSummary> ReadTripsheetSummary(string csvFilePath)
        {
            List<TripsheetForAdityaBirlaSummary> tripsheetList = new List<TripsheetForAdityaBirlaSummary>();
            bool bl;
            try
            {
                using (var reader = new StreamReader(csvFilePath))
                {
                    int index = 0;

                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                    //    var values = line.Split(',');
                     
                        if (index > 0)
                        {

                            line = line.Replace("\",", "~");
                            line = line.Replace("\"", "");

                            var values = line.Split('~');

                            if (values.Length>0)
                            {
                                TripsheetForAdityaBirlaSummary obj = new TripsheetForAdityaBirlaSummary();
                                obj.plantcode = values[0];
                                obj.tripsheetno = values[1];
                                obj.tripsheetdate = values[2];
                                obj.lrno = values[3];
                                obj.custcode = values[4];
                                obj.custname = values[5];
                               
                                decimal invoiceqty; 

                                bl = decimal.TryParse(values[6], out invoiceqty);
                                obj.invoiceqty = invoiceqty;

                                decimal noofboxes;

                                bl = decimal.TryParse(values[7], out noofboxes);
                                obj.noofboxes = noofboxes;

                                decimal weight;
                                bl = decimal.TryParse(values[8], out weight);
                                obj.weight = weight;

                                decimal invoicevalue;
                                bl = decimal.TryParse(values[9], out invoicevalue);
                                obj.invoicevalue = invoicevalue;
                                obj.cityname = values[10];
                                tripsheetList.Add(obj);
                            }

                        }
                        index = 1;
                    }
                }
            }
            catch (Exception ex)
            {
                return null;

            }
            return tripsheetList;
        }
        private List<TripsheetForAdityaBirlaEWBN> ReadTripsheetEWBN(string csvFilePath)
        {
            List<TripsheetForAdityaBirlaEWBN> tripsheetList = new List<TripsheetForAdityaBirlaEWBN>();
            bool bl;
            try
            {
                using (var reader = new StreamReader(csvFilePath))
                {
                    int index = 0;

                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        //var values = line.Split(',');

                        if (index > 0)
                        {

                            line = line.Replace("\",", "~");
                            line = line.Replace("\"", "");

                            var values = line.Split('~');

                            if (values.Length>0)
                            {
                                TripsheetForAdityaBirlaEWBN obj = new TripsheetForAdityaBirlaEWBN();
                                obj.docno = values[0];
                                obj.invoiceno = values[1];
                                obj.lrno = values[2];
                                obj.tripsheetno = values[3];
                                obj.tripsheetdate = values[4];
                                obj.invoicedate = values[5];
                                obj.ewaybillno = values[6];

                                decimal invoicevalue;
                                bl = decimal.TryParse(values[7], out invoicevalue);
                                obj.invoicevalue = invoicevalue;

                                obj.plantcode = values[8];
                                obj.custcode = values[9];

                                tripsheetList.Add(obj);
                            }

                        }
                        index = 1;
                    }
                }
            }
            catch (Exception ex)
            {
                return null;

            }
            return tripsheetList;
        }

        private ArrayList GetLatestFile(string ftpServerUri, string ftpUsername, string ftpPassword)
        {

            ArrayList fileList = new ArrayList();


            // Create the FTP request
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(ftpServerUri);
            request.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
            request.Credentials = new NetworkCredential(ftpUsername, ftpPassword);

            // Get the response
            FtpWebResponse response = (FtpWebResponse)request.GetResponse();
            Stream responseStream = response.GetResponseStream();
            StreamReader reader = new StreamReader(responseStream);

            // Parse the directory listing to find the latest file
            string latestFileName = null;
            DateTime latestFileDate = DateTime.MinValue;
            string line = reader.ReadLine();
            while (!string.IsNullOrEmpty(line))
            {
                string[] tokens = line.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                string fileName = tokens[tokens.Length - 1];
                tokens[1] = tokens[1].Replace("PM", " PM");
                tokens[1] = tokens[1].Replace("AM", " AM");
                string[] dates = tokens[0].Split('-');

                //                string dt = dates[0]+"/"+dates[1]+"/20"+dates[2];
                string dt = "20"+dates[2]+"/"+ dates[0]+"/"+dates[1];

                //DateTime fileDate = DateTime.Parse(dt + " " + tokens[1]);
                DateTime fileDate = DateTime.Parse(dt);
                DateTime currentDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day);

                if (fileDate  == currentDate && !fileName.EndsWith(".") && !fileName.EndsWith(".."))
                {
                    fileList.Add(fileName);
                }

                line = reader.ReadLine();
            }

            if (string.IsNullOrEmpty(latestFileName))
            {
                latestFileName = "";
            }

            return fileList;
        }

        [Route(nameof(TaxProExtendValidity))]
        [HttpGet]
        public HttpResponseMessage TaxProExtendValidity()
        {
            HttpResponseMessage response = null;
            DocketStatusApi docketStatusApiResponse = new DocketStatusApi();
            string json = string.Empty;

            try
            {

                 IEnumerable<TaxProEwayExtendValidityRequest> req = this.docketRepository.GetEWayBillForExtensionList("1");


                Task<string> taskauthToken = Task.Run<string>(async () => await this.docketRepository.GetTaxProGetAuthDetail());
                string authToken = taskauthToken.Result;

                foreach (var transporterRequest in req )
                {

                    Task<TaxProGetEwayApiResponse> taskDistance = Task.Run<TaxProGetEwayApiResponse>(async () => await this.docketRepository.ValidateTaxProEwayBillAuthToken(transporterRequest.ewbNo, authToken));
                    TaxProGetEwayApiResponse objDistance = taskDistance.Result;

                    if (objDistance != null)
                    {

                        if (string.IsNullOrEmpty(transporterRequest.vehicleNo))
                        {
                            transporterRequest.vehicleNo ="";
                        }

                        if(transporterRequest.vehicleNo == "")
                        {
                            transporterRequest.vehicleNo = objDistance.vehicleNo;
                            transporterRequest.fromPincode = objDistance.fromPincode;
                            transporterRequest.fromPlace = objDistance.fromPlace;
                            transporterRequest.fromState = objDistance.fromStateCode;
                            transporterRequest.remainingDistance = objDistance.actualDist;
                        }


                        Task<TaxProEwayExtendValidityApiResponse> task = Task.Run<TaxProEwayExtendValidityApiResponse>(async () => await this.docketRepository.TaxProExtendValidity(transporterRequest));
                        TaxProEwayExtendValidityApiResponse objTask = task.Result;

                        if (objTask != null)
                        {
                            try
                            {
                                if(objTask.IsSuccess == false)
                                {
                                    if (objTask.errorMsg.Contains("distance") && objTask.errorMsg.Contains("fromPinCode")
                                        && objTask.errorMsg.Contains("toPinCode"))
                                    {
                                        DataSet ds = jsonToDataSet(objTask.errorMsg);

                                        if(ds != null)
                                        {
                                            if(ds.Tables.Count > 0)
                                            {
                                                int distance; 
                                       
                                                bool fl = int.TryParse(ds.Tables[0].Rows[0]["distance"].ToString(), out distance);

                                                if (objDistance.actualDist < distance)
                                                {
                                                    objTask.errorMsg = objTask.errorMsg + "Pin code issue, actual Dist :" + objDistance.actualDist.ToString()+ " km & pin code : "+distance.ToString()+" km" ;
                                                }
                                                else if (objDistance.actualDist >= distance)
                                                {
                                                    transporterRequest.remainingDistance = distance;

                                                    Task<TaxProEwayExtendValidityApiResponse> task1 = Task.Run<TaxProEwayExtendValidityApiResponse>(async () => await this.docketRepository.DarclExtendValidity(transporterRequest));
                                                    objTask = task1.Result;
                                                }
                                            }
                                        }
                                    }
                                }

                                Response resIns = this.docketRepository.InsertEWayBillForExtension(objTask);
                                docketStatusApiResponse.IsSuccess = true;
                                docketStatusApiResponse.Message="Extend validity successfully";
                            }
                            catch (Exception ex)
                            {
                                docketStatusApiResponse.IsSuccess = false;
                                docketStatusApiResponse.Message="Error in extension validity";
                            }
                        }
                        else
                        {
                            docketStatusApiResponse.IsSuccess = false;
                            docketStatusApiResponse.Message="Error in extension validity";
                        }

                    }


                }

            }
            catch(Exception ex) {
                docketStatusApiResponse.IsSuccess = false;
                docketStatusApiResponse.Message=ex.Message;
            }


            json = JsonConvert.SerializeObject(docketStatusApiResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }
     
        private DataSet jsonToDataSet(string jsonString)
        {
            try
            {
                XmlDocument xd = new XmlDocument();
                jsonString = "{ \"rootNode\": {" + jsonString.Trim().TrimStart('{').TrimEnd('}') + "} }";
                xd = (XmlDocument)JsonConvert.DeserializeXmlNode(jsonString);
                DataSet ds = new DataSet();
                ds.ReadXml(new XmlNodeReader(xd));
                return ds;
            }
            catch (Exception ex)
            {
                throw new ArgumentException(ex.Message);
            }
        }

        [Route(nameof(TaxProGetEwayBill))]
        [HttpGet]
        public HttpResponseMessage TaxProGetEwayBill([FromUri] string date, [FromUri] string statecode, [FromUri] string gstIn)
        {
            HttpResponseMessage response = null;
            DocketStatusApi docketStatusApiResponse = new DocketStatusApi();
            string json = string.Empty;

                TaxProGetEwayForTransporterByStateRequest transporterRequest = new TaxProGetEwayForTransporterByStateRequest();
                transporterRequest.date = date;// "20230812";
                transporterRequest.statecode = statecode;// "34";
                transporterRequest.gstIn = gstIn;// "34AACCC1596Q002";
                List<TaxProGetEwayDetailsForTransporterByStateApiResponse> obj = new List<TaxProGetEwayDetailsForTransporterByStateApiResponse>();
                Task<IEnumerable<TaxProGetEwayForTransporterByStateApiResponse>> task = Task.Run<IEnumerable<TaxProGetEwayForTransporterByStateApiResponse>>(async () => await this.docketRepository.GetEwayBillsForTransporterByState(transporterRequest));
                IEnumerable<TaxProGetEwayForTransporterByStateApiResponse> objTask = task.Result;

            docketStatusApiResponse.IsSuccess = true;
            docketStatusApiResponse.Message="Get Eway bill successfully";

            json = JsonConvert.SerializeObject(docketStatusApiResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }


        [BasicAuthentication]
        [Route(nameof(OrderUpload))]
        [HttpPost]
        public HttpResponseMessage OrderUpload([FromBody] ApiDocketRequest apiDocketRequest)
        {
            string username = Thread.CurrentPrincipal.Identity.Name;
            apiDocketRequest.UserName = username;
            HttpResponseMessage response = null;
            ApiDocketResponse apiDocketResponse = new ApiDocketResponse();
            string json = string.Empty;
            apiDocketResponse = docketRepository.OrderUpload(apiDocketRequest);
            json = JsonConvert.SerializeObject(apiDocketResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [BasicAuthentication]
        [Route(nameof(GetDocketTracking))]
        [HttpGet]
        public HttpResponseMessage GetDocketTracking([FromUri] string docketNo)
        {
            HttpResponseMessage response = null;
            DocketStatusApi docketStatusApiResponse = new DocketStatusApi();
            string json = string.Empty;
            docketStatusApiResponse = trackingRepository.GetApiDocketStatus(docketNo);
         
            



                json = JsonConvert.SerializeObject(docketStatusApiResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [Route(nameof(GetDocketStatus))]
        [HttpGet]
        public HttpResponseMessage GetDocketStatus([FromUri] string docketNo)
        {
            HttpResponseMessage response = null;
            DocketStatusApi docketStatusApiResponse = new DocketStatusApi();
            string json = string.Empty;
            docketStatusApiResponse = trackingRepository.GetApiDocketStatus(docketNo);
            try
            {
                if (docketStatusApiResponse != null)
                {
                    try
                    {
                        if(docketStatusApiResponse.StatusTypeId =="3")
                        {
                            Task<ShipwayResponse> shipwayManifest = Task.Run<ShipwayResponse>(async () => await this.smartRAPIRepsitory.ShipwayOrderTracking(docketNo));
                            ShipwayResponse shipwayResponseManifest = shipwayManifest.Result;

                            if (shipwayResponseManifest != null)
                            {
                                if (shipwayResponseManifest.response != null)
                                {
                                    docketStatusApiResponse.DocketStatus  = shipwayResponseManifest.response.current_status;
                                    List<DocketStatusDetailApi> docketStatusDetailApis = new List<DocketStatusDetailApi>();
                                    int index = 0;
                                    foreach (var item in shipwayResponseManifest.response.scan)
                                    {
                                        DocketStatusDetailApi docketStatusDetailApi = new DocketStatusDetailApi();
                                        index = index + 1;
                                        docketStatusDetailApi.RowNumber = index;
                                        docketStatusDetailApi.StatusLocation =item.location;
                                        docketStatusDetailApi.Status = item.status_detail;
                                        docketStatusDetailApi.StatusDateTime = item.time.ToString();
                                        docketStatusDetailApis.Add(docketStatusDetailApi);
                                    }
                                    docketStatusApiResponse.DocketStatusDetailApiList = docketStatusDetailApis;
                                }
                            }

                        }

                    }
                    catch (Exception ex)
                    {

                    }

                    if (!string.IsNullOrEmpty(docketStatusApiResponse.lrnum))
                    {



                        //if (docketStatusApiResponse.IsSmartR)
                        //{
                        //    Task<SmartRTokenModelResponse> smartToken = Task.Run<SmartRTokenModelResponse>(async () => await this.smartRAPIRepsitory.LoginAPI());
                        //    SmartRTokenModelResponse smartResponseToken = smartToken.Result;
                        //    if (smartResponseToken != null)
                        //    {
                        //        if (smartResponseToken.success)
                        //        {
                        //            Task<TrackingAPIModelResponse> smartManifest = Task.Run<TrackingAPIModelResponse>(async () => await this.smartRAPIRepsitory.TrackManifestAPI(docketStatusApiResponse.lrnum.ToString(), smartResponseToken.data.access_token));
                        //            TrackingAPIModelResponse smartResponseManifest = smartManifest.Result;

                        //            if (smartResponseManifest!= null)
                        //            {
                        //                if(smartResponseManifest.success)
                        //                {
                        //                    foreach (var smartitem in smartResponseManifest.data)
                        //                    {
                        //                        docketStatusApiResponse.DocketStatus  = smartitem.currentStatusDescription;

                        //                        List<DocketStatusDetailApi> docketStatusDetailApis = new List<DocketStatusDetailApi>();
                        //                        int index = 0;
                        //                        foreach (var item in smartitem.shipmentStatus)
                        //                        {
                        //                            DocketStatusDetailApi docketStatusDetailApi = new DocketStatusDetailApi();
                        //                            index = index + 1;
                        //                            docketStatusDetailApi.RowNumber = index;
                        //                            docketStatusDetailApi.StatusLocation =item.city;
                        //                            docketStatusDetailApi.Status = item.statusDescription;
                        //                            docketStatusDetailApi.StatusDateTime = item.eventDate.ToString();
                        //                            docketStatusDetailApis.Add(docketStatusDetailApi);
                        //                        }
                        //                        docketStatusApiResponse.DocketStatusDetailApiList = docketStatusDetailApis;
                        //                    }
                        //                }
                        //            }
                        //        }

                        //    }

                        //}
                        //else
                        //{
                        //    Task<DelhiveryModelResponse> trackToken = Task.Run<DelhiveryModelResponse>(async () => await this.delhiveryService.LoginAPI());
                        //    DelhiveryModelResponse modelResponseToken = trackToken.Result;
                        //    if (modelResponseToken != null)
                        //    {
                        //        if (modelResponseToken.IsSuccessfull)
                        //        {
                        //            Task<DelhiveryTrackModelResponse> trackManifest = Task.Run<DelhiveryTrackModelResponse>(async () => await this.delhiveryService.TrackManifestAPI(docketStatusApiResponse.lrnum, modelResponseToken.jwt));
                        //            DelhiveryTrackModelResponse modelResponseManifest = trackManifest.Result;

                        //            if (modelResponseManifest!= null)
                        //            {
                        //                docketStatusApiResponse.DocketStatus  = modelResponseManifest.data.status;

                        //                List<DocketStatusDetailApi> docketStatusDetailApis = new List<DocketStatusDetailApi>();
                        //                int index = 0;
                        //                foreach (var item in modelResponseManifest.data.wbns)
                        //                {
                        //                    DocketStatusDetailApi docketStatusDetailApi = new DocketStatusDetailApi();
                        //                    index = index + 1;
                        //                    docketStatusDetailApi.RowNumber = index;
                        //                    docketStatusDetailApi.StatusLocation =item.location;
                        //                    docketStatusDetailApi.Status = item.status;
                        //                    docketStatusDetailApi.StatusDateTime = item.timestamp.ToString();
                        //                    docketStatusDetailApis.Add(docketStatusDetailApi);
                        //                }
                        //                docketStatusApiResponse.DocketStatusDetailApiList = docketStatusDetailApis;
                        //            }
                        //        }

                        //    }
                        //}
                    }

                    if (this.rulesRepository.GetModuleRuleByIdAndRuleId(1, 503) == "Y")
                    {

                        string order = docketNo.Replace(".", "");
                        string token = System.Configuration.ConfigurationManager.AppSettings["Gati_CustCode"].ToString(); // "637FEBD29A825C8E";
                        try
                        {
                            Task<GatiRoot> gatiManifest = Task.Run<GatiRoot>(async () => await this.trackingRepository.GetDocketTrackingAsync(order, token));
                            GatiRoot gatiResponseManifest = gatiManifest.Result;

                            if (gatiResponseManifest != null)
                            {
                                if (gatiResponseManifest.success && gatiResponseManifest.Gatiresponse != null)
                                {
                                    docketStatusApiResponse.DocketStatus = gatiResponseManifest.Gatiresponse.dktinfo[0].DOCKET_STATUS;

                                    if (gatiResponseManifest.Gatiresponse.dktinfo[0].POD != null)
                                        docketStatusApiResponse.PodUrl = gatiResponseManifest.Gatiresponse.dktinfo[0].POD;

                                    List<DocketStatusDetailApi> docketStatusDetailApis = new List<DocketStatusDetailApi>();
                                    int index = 0;

                                    if (gatiResponseManifest.Gatiresponse.dktinfo[0].TRANSIT_DTLS != null)
                                    {
                                        foreach (var item in gatiResponseManifest.Gatiresponse.dktinfo[0].TRANSIT_DTLS)
                                        {
                                            DocketStatusDetailApi docketStatusDetailApi = new DocketStatusDetailApi();
                                            index = index + 1;
                                            docketStatusDetailApi.RowNumber = index;
                                            docketStatusDetailApi.StatusLocation = item.INTRANSIT_LOCATION;
                                            docketStatusDetailApi.Status = item.INTRANSIT_STATUS;
                                            docketStatusDetailApi.StatusDateTime = item.INTRANSIT_DATE.ToString() + " " + item.INTRANSIT_TIME.ToString();
                                            docketStatusDetailApis.Add(docketStatusDetailApi);
                                        }
                                        docketStatusApiResponse.DocketStatusDetailApiList = docketStatusDetailApis;
                                    }
                                }
                                else
                                {

                                }
                            }
                        }
                        catch (Exception ex)
                        {

                        }


                    }

                }

            }
            catch (Exception ex)
            {

            }

            json = JsonConvert.SerializeObject(docketStatusApiResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [Route(nameof(Login))]
        [HttpPost]
        public HttpResponseMessage Login([FromBody] ApiLoginRequest apiRequest)
        {

            HttpResponseMessage response = null;
            MasterUserDetail apiDocketResponse = new MasterUserDetail();

            bool flag = true;
            string json = string.Empty;
            string clientid = string.Empty;
            string clientsecret = string.Empty;
            IEnumerable<string> client_id;
            IEnumerable<string> client_secret;

            HttpRequestMessage request = Request;

            if (request.Headers.TryGetValues("client-id", out client_id))
            {
                clientid = client_id.FirstOrDefault();
            }
            if (request.Headers.TryGetValues("client-secret", out client_secret))
            {
                clientsecret = client_secret.FirstOrDefault();
            }

            if (string.IsNullOrEmpty(clientid))
            {
                apiDocketResponse.IsSuccess = false;
                apiDocketResponse.Message ="Client id can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(clientsecret))
            {
                apiDocketResponse.IsSuccess = false;
                apiDocketResponse.Message ="Client Secret can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(apiRequest.UserName))
            {
                apiDocketResponse.IsSuccess = false;
                apiDocketResponse.Message ="User Name can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(apiRequest.Password))
            {
                apiDocketResponse.IsSuccess = false;
                apiDocketResponse.Message ="Password can not be blank";
                flag = false;
            }

            if (flag == true)
            {
                UserRepository userRepository = new UserRepository();
                if (!userRepository.ValidateUserNew(clientid, clientsecret))
                {
                    apiDocketResponse.IsSuccess = false;
                    apiDocketResponse.Message ="Invalid Client id/secret";
                    flag = false;
                }
                else
                {
                    ApiLoginResultResponse resultResponse = userRepository.GetApiForLogin(apiRequest);
                    apiDocketResponse.UserId = resultResponse.Data.UserId;
                    apiDocketResponse.UserName = resultResponse.Data.UserName;
                    apiDocketResponse.CompanyName = resultResponse.Data.CompanyName;
                    apiDocketResponse.LocationId = resultResponse.Data.LocationId;
                    apiDocketResponse.CompanyId = resultResponse.Data.DefaultCompanyId;
                    apiDocketResponse.IsSuccess = resultResponse.Flag;
                    apiDocketResponse.Message =resultResponse.FlagMessage;
                    flag = false;
                }
            }


            json = JsonConvert.SerializeObject(apiDocketResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [Route(nameof(LoginNewKendrak))]
        [HttpPost]
        public HttpResponseMessage LoginNewKendrak([FromBody] ApiLoginRequest apiRequest)
        {

            HttpResponseMessage response = null;
            MasterUserDetail apiDocketResponse = new MasterUserDetail();

            bool flag = true;
            string json = string.Empty;
            string clientid = string.Empty;
            string clientsecret = string.Empty;
            IEnumerable<string> client_id;
            IEnumerable<string> client_secret;

            HttpRequestMessage request = Request;

            if (request.Headers.TryGetValues("client-id", out client_id))
            {
                clientid = client_id.FirstOrDefault();
            }
            if (request.Headers.TryGetValues("client-secret", out client_secret))
            {
                clientsecret = client_secret.FirstOrDefault();
            }

            if (string.IsNullOrEmpty(clientid))
            {
                apiDocketResponse.IsSuccess = false;
                apiDocketResponse.Message ="Client id can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(clientsecret))
            {
                apiDocketResponse.IsSuccess = false;
                apiDocketResponse.Message ="Client Secret can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(apiRequest.UserName))
            {
                apiDocketResponse.IsSuccess = false;
                apiDocketResponse.Message ="User Name can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(apiRequest.Password))
            {
                apiDocketResponse.IsSuccess = false;
                apiDocketResponse.Message ="Password can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(apiRequest.LocationCode))
            {
                apiDocketResponse.IsSuccess = false;
                apiDocketResponse.Message ="User Id Type can not be blank";
                flag = false;
            }

            if (flag == true)
            {
                UserRepository userRepository = new UserRepository();
                if (!userRepository.ValidateUserNewKendrak(clientid, clientsecret, apiRequest.LocationCode))
                {
                    apiDocketResponse.IsSuccess = false;
                    apiDocketResponse.Message ="Invalid Client id/secret";
                    flag = false;
                }
                else
                {
                    ApiLoginResultResponse resultResponse = userRepository.GetApiForLoginNewKendrak(apiRequest);
                    apiDocketResponse.UserId = resultResponse.Data.UserId;
                    apiDocketResponse.UserName = resultResponse.Data.UserName;
                    apiDocketResponse.CompanyName = resultResponse.Data.CompanyName;
                    apiDocketResponse.LocationId = resultResponse.Data.LocationId;
                    apiDocketResponse.CompanyId = resultResponse.Data.DefaultCompanyId;
                    apiDocketResponse.menu = resultResponse.Data.menu;
                    apiDocketResponse.IsSuccess = resultResponse.Flag;
                    apiDocketResponse.Message =resultResponse.FlagMessage;
                    apiDocketResponse.LocationCode = resultResponse.Data.LocationCode;

                    flag = false;
                }
            }


            json = JsonConvert.SerializeObject(apiDocketResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }


        [Route(nameof(LoginNew))]
        [HttpPost]
        public HttpResponseMessage LoginNew([FromBody] ApiLoginRequest apiRequest)
        {

            HttpResponseMessage response = null;
            MasterUserDetail apiDocketResponse = new MasterUserDetail();

            bool flag = true;
            string json = string.Empty;
            string clientid = string.Empty;
            string clientsecret = string.Empty;
            IEnumerable<string> client_id;
            IEnumerable<string> client_secret;

            HttpRequestMessage request = Request;

            if (request.Headers.TryGetValues("client-id", out client_id))
            {
                clientid = client_id.FirstOrDefault();
            }
            if (request.Headers.TryGetValues("client-secret", out client_secret))
            {
                clientsecret = client_secret.FirstOrDefault();
            }

            if (string.IsNullOrEmpty(clientid))
            {
                apiDocketResponse.IsSuccess = false;
                apiDocketResponse.Message ="Client id can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(clientsecret))
            {
                apiDocketResponse.IsSuccess = false;
                apiDocketResponse.Message ="Client Secret can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(apiRequest.UserName))
            {
                apiDocketResponse.IsSuccess = false;
                apiDocketResponse.Message ="User Name can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(apiRequest.Password))
            {
                apiDocketResponse.IsSuccess = false;
                apiDocketResponse.Message ="Password can not be blank";
                flag = false;
            }

            if (flag == true)
            {
                UserRepository userRepository = new UserRepository();
                if (!userRepository.ValidateUserNew(clientid, clientsecret))
                {
                    apiDocketResponse.IsSuccess = false;
                    apiDocketResponse.Message ="Invalid Client id/secret";
                    flag = false;
                }
                else
                {
                    ApiLoginResultResponse resultResponse = userRepository.GetApiForLoginNew(apiRequest);
                    apiDocketResponse.UserId = resultResponse.Data.UserId;
                    apiDocketResponse.UserName = resultResponse.Data.UserName;
                    apiDocketResponse.CompanyName = resultResponse.Data.CompanyName;
                    apiDocketResponse.LocationId = resultResponse.Data.LocationId;
                    apiDocketResponse.CompanyId = resultResponse.Data.DefaultCompanyId;
                    apiDocketResponse.menu = resultResponse.Data.menu;
                    apiDocketResponse.IsSuccess = resultResponse.Flag;
                    apiDocketResponse.Message =resultResponse.FlagMessage;
                    apiDocketResponse.LocationCode = resultResponse.Data.LocationCode;
                    
                    flag = false;
                }
            }


            json = JsonConvert.SerializeObject(apiDocketResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }


        [Route(nameof(PopulateList))]
        [HttpPost]
        public HttpResponseMessage PopulateList([FromBody] ModelMainApi modelRequest)
        {
            HttpResponseMessage response = null;
            HttpRequestMessage request = Request;
            ModelMainApi modelResponse = new ModelMainApi();

            bool flag = true;
            string json = string.Empty;
            string clientid = string.Empty;
            string clientsecret = string.Empty;
            IEnumerable<string> client_id;
            IEnumerable<string> client_secret;

            if (request.Headers.TryGetValues("client-id", out client_id))
            {
                clientid = client_id.FirstOrDefault();
            }
            if (request.Headers.TryGetValues("client-secret", out client_secret))
            {
                clientsecret = client_secret.FirstOrDefault();
            }

            if (string.IsNullOrEmpty(clientid))
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message ="Client id can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(clientsecret))
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message ="Client Secret can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(modelRequest.UserId))
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message ="User Id can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(modelRequest.LocationId))
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message ="Location Id can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(modelRequest.CompanyId))
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message ="Company Id can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(modelRequest.DocumentType))
            {
                modelResponse.IsSuccess = false;
                modelResponse.Message ="Document Type can not be blank";
                flag = false;
            }

            if (flag == true)
            {
                UserRepository userRepository = new UserRepository();
                if (!userRepository.ValidateUserNew(clientid, clientsecret))
                {
                    modelResponse.IsSuccess = false;
                    modelResponse.Message ="Invalid Client id/secret";
                }
                else
                {
                    modelResponse = tripsheetRepository.PopulateList(modelRequest);
                    modelResponse.IsSuccess = true;
                    modelResponse.Message ="";
                }
            }

            json = JsonConvert.SerializeObject(modelResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [Route(nameof(QuickDocket))]
        [HttpPost]
        public HttpResponseMessage QuickDocket([FromBody] ModelMainApi modelRequest)
        {
            HttpResponseMessage response = null;
            HttpRequestMessage request = Request;
            ModelMainApi result = new ModelMainApi();
            bool flag = true;
            string json = string.Empty;
            string clientid = string.Empty;
            string clientsecret = string.Empty;
            IEnumerable<string> client_id;
            IEnumerable<string> client_secret;

            try
            {
                if (request.Headers.TryGetValues("client-id", out client_id))
                {
                    clientid = client_id.FirstOrDefault();
                }
                if (request.Headers.TryGetValues("client-secret", out client_secret))
                {
                    clientsecret = client_secret.FirstOrDefault();
                }

                if (string.IsNullOrEmpty(clientid))
                {
                    result.IsSuccess = false;
                    result.Message ="Client id can not be blank";
                    flag = false;
                }
                else if (string.IsNullOrEmpty(clientsecret))
                {
                    result.IsSuccess = false;
                    result.Message ="Client Secret can not be blank";
                    flag = false;
                }
                if (string.IsNullOrEmpty(modelRequest.PaybasId))
                {
                    result.IsSuccess = false;
                    result.Message ="Paybas can't be blank";
                    flag = false;
                }
                if (string.IsNullOrEmpty(modelRequest.TransportModeId))
                {
                    result.IsSuccess = false;
                    result.Message ="Transport Mode can't be blank";
                    flag = false;
                }
                if (string.IsNullOrEmpty(modelRequest.ServiceTypeId))
                {
                    result.IsSuccess = false;
                    result.Message ="Service Type can't be blank";
                    flag = false;
                }
                if (string.IsNullOrEmpty(modelRequest.CustomerId))
                {
                    result.IsSuccess = false;
                    result.Message ="Customer can't be blank";
                    flag = false;
                }
                if (string.IsNullOrEmpty(modelRequest.ConsignorId))
                {
                    result.IsSuccess = false;
                    result.Message ="Consignor can't be blank";
                    flag = false;
                }
                if (string.IsNullOrEmpty(modelRequest.ConsigneeId))
                {
                    result.IsSuccess = false;
                    result.Message ="Consignee can't be blank";
                    flag = false;
                }
                if (string.IsNullOrEmpty(modelRequest.FromLocationId))
                {
                    result.IsSuccess = false;
                    result.Message ="From Location can't be blank";
                    flag = false;
                }
                if (string.IsNullOrEmpty(modelRequest.ToLocationId))
                {
                    result.IsSuccess = false;
                    result.Message ="To Location can't be blank";
                    flag = false;
                }
                if(modelRequest.DocketType =="")
                {
                    MasterLocationApi masterLocation = this.dcrRepository.IsDocumentNoDcrDumptcoMobileExist(1, modelRequest.DocketNo, modelRequest.FromLocationId.ConvertToShort(), 1);
                
                    if(masterLocation != null)
                    {
                        if(!string.IsNullOrEmpty(masterLocation.rMessage))
                        {
                            result.IsSuccess = false;
                            result.Message = masterLocation.rMessage;
                            flag = false;
                        }
                    }
                }
                if (modelRequest.ToPincodeId=="")
                {
                    modelRequest.ToPincodeId= "0";
                }

                if (flag == true)
                {
                    result = tripsheetRepository.InsertQuickDocket(modelRequest);
                }
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.Message =ex.Message;
            }

            json = JsonConvert.SerializeObject(result);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }




        [Route(nameof(CreateTripsheetLog))]
        [HttpPost]
        public HttpResponseMessage CreateTripsheetLog([FromBody] ModelMainApi modelRequest)
        {
            HttpResponseMessage response = null;
            HttpRequestMessage request = Request;
            ModelMainApi result = new ModelMainApi();


            bool flag = true;
            string json = string.Empty;
            string clientid = string.Empty;
            string clientsecret = string.Empty;
            IEnumerable<string> client_id;
            IEnumerable<string> client_secret;
            string FileLoc = "";

            try
            {
                if (request.Headers.TryGetValues("client-id", out client_id))
                {
                    clientid = client_id.FirstOrDefault();
                }
                if (request.Headers.TryGetValues("client-secret", out client_secret))
                {
                    clientsecret = client_secret.FirstOrDefault();
                }

                if (string.IsNullOrEmpty(clientid))
                {
                    result.IsSuccess = false;
                    result.Message ="Client id can not be blank";
                    flag = false;
                }
                else if (string.IsNullOrEmpty(clientsecret))
                {
                    result.IsSuccess = false;
                    result.Message ="Client Secret can not be blank";
                    flag = false;
                }
                else if (string.IsNullOrEmpty(modelRequest.CompanyId))
                {
                    result.IsSuccess = false;
                    result.Message ="Company Id can not be blank";
                    flag = false;
                }
                else if (string.IsNullOrEmpty(modelRequest.LocationId))
                {
                    result.IsSuccess = false;
                    result.Message ="Location Id can not be blank";
                    flag = false;
                }

                if(modelRequest.DocumentType=="UpdateLog")
                {
                    if(modelRequest.IsStarted)
                    {

                        if (modelRequest.ImageData == null)
                        {
                            result.IsSuccess = false;
                            result.Message ="POD can not be blank";
                            flag = false;
                        }
                        else if (string.IsNullOrEmpty(modelRequest.PODFileName))
                        {
                            result.IsSuccess = false;
                            result.Message ="POD can not be blank";
                            flag = false;
                        }
                        FileLoc = string.Concat(ConfigHelper.LocalStoragePath, "TripsheetLog/");

                        if (System.IO.Directory.Exists(FileLoc)) { }
                        else
                        {
                            System.IO.Directory.CreateDirectory(FileLoc);
                        }

                        FileLoc = FileLoc + modelRequest.PODFileName;
                        File.WriteAllBytes(FileLoc, modelRequest.ImageData);
                    }
                }


                if (flag == true)
                {
                    result = tripsheetRepository.InsertLogApi(modelRequest);
                }
            }
            catch(Exception ex)
            {
                result.IsSuccess = false;
                result.Message =ex.Message;
            }

            json = JsonConvert.SerializeObject(result);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [Route(nameof(CreateTripsheet))]
        [HttpPost]
        public HttpResponseMessage CreateTripsheet([FromBody] TripsheetApi tripsheetRequest)
        {
            HttpResponseMessage response = null;
            HttpRequestMessage request = Request;
            DocketListByTripsheetApi tripsheetResponse = new DocketListByTripsheetApi();

            bool flag = true;
            string json = string.Empty;
            string clientid = string.Empty;
            string clientsecret = string.Empty;
            IEnumerable<string> client_id;
            IEnumerable<string> client_secret;

            try
            {
                if (request.Headers.TryGetValues("client-id", out client_id))
                {
                    clientid = client_id.FirstOrDefault();
                }
                if (request.Headers.TryGetValues("client-secret", out client_secret))
                {
                    clientsecret = client_secret.FirstOrDefault();
                }

                if (string.IsNullOrEmpty(clientid))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Client id can not be blank";
                    flag = false;
                }
                else if (string.IsNullOrEmpty(clientsecret))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Client Secret can not be blank";
                    flag = false;
                }
                else if (string.IsNullOrEmpty(tripsheetRequest.CompanyId))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Company Id can not be blank";
                    flag = false;
                }
                else if (string.IsNullOrEmpty(tripsheetRequest.LocationId))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Location Id can not be blank";
                    flag = false;
                }
                else if (string.IsNullOrEmpty(tripsheetRequest.CustomerId))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Customer can not be blank";
                    flag = false;
                }
                else if (string.IsNullOrEmpty(tripsheetRequest.VehicleId))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Vehicle can not be blank";
                    flag = false;
                }
                else if (string.IsNullOrEmpty(tripsheetRequest.ManualTripsheetNo))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Manual Tripsheet No. can not be blank";
                    flag = false;
                }
                else if (string.IsNullOrEmpty(tripsheetRequest.EntryBy))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Entry By can not be blank";
                    flag = false;
                }

                if (flag == true)
                {
                    Response result = tripsheetRepository.InsertApi(tripsheetRequest);
                    tripsheetResponse.IsSuccess = result.IsSuccessfull;
                    tripsheetResponse.Message = "";
                }

            }
            catch (Exception ex)
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message =ex.Message;
            }


            json = JsonConvert.SerializeObject(tripsheetResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }


        [Route(nameof(GetVehicleGetById))]
        [HttpGet]
        public HttpResponseMessage GetVehicleGetById([FromUri] string VehicleId)
        {
            HttpResponseMessage response = null;
            DocketListByTripsheetApi ApiResponse = new DocketListByTripsheetApi();
            string json = string.Empty;

            MasterVehicleApi result = vehicleRepository.GetByIdApi(Convert.ToInt16(VehicleId));

            if(result != null)
            {
                ApiResponse.Vehicle = result;
                ApiResponse.IsSuccess = true;
                ApiResponse.Message ="";
            }
            else
            {
                ApiResponse.IsSuccess = false;
                ApiResponse.Message ="Record not found";
            }

            json = JsonConvert.SerializeObject(ApiResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }


        [Route(nameof(GetVehicleAutocomplete))]
        [HttpGet]
        public HttpResponseMessage GetVehicleAutocomplete([FromUri] string query, string locationId)
        {
            HttpResponseMessage response = null;
            DocketListByTripsheetApi ApiResponse = new DocketListByTripsheetApi();
            string json = string.Empty;

            IEnumerable<AutoCompleteResult> autoCompleteResults = vehicleRepository.GetAutoCompleteVehicleListByLocation(query, locationId);

            json = JsonConvert.SerializeObject(autoCompleteResults);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [Route(nameof(GetLocationAutocomplete))]
        [HttpGet]
        public HttpResponseMessage GetLocationAutocomplete([FromUri] string query)
        {
            HttpResponseMessage response = null;
            string json = string.Empty;

            IEnumerable<AutoCompleteResult> autoCompleteResults = this.locationRepository.GetAutoCompleteLocationListDocketENtry(query); 

            json = JsonConvert.SerializeObject(autoCompleteResults);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [Route(nameof(GetCityAutocomplete))]
        [HttpGet]
        public HttpResponseMessage GetCityAutocomplete([FromUri] string query)
        {
            HttpResponseMessage response = null;
            string json = string.Empty;

            IEnumerable<AutoCompleteResult> autoCompleteResults = this.cityRepository.GetAutoCompleteCityList(query);

            json = JsonConvert.SerializeObject(autoCompleteResults);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [Route(nameof(GetCityListByLocationId))]
        [HttpGet]
        public HttpResponseMessage GetCityListByLocationId([FromUri] string LocationId)
        {
            HttpResponseMessage response = null;
            string json = string.Empty;

            IEnumerable<AutoCompleteResult> autoCompleteResults = this.cityRepository.GetCityListByLocationId(LocationId.ConvertToShort());

            json = JsonConvert.SerializeObject(autoCompleteResults);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [Route(nameof(GetPaybas))]
        [HttpGet]
        public HttpResponseMessage GetPaybas([FromUri] string UserId)
        {
            HttpResponseMessage response = null;
            string json = string.Empty;

            IEnumerable<AutoCompleteResult> autoCompleteResults = this.generalRepository.GetByIdList(14);

            json = JsonConvert.SerializeObject(autoCompleteResults);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [Route(nameof(GetTransportMode))]
        [HttpGet]
        public HttpResponseMessage GetTransportMode([FromUri] string CustomerId)
        {
            HttpResponseMessage response = null;
            string json = string.Empty;

            IEnumerable<AutoCompleteResult> autoCompleteResults = this.generalRepository.GetByIdList(15);

            json = JsonConvert.SerializeObject(autoCompleteResults);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [Route(nameof(GetServices))]
        [HttpGet]
        public HttpResponseMessage GetServices([FromUri] string CustomerId)
        {
            HttpResponseMessage response = null;
            string json = string.Empty;

            IEnumerable<AutoCompleteResult> autoCompleteResults = this.generalRepository.GetByIdList(16);

            json = JsonConvert.SerializeObject(autoCompleteResults);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }


        [Route(nameof(GetGenerals))]
        [HttpGet]
        public HttpResponseMessage GetGenerals([FromUri] short Id)
        {
            HttpResponseMessage response = null;
            string json = string.Empty;

            IEnumerable<AutoCompleteResult> autoCompleteResults = this.generalRepository.GetByIdList(Id);

            json = JsonConvert.SerializeObject(autoCompleteResults);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [Route(nameof(GetCityListByCustomerId))]
        [HttpGet]
        public HttpResponseMessage GetCityListByCustomerId([FromUri] string CustomerId)
        {
            HttpResponseMessage response = null;
            string json = string.Empty;

            IEnumerable<AutoCompleteResult> autoCompleteResults = this.customerRepository.GetAutoCompleteCityListCustomerwise(CustomerId);
            
            json = JsonConvert.SerializeObject(autoCompleteResults);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [Route(nameof(GetPincodeAutocomplete))]
        [HttpGet]
        public HttpResponseMessage GetPincodeAutocomplete([FromUri] string query, byte CompanyId)
        {
            HttpResponseMessage response = null;
            DocketListByTripsheetApi ApiResponse = new DocketListByTripsheetApi();
            string json = string.Empty;

            IEnumerable<AutoCompleteResult> autoCompleteResults = this.pincodeRepository.GetAutoCompletePincodeList(query);

            json = JsonConvert.SerializeObject(autoCompleteResults);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [Route(nameof(GetPincodeGetById))]
        [HttpGet]
        public HttpResponseMessage GetPincodeGetById([FromUri] string Pincode)
        {
            HttpResponseMessage response = null;
            string json = string.Empty;

            MasterPincodeApi autoCompleteResults = this.pincodeRepository.IsPincodeExistAPI(Pincode);

            json = JsonConvert.SerializeObject(autoCompleteResults);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [Route(nameof(GetDocketConfig))]
        [HttpGet]
        public HttpResponseMessage GetDocketConfig([FromUri] string UserId)
        {
            HttpResponseMessage response = null;
            string json = string.Empty;

            DocketConfig docketConfig = this.docketRepository.GetDocketConfig(UserId);

            json = JsonConvert.SerializeObject(docketConfig);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }



        [Route(nameof(GetCustomerAutocomplete))]
        [HttpGet]
        public HttpResponseMessage GetCustomerAutocomplete([FromUri] string query, byte CompanyId)
        {
            HttpResponseMessage response = null;
            DocketListByTripsheetApi ApiResponse = new DocketListByTripsheetApi();
            string json = string.Empty;

            IEnumerable<AutoCompleteResult> autoCompleteResults = customerRepository.GetAutoCompleteCustomerList(query, CompanyId);

            json = JsonConvert.SerializeObject(autoCompleteResults);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }




        [Route(nameof(PRSList))]
        [HttpPost]
        public HttpResponseMessage PRSList([FromBody] TripsheetRequest tripsheetRequest)
        {
            HttpResponseMessage response = null;
            HttpRequestMessage request = Request;
            DocketListByTripsheetApi tripsheetResponse = new DocketListByTripsheetApi();

            bool flag = true;
            string json = string.Empty;
            string clientid = string.Empty;
            string clientsecret = string.Empty;
            IEnumerable<string> client_id;
            IEnumerable<string> client_secret;

            if (request.Headers.TryGetValues("client-id", out client_id))
            {
                clientid = client_id.FirstOrDefault();
            }
            if (request.Headers.TryGetValues("client-secret", out client_secret))
            {
                clientsecret = client_secret.FirstOrDefault();
            }

            if (string.IsNullOrEmpty(clientid))
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message ="Client id can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(clientsecret))
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message ="Client Secret can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(tripsheetRequest.UserId))
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message ="User Id can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(tripsheetRequest.LocationId))
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message ="Location Id can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(tripsheetRequest.CompanyId))
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message ="Company Id can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(tripsheetRequest.DocumentType))
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message ="Document Type can not be blank";
                flag = false;
            }

            if (flag == true)
            {
                UserRepository userRepository = new UserRepository();
                if (!userRepository.ValidateUserNew(clientid, clientsecret))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Invalid Client id/secret";
                }
                else
                {
                    tripsheetResponse = tripsheetRepository.PRSList(tripsheetRequest);
                    tripsheetResponse.IsSuccess = true;
                    tripsheetResponse.Message ="";
                }
            }

            json = JsonConvert.SerializeObject(tripsheetResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [Route(nameof(DocketTracking))]
        [HttpPost]
        public HttpResponseMessage DocketTracking([FromBody] TripsheetRequest tripsheetRequest)
        {
            HttpResponseMessage response = null;
            HttpRequestMessage request = Request;
            DocketCartonListByTripsheetResponse tripsheetResponse = new DocketCartonListByTripsheetResponse();

            bool flag = true;
            string json = string.Empty;
            string clientid = string.Empty;
            string clientsecret = string.Empty;
            IEnumerable<string> client_id;
            IEnumerable<string> client_secret;

            if (request.Headers.TryGetValues("client-id", out client_id))
            {
                clientid = client_id.FirstOrDefault();
            }
            if (request.Headers.TryGetValues("client-secret", out client_secret))
            {
                clientsecret = client_secret.FirstOrDefault();
            }

            if (string.IsNullOrEmpty(clientid))
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message ="Client id can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(clientsecret))
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message ="Client Secret can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(tripsheetRequest.tripsheetNo))
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message ="Docket No can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(tripsheetRequest.DocumentType))
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message ="Search Type can not be blank";
                flag = false;
            }

            if (flag == true)
            {
                UserRepository userRepository = new UserRepository();
                if (!userRepository.ValidateUserNew(clientid, clientsecret))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Invalid Client id/secret";
                }
                else
                {
                    tripsheetResponse = tripsheetRepository.GetDocketTracking(tripsheetRequest);
                }
            }

            json = JsonConvert.SerializeObject(tripsheetResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [Route(nameof(DocketDelivery))]
        [HttpPost]
        public HttpResponseMessage DocketDelivery([FromBody] TripsheetRequest tripsheetRequest)
        {
            HttpResponseMessage response = null;
            HttpRequestMessage request = Request;
            DocketCartonListByTripsheetResponse tripsheetResponse = new DocketCartonListByTripsheetResponse();

            bool flag = true;
            string json = string.Empty;
            string clientid = string.Empty;
            string clientsecret = string.Empty;
            IEnumerable<string> client_id;
            IEnumerable<string> client_secret;
            string FileLoc = "";

            try
            {
                if (request.Headers.TryGetValues("client-id", out client_id))
                {
                    clientid = client_id.FirstOrDefault();
                }
                if (request.Headers.TryGetValues("client-secret", out client_secret))
                {
                    clientsecret = client_secret.FirstOrDefault();
                }

                if (string.IsNullOrEmpty(clientid))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Client id can not be blank";
                    flag = false;
                }
                else if (string.IsNullOrEmpty(clientsecret))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Client Secret can not be blank";
                    flag = false;
                }
                else if (tripsheetRequest.DocumentId == 0)
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Docket No can not be blank";
                    flag = false;
                }
                else if (tripsheetRequest.ImageData == null && tripsheetRequest.StatusId == "1")
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="POD can not be blank";
                    flag = false;
                }
                else if (tripsheetRequest.StatusId == "-1" && string.IsNullOrEmpty(tripsheetRequest.Remarks))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Remarks can not be blank";
                    flag = false;
                }
                else if (tripsheetRequest.ImageData != null && string.IsNullOrEmpty(tripsheetRequest.DocumentName))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="File name can not be blank";
                    flag = false;
                }

                if (flag == true)
                {
                    UserRepository userRepository = new UserRepository();
                    if (!userRepository.ValidateUserNew(clientid, clientsecret))
                    {
                        tripsheetResponse.IsSuccess = false;
                        tripsheetResponse.Message ="Invalid Client id/secret";
                    }
                    else
                    {
                        if (tripsheetRequest.ImageData != null && !string.IsNullOrEmpty(tripsheetRequest.DocumentName))
                        {
                            FileLoc = string.Concat(ConfigHelper.LocalStoragePath, "POD/");
                            FileLoc = FileLoc + tripsheetRequest.DocumentName;
                            File.WriteAllBytes(FileLoc, tripsheetRequest.ImageData);
                        }
                        tripsheetResponse = tripsheetRepository.InsertDocketDelivery(tripsheetRequest);
                    }
                }
            }
            catch (Exception ex)
            {
                tripsheetResponse.IsSuccess=false;
                tripsheetResponse.Message =ex.Message;
            }

            json = JsonConvert.SerializeObject(tripsheetResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }


        [Route(nameof(ScanPOD))]
        [HttpPost]
        public HttpResponseMessage ScanPOD([FromBody] TripsheetRequest tripsheetRequest)
        {
            HttpResponseMessage response = null;
            HttpRequestMessage request = Request;
            DocketCartonListByTripsheetResponse tripsheetResponse = new DocketCartonListByTripsheetResponse();

            bool flag = true;
            string json = string.Empty;
            string clientid = string.Empty;
            string clientsecret = string.Empty;
            IEnumerable<string> client_id;
            IEnumerable<string> client_secret;
            string FileLoc = "";

            try
            {
                if (request.Headers.TryGetValues("client-id", out client_id))
                {
                    clientid = client_id.FirstOrDefault();
                }
                if (request.Headers.TryGetValues("client-secret", out client_secret))
                {
                    clientsecret = client_secret.FirstOrDefault();
                }

                if (string.IsNullOrEmpty(clientid))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Client id can not be blank";
                    flag = false;
                }
                else if (string.IsNullOrEmpty(clientsecret))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Client Secret can not be blank";
                    flag = false;
                }
                else if (tripsheetRequest.DocumentId == null || tripsheetRequest.DocumentId == 0)
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Docket No can not be blank";
                    flag = false;
                }
                else if (tripsheetRequest.ImageData == null)
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Photo can not be blank";
                    flag = false;
                }

                if (flag == true)
                {
                    UserRepository userRepository = new UserRepository();
                    if (!userRepository.ValidateUserNew(clientid, clientsecret))
                    {
                        tripsheetResponse.IsSuccess = false;
                        tripsheetResponse.Message ="Invalid Client id/secret";
                    }
                    else
                    {
                        FileLoc = string.Concat(ConfigHelper.LocalStoragePath, "POD/");
                        FileLoc = FileLoc + tripsheetRequest.DocumentName;
                        File.WriteAllBytes(FileLoc, tripsheetRequest.ImageData);
                        tripsheetResponse = tripsheetRepository.InsertScanPOD(tripsheetRequest);
                    }
                }
            }
            catch(Exception ex)
            {
                tripsheetResponse.IsSuccess=false;
                tripsheetResponse.Message =ex.Message;
            }

            json = JsonConvert.SerializeObject(tripsheetResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }


        [Route(nameof(QuickDocketAir))]
        [HttpPost]
        public HttpResponseMessage QuickDocketAir([FromBody] ModelMainApi modelRequest)
        {
            HttpResponseMessage response = null;
            HttpRequestMessage request = Request;
            ModelMainApi result = new ModelMainApi();
            bool flag = true;
            string json = string.Empty;
            string clientid = string.Empty;
            string clientsecret = string.Empty;
            IEnumerable<string> client_id;
            IEnumerable<string> client_secret;

            try
            {
                if (request.Headers.TryGetValues("client-id", out client_id))
                {
                    clientid = client_id.FirstOrDefault();
                }
                if (request.Headers.TryGetValues("client-secret", out client_secret))
                {
                    clientsecret = client_secret.FirstOrDefault();
                }

                if (string.IsNullOrEmpty(clientid))
                {
                    result.IsSuccess = false;
                    result.Message ="Client id can not be blank";
                    flag = false;
                }
                else if (string.IsNullOrEmpty(clientsecret))
                {
                    result.IsSuccess = false;
                    result.Message ="Client Secret can not be blank";
                    flag = false;
                }
                if (string.IsNullOrEmpty(modelRequest.PaybasId))
                {
                    result.IsSuccess = false;
                    result.Message ="Paybas can't be blank";
                    flag = false;
                }
                if (string.IsNullOrEmpty(modelRequest.TransportModeId))
                {
                    result.IsSuccess = false;
                    result.Message ="Transport Mode can't be blank";
                    flag = false;
                }
                if (string.IsNullOrEmpty(modelRequest.ServiceTypeId))
                {
                    result.IsSuccess = false;
                    result.Message ="Service Type can't be blank";
                    flag = false;
                }
                if (string.IsNullOrEmpty(modelRequest.CustomerId))
                {
                    result.IsSuccess = false;
                    result.Message ="Customer can't be blank";
                    flag = false;
                }
                if (string.IsNullOrEmpty(modelRequest.ConsignorId))
                {
                    result.IsSuccess = false;
                    result.Message ="Consignor can't be blank";
                    flag = false;
                }
                if (string.IsNullOrEmpty(modelRequest.ConsigneeId))
                {
                    result.IsSuccess = false;
                    result.Message ="Consignee can't be blank";
                    flag = false;
                }
                if (string.IsNullOrEmpty(modelRequest.FromLocationId))
                {
                    result.IsSuccess = false;
                    result.Message ="From Location can't be blank";
                    flag = false;
                }

                if (modelRequest.DocketType =="")
                {
                    MasterLocationApi masterLocation = this.dcrRepository.IsDocumentNoDcrDumptcoMobileExist(1, modelRequest.DocketNo, modelRequest.FromLocationId.ConvertToShort(), 1);

                    if (masterLocation != null)
                    {
                        if (!string.IsNullOrEmpty(masterLocation.rMessage))
                        {
                            result.IsSuccess = false;
                            result.Message = masterLocation.rMessage;
                            flag = false;
                        }
                    }
                }
                if (modelRequest.ToPincodeId=="")
                {
                    modelRequest.ToPincodeId= "0";
                }
                if (modelRequest.ConsigneeAddressCodeId=="")
                {
                    modelRequest.ConsigneeAddressCodeId= "0";
                }
                if (modelRequest.ConsignorAddressCodeId=="")
                {
                    modelRequest.ConsignorAddressCodeId= "0";
                }


                if (flag == true)
                {
                    result = tripsheetRepository.InsertQuickDocket(modelRequest);
                }
            }
            catch (Exception ex)
            {
                result.IsSuccess = false;
                result.Message =ex.Message;
            }

            json = JsonConvert.SerializeObject(result);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }


        [Route(nameof(DocketCartonListByTripsheet))]
        [HttpPost]
        public HttpResponseMessage DocketCartonListByTripsheet([FromBody] TripsheetRequest tripsheetRequest)
        {
            HttpResponseMessage response = null;
            HttpRequestMessage request = Request;
            DocketCartonListByTripsheetResponse tripsheetResponse = new DocketCartonListByTripsheetResponse();

            bool flag = true;
            string json = string.Empty;
            string clientid = string.Empty;
            string clientsecret = string.Empty;
            IEnumerable<string> client_id;
            IEnumerable<string> client_secret;

            try
            {
                if (request.Headers.TryGetValues("client-id", out client_id))
                {
                    clientid = client_id.FirstOrDefault();
                }
                if (request.Headers.TryGetValues("client-secret", out client_secret))
                {
                    clientsecret = client_secret.FirstOrDefault();
                }

                if (string.IsNullOrEmpty(clientid))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Client id can not be blank";
                    flag = false;
                }
                else if (string.IsNullOrEmpty(clientsecret))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Client Secret can not be blank";
                    flag = false;
                }
                else if (string.IsNullOrEmpty(tripsheetRequest.tripsheetNo))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Tripsheet No can not be blank";
                    flag = false;
                }

                if (flag == true)
                {
                    UserRepository userRepository = new UserRepository();
                    if (!userRepository.ValidateUserNew(clientid, clientsecret))
                    {
                        tripsheetResponse.IsSuccess = false;
                        tripsheetResponse.Message ="Invalid Client id/secret";
                    }
                    else
                    {
                        tripsheetResponse = tripsheetRepository.GetDocketCartonListByTripsheet(tripsheetRequest.tripsheetNo);
                    }
                }
            }
            catch(Exception ex)
            {
                tripsheetResponse.IsSuccess=false;
                tripsheetResponse.Message =ex.Message;
            }

            json = JsonConvert.SerializeObject(tripsheetResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }



        [Route(nameof(DocketBarcodeList))]
        [HttpPost]
        public HttpResponseMessage DocketBarcodeList([FromBody] TripsheetRequest tripsheetRequest)
        {
            HttpResponseMessage response = null;
            HttpRequestMessage request = Request;
            DocketCartonListByTripsheetResponse tripsheetResponse = new DocketCartonListByTripsheetResponse();

            bool flag = true;
            string json = string.Empty;
            string clientid = string.Empty;
            string clientsecret = string.Empty;
            IEnumerable<string> client_id;
            IEnumerable<string> client_secret;

            if (request.Headers.TryGetValues("client-id", out client_id))
            {
                clientid = client_id.FirstOrDefault();
            }
            if (request.Headers.TryGetValues("client-secret", out client_secret))
            {
                clientsecret = client_secret.FirstOrDefault();
            }

            if (string.IsNullOrEmpty(clientid))
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message ="Client id can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(clientsecret))
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message ="Client Secret can not be blank";
                flag = false;
            }
            else if (tripsheetRequest.DocketNo == null || tripsheetRequest.DocketNo == "")
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message ="Document No can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(tripsheetRequest.DocumentType))
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message ="Document Type can not be blank";
                flag = false;
            }

            if (flag == true)
            {
                UserRepository userRepository = new UserRepository();
                if (!userRepository.ValidateUserNew(clientid, clientsecret))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Invalid Client id/secret";
                }
                else
                {

                    tripsheetResponse = tripsheetRepository.DocketBarcodeList(tripsheetRequest);
                    tripsheetResponse.IsSuccess = true;
                    tripsheetResponse.Message ="";
                }
            }

            json = JsonConvert.SerializeObject(tripsheetResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }


        [Route(nameof(DocketCartonListByPRSId))]
        [HttpPost]
        public HttpResponseMessage DocketCartonListByPRSId([FromBody] TripsheetRequest tripsheetRequest)
        {
            HttpResponseMessage response = null;
            HttpRequestMessage request = Request;
            DocketCartonListByTripsheetResponse tripsheetResponse = new DocketCartonListByTripsheetResponse();

            bool flag = true;
            string json = string.Empty;
            string clientid = string.Empty;
            string clientsecret = string.Empty;
            IEnumerable<string> client_id;
            IEnumerable<string> client_secret;

            if (request.Headers.TryGetValues("client-id", out client_id))
            {
                clientid = client_id.FirstOrDefault();
            }
            if (request.Headers.TryGetValues("client-secret", out client_secret))
            {
                clientsecret = client_secret.FirstOrDefault();
            }

            if (string.IsNullOrEmpty(clientid))
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message ="Client id can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(clientsecret))
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message ="Client Secret can not be blank";
                flag = false;
            }
            else if (tripsheetRequest.DocumentId == null || tripsheetRequest.DocumentId == 0 )
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message ="Document Id can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(tripsheetRequest.DocumentType))
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message ="Document Type can not be blank";
                flag = false;
            }

            if (flag == true)
            {
                UserRepository userRepository = new UserRepository();
                if (!userRepository.ValidateUserNew(clientid, clientsecret))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Invalid Client id/secret";
                }
                else
                {
                    
                    tripsheetResponse = tripsheetRepository.DocketCartonListByPRSId(tripsheetRequest);
                    tripsheetResponse.IsSuccess = true;
                    tripsheetResponse.Message ="";
                }
            }

            json = JsonConvert.SerializeObject(tripsheetResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [Route(nameof(DocketCartonListByPRSInsert))]
        [HttpPost]
        public HttpResponseMessage DocketCartonListByPRSInsert([FromBody] TripsheetRequest tripsheetRequest)
        {
            HttpResponseMessage response = null;
            HttpRequestMessage request = Request;
            DocketCartonListByTripsheetResponse tripsheetResponse = new DocketCartonListByTripsheetResponse();

            bool flag = true;
            string json = string.Empty;
            string clientid = string.Empty;
            string clientsecret = string.Empty;
            IEnumerable<string> client_id;
            IEnumerable<string> client_secret;

            if (request.Headers.TryGetValues("client-id", out client_id))
            {
                clientid = client_id.FirstOrDefault();
            }
            if (request.Headers.TryGetValues("client-secret", out client_secret))
            {
                clientsecret = client_secret.FirstOrDefault();
            }

            if (string.IsNullOrEmpty(clientid))
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message ="Client id can not be blank";
                flag = false;
            }
            else if (string.IsNullOrEmpty(clientsecret))
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message ="Client Secret can not be blank";
                flag = false;
            }
            else if (tripsheetRequest.TripsheetDocketCartonList == null || tripsheetRequest.TripsheetDocketCartonList.Count == 0)
            {
                tripsheetResponse.IsSuccess = false;
                tripsheetResponse.Message ="Docket Carton can not be blank";
                flag = false;
            }
            if (flag == true)
            {
                UserRepository userRepository = new UserRepository();
                if (!userRepository.ValidateUserNew(clientid, clientsecret))
                {
                    tripsheetResponse.IsSuccess = false;
                    tripsheetResponse.Message ="Invalid Client id/secret";
                }
                else
                {
                    tripsheetResponse = tripsheetRepository.DocketCartonListByPRSInsert(tripsheetRequest);
                }
            }

            json = JsonConvert.SerializeObject(tripsheetResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }


        [BasicAuthentication]
        [Route(nameof(OrderTracking))]
        [HttpGet]
        public HttpResponseMessage OrderTracking([FromUri] string docketNo)
        {
            HttpResponseMessage response = null;
            OrderTrackingApi orderTrackingApiResponse = new OrderTrackingApi();
            string json = string.Empty;
            orderTrackingApiResponse = trackingRepository.OrderTracking(docketNo);
            json = JsonConvert.SerializeObject(orderTrackingApiResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [BasicAuthentication]
        [Route(nameof(OrderTrackingForFarEye))]
        [HttpGet]
        public HttpResponseMessage OrderTrackingForFarEye([FromUri] string docketNo)
        {
            HttpResponseMessage response = null;
            DocketTrackingResponseForFarEyeSuccess doketTrackingApiResponse = new DocketTrackingResponseForFarEyeSuccess();
            DocketTrackingResponseForFarEyeFailure docketTrackingResponseForFarEye = new DocketTrackingResponseForFarEyeFailure();
            string json = string.Empty;
            doketTrackingApiResponse = trackingRepository.OrderTrackingForFarEye(docketNo);
            if(doketTrackingApiResponse.order_no == null)
            {
                docketTrackingResponseForFarEye.order_no = docketNo;
                docketTrackingResponseForFarEye.Status = "Not Found";
                json = JsonConvert.SerializeObject(docketTrackingResponseForFarEye);

            }
            else
                json = JsonConvert.SerializeObject(doketTrackingApiResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [BasicAuthentication]
        [Route(nameof(ApiOrderUploadPuma))]
        [HttpPost]
        public HttpResponseMessage ApiOrderUploadPuma([FromBody] PickUpDetailRequest pickUpDetailRequest)
        {
            string username = Thread.CurrentPrincipal.Identity.Name;
            pickUpDetailRequest.UserName = username;
            HttpResponseMessage response = null;
            ResponseResult responseResult = new ResponseResult();
            string json = string.Empty;
            responseResult = docketRepository.ApiOrderUploadPumaDarcl(pickUpDetailRequest);
            json = JsonConvert.SerializeObject(responseResult);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        
        [BasicAuthentication]
        [Route(nameof(ApiOrderUploadAdityaBirlaDarcl))]
        [HttpPost]
        public HttpResponseMessage ApiOrderUploadAdityaBirlaDarcl([FromBody] PickUpDetailRequest pickUpDetailRequest)
        {
            string username = Thread.CurrentPrincipal.Identity.Name;
            pickUpDetailRequest.UserName = username;
            HttpResponseMessage response = null;
            ResponseResult responseResult = new ResponseResult();
            ApiDocketNewResponse apiDocketNewResponse = new ApiDocketNewResponse();
            string json = string.Empty;

             responseResult = docketRepository.ApiOrderUploadAdityaBirlaDarcl(pickUpDetailRequest);
            
            json = JsonConvert.SerializeObject(responseResult);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }


        [BasicAuthentication]
        [Route(nameof(ApiOrderUpload))]
        [HttpPost]
        public HttpResponseMessage ApiOrderUpload([FromBody] PickUpDetailRequest pickUpDetailRequest)
        {
            string username = Thread.CurrentPrincipal.Identity.Name;
            pickUpDetailRequest.UserName = username;
            HttpResponseMessage response = null;
            ResponseResult responseResult = new ResponseResult();
            string json = string.Empty;
            string txt = "";
            if (pickUpDetailRequest.PickUpDetails != null)
            {
                foreach (var item in pickUpDetailRequest.PickUpDetails)
                {
                    foreach (var subitem in item.InvoiceDetails)
                    {
                        if (subitem.PaymentMode =="COD")
                        {
                            if (subitem.CODCollectableAmount <=0)
                            {
                                txt = "COD Collectable Amount should be greater than zero";
                            }
                        }
                    }
                }
            }

            if (txt =="")
            {
                responseResult = docketRepository.ApiOrderUpload(pickUpDetailRequest);

                if(responseResult.BookingDetail != null)
                {
                    foreach(var item in responseResult.BookingDetail)
                    {
                        if(item.StatusCode == "200")
                        {
                            if(!string.IsNullOrEmpty(item.DocketNo))
                            {
                                GenerateDocketBarCode(item.DocketNo, item.DocketNo);
                            }
                           
                        }

                    }
                }
            }
            else
            {
                ApiDocketNewResponse _apiDocketNewResponse = new ApiDocketNewResponse();
                _apiDocketNewResponse.Status = txt;
                _apiDocketNewResponse.StatusCode="401";
                _apiDocketNewResponse.ReferenceNo = pickUpDetailRequest.PickUpDetails[0].RefNo;
                List<ApiDocketNewResponse> BookingDetail = new List<ApiDocketNewResponse>();
                BookingDetail.Add(_apiDocketNewResponse);
                responseResult.BookingDetail= BookingDetail;
            }


            json = JsonConvert.SerializeObject(responseResult);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }
        private bool GenerateDocketBarCode(string DocketId, string barcode)
        {
            string FileLoc = "";
            bool rValue;
            try
            {
                FileLoc = string.Concat(ConfigHelper.LocalStoragePath, "BarCode/");

                if (System.IO.Directory.Exists(FileLoc)) { }
                else
                {
                    System.IO.Directory.CreateDirectory(FileLoc);
                }

                FileLoc = FileLoc + DocketId + ".png";

                GenerateCode(FileLoc, barcode);
                rValue = true;
            }
            catch (Exception ex)
            {
                rValue = false;
            }
            return rValue;
        }

        private void GenerateCode(string FileLoc, string barcode)
        {

            // Create an instance of the API
            BarcodeLib.Barcode barcodeAPI = new BarcodeLib.Barcode();

            // Define basic settings of the image
            int imageWidth = 290;
            int imageHeight = 120;
            System.Drawing.Color foreColor = System.Drawing.Color.Black;
            System.Drawing.Color backColor = System.Drawing.Color.White;
            string data = barcode; //"038000356216";

            // Generate the barcode with your settings
            System.Drawing.Image barcodeImage = barcodeAPI.Encode(TYPE.CODE128, data, foreColor, backColor, imageWidth, imageHeight);

            // Store image in some path with the desired format
            barcodeImage.Save(FileLoc, ImageFormat.Png);

        }
        //string.Concat(ConfigHelper.LocalStoragePath, "POD/");

        [BasicAuthentication]
        [Route(nameof(ApiOrderUploadLets))]
        [HttpPost]
        public HttpResponseMessage ApiOrderUploadLets([FromBody] PickUpDetailRequest pickUpDetailRequest)
        {
            string username = Thread.CurrentPrincipal.Identity.Name;
            pickUpDetailRequest.UserName = username;
            HttpResponseMessage response = null;
            ResponseResult responseResult = new ResponseResult();
            string json = string.Empty;
            string txt = "";

            if (txt =="")
            {
                responseResult = docketRepository.ApiOrderUploadLets(pickUpDetailRequest);
            }
            else
            {
                ApiDocketNewResponse _apiDocketNewResponse = new ApiDocketNewResponse();
                _apiDocketNewResponse.Status = txt;
                _apiDocketNewResponse.StatusCode="401";
                _apiDocketNewResponse.ReferenceNo = pickUpDetailRequest.PickUpDetails[0].RefNo;
                List<ApiDocketNewResponse> BookingDetail = new List<ApiDocketNewResponse>();
                BookingDetail.Add(_apiDocketNewResponse);
                responseResult.BookingDetail= BookingDetail;
            }


            json = JsonConvert.SerializeObject(responseResult);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }


        [BasicAuthentication]
        [Route(nameof(ApiOrderUploadCommon))]
        [HttpPost]
        public HttpResponseMessage ApiOrderUploadCommon([FromBody] PickUpDetailRequest pickUpDetailRequest)
        {
            string username = Thread.CurrentPrincipal.Identity.Name;
            pickUpDetailRequest.UserName = username;
            HttpResponseMessage response = null;
            ResponseResult responseResult = new ResponseResult();
            string json = string.Empty;
            string txt = "";

            if (txt =="")
            {
                responseResult = docketRepository.ApiOrderUploadCommon(pickUpDetailRequest);
            }
            else
            {
                ApiDocketNewResponse _apiDocketNewResponse = new ApiDocketNewResponse();
                _apiDocketNewResponse.Status = txt;
                _apiDocketNewResponse.StatusCode="401";
                _apiDocketNewResponse.ReferenceNo = pickUpDetailRequest.PickUpDetails[0].RefNo;
                List<ApiDocketNewResponse> BookingDetail = new List<ApiDocketNewResponse>();
                BookingDetail.Add(_apiDocketNewResponse);
                responseResult.BookingDetail= BookingDetail;
            }


            json = JsonConvert.SerializeObject(responseResult);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }


        [BasicAuthentication]
        [Route(nameof(ApiOrderUploadClickPost))]
        [HttpPost]
        public HttpResponseMessage ApiOrderUploadClickPost([FromBody] PickUpDetailRequest pickUpDetailRequest)
        {
            string username = Thread.CurrentPrincipal.Identity.Name;
            pickUpDetailRequest.UserName = username;
            HttpResponseMessage response = null;
            ResponseResult responseResult = new ResponseResult();
            string json = string.Empty;
            string txt = "";
            if (pickUpDetailRequest.PickUpDetails != null)
            {
                foreach (var item in pickUpDetailRequest.PickUpDetails)
                {
                    foreach (var subitem in item.InvoiceDetails)
                    {
                        if (subitem.PaymentMode =="COD")
                        {
                            if (subitem.CODCollectableAmount <=0)
                            {
                                txt = "COD Collectable Amount should be greater than zero";
                            }
                        }
                    }
                }
            }

            if (txt =="")
            {
                responseResult = docketRepository.ApiOrderUploadClickPost(pickUpDetailRequest);
            }
            else
            {
                ApiDocketNewResponse _apiDocketNewResponse = new ApiDocketNewResponse();
                _apiDocketNewResponse.Status = txt;
                _apiDocketNewResponse.StatusCode="401";
                _apiDocketNewResponse.ReferenceNo = pickUpDetailRequest.PickUpDetails[0].RefNo;
                List<ApiDocketNewResponse> BookingDetail = new List<ApiDocketNewResponse>();
                BookingDetail.Add(_apiDocketNewResponse);
                responseResult.BookingDetail= BookingDetail;
            }


            json = JsonConvert.SerializeObject(responseResult);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }


        [BasicAuthentication]
        [Route(nameof(ApiOrderCancel))]
        [HttpPost]
        public HttpResponseMessage ApiOrderCancel([FromBody] ApiPickUpDetail pickUpDetailRequest)
        {
            string username = Thread.CurrentPrincipal.Identity.Name;
            pickUpDetailRequest.UserName = username;
            HttpResponseMessage response = null;
            ResponseResult responseResult = new ResponseResult();

            string json = string.Empty;
            Response response1  = docketRepository.CancellationViaAPI(pickUpDetailRequest);

            ApiDocketNewResponse apiDocketNewResponse  = new ApiDocketNewResponse();

            apiDocketNewResponse.DocketNo = response1.DocumentNo;

            if(response1.IsSuccessfull)
                apiDocketNewResponse.StatusCode="200";
            else
                apiDocketNewResponse.StatusCode="-200";

            apiDocketNewResponse.Status =response1.ErrorMessage;

            List<ApiDocketNewResponse> BookingDetail = new List<ApiDocketNewResponse>();
            BookingDetail.Add(apiDocketNewResponse);
            responseResult.BookingDetail = BookingDetail;

            json = JsonConvert.SerializeObject(responseResult);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [BasicAuthentication]
        [Route(nameof(ApiGetPincodeList))]
        [HttpPost]
        public HttpResponseMessage ApiGetPincodeList([FromBody] ApiPickUpDetail pickUpDetailRequest)
        {
            string username = Thread.CurrentPrincipal.Identity.Name;
            pickUpDetailRequest.UserName = username;
            HttpResponseMessage response = null;
            PincodeResponseResult apiDocketNewResponse = new PincodeResponseResult();

            string json = string.Empty;
            IEnumerable<ApiPincode> lst  = this.docketRepository.ApiGetPincodeList(pickUpDetailRequest);
            List<ApiPincode> List = new List<ApiPincode> ();
            List = (List<ApiPincode>)lst;

            if (List.Count >0)
            {
                apiDocketNewResponse.StatusCode="200";
                apiDocketNewResponse.Status ="";
            }
            else
            {
                apiDocketNewResponse.StatusCode="-200";
                apiDocketNewResponse.Status ="Record not found";
            }
            apiDocketNewResponse.List = List;


            json = JsonConvert.SerializeObject(apiDocketNewResponse);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }



        [BasicAuthentication]
        [Route(nameof(ApiOrderUploadPumaDarcl))]
        [HttpPost]
        public HttpResponseMessage ApiOrderUploadPumaDarcl([FromBody] PickUpDetailRequest pickUpDetailRequest)
        {
            string username = Thread.CurrentPrincipal.Identity.Name;
            pickUpDetailRequest.UserName = username;
            HttpResponseMessage response = null;
            ResponseResult responseResult = new ResponseResult();
            string json = string.Empty;
            responseResult = docketRepository.ApiOrderUploadPumaDarcl(pickUpDetailRequest);
            json = JsonConvert.SerializeObject(responseResult);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [BasicAuthentication]
        [Route(nameof(ApiOrderUploadPumaEssential))]
        [HttpPost]
        public HttpResponseMessage ApiOrderUploadPumaEssential([FromBody] PickUpDetailRequest pickUpDetailRequest)
        {
            string username = Thread.CurrentPrincipal.Identity.Name;
            pickUpDetailRequest.UserName = username;
            HttpResponseMessage response = null;
            ResponseResult responseResult = new ResponseResult();
            string json = string.Empty;
            responseResult = docketRepository.ApiOrderUploadPumaEssential(pickUpDetailRequest);
            json = JsonConvert.SerializeObject(responseResult);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }


        [BasicAuthentication]
        [Route(nameof(ApiOrderUploadArvindEssential))]
        [HttpPost]
        public HttpResponseMessage ApiOrderUploadArvindEssential([FromBody] PickUpDetailRequest pickUpDetailRequest)
        {
            string username = Thread.CurrentPrincipal.Identity.Name;
            pickUpDetailRequest.UserName = username;
            HttpResponseMessage response = null;
            ResponseResult responseResult = new ResponseResult();
            string json = string.Empty;
            responseResult = docketRepository.ApiOrderUploadArvindEssential(pickUpDetailRequest);
            json = JsonConvert.SerializeObject(responseResult);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

        [Route(nameof(GetWebtelEwayBill))]
        [HttpGet]
        public HttpResponseMessage GetWebtelEwayBill([FromUri] string Eway_bill_number)
        {
            HttpResponseMessage response = null;
            string json = string.Empty;

            TaxProGetEway objTask = new TaxProGetEway();
            try
            {
                Webtel_Ewaybill.EWaybill_Model_Request request = new Webtel_Ewaybill.EWaybill_Model_Request();
                request.CDKey = System.Configuration.ConfigurationManager.AppSettings["WebtelCDKeyEway"].ToString();// "1000687";
                request.GSTIN = System.Configuration.ConfigurationManager.AppSettings["WebtelGSTINEway"].ToString();// "29AAACW3775F000";
                request.ewbNo = Convert.ToInt64(Eway_bill_number); ;//141011765514;
                request.EWBUserName = System.Configuration.ConfigurationManager.AppSettings["WebtelEWBUserNameEway"].ToString();// "29AAACW3775F000";
                request.EWBPassword = System.Configuration.ConfigurationManager.AppSettings["WebtelEWBPasswordEway"].ToString();// "Admin!23";
                request.Year = 0;
                request.Month = 0;
                request.EFUserName = System.Configuration.ConfigurationManager.AppSettings["WebtelEFUserNameEway"].ToString();// "29AAACW3775F000";
                request.EFPassword = System.Configuration.ConfigurationManager.AppSettings["WebtelEFPasswordEway"].ToString();// "Admin!23";

                Task<Webtel_Ewaybill.EWayBillResponse> taskeWay = Task.Run<Webtel_Ewaybill.EWayBillResponse>(async () => await this.docketRepository.GetEWayBillDetailsAsync(request));
                Webtel_Ewaybill.EWayBillResponse taskeWayBill = taskeWay.Result;

                if (taskeWayBill.successfull)
                {
                    objTask.status = "SUCCESS";
                    if (taskeWayBill.ParsedEWBDetails != null)
                    {
                        objTask.ewbNo = taskeWayBill.ParsedEWBDetails.ewbNo;
                        objTask.ewayBillDate = taskeWayBill.ParsedEWBDetails.ewayBillDate;
                        objTask.validUpto = taskeWayBill.ParsedEWBDetails.validUpto;
                        objTask.docNo = taskeWayBill.ParsedEWBDetails.docNo;
                        objTask.docDate = taskeWayBill.ParsedEWBDetails.docDate;
                        objTask.fromGstin = taskeWayBill.ParsedEWBDetails.fromGstin;
                        objTask.fromTrdName = taskeWayBill.ParsedEWBDetails.fromTrdName;
                        objTask.fromAddr1 = taskeWayBill.ParsedEWBDetails.fromAddr1;
                        objTask.fromAddr2 = taskeWayBill.ParsedEWBDetails.fromAddr2;
                        objTask.fromPlace = taskeWayBill.ParsedEWBDetails.fromPlace;
                        objTask.fromPincode = Convert.ToInt32(taskeWayBill.ParsedEWBDetails.fromPincode);
                        objTask.fromStateCode = Convert.ToInt32(taskeWayBill.ParsedEWBDetails.fromStateCode);
                        objTask.toGstin = taskeWayBill.ParsedEWBDetails.toGstin;
                        objTask.toTrdName = taskeWayBill.ParsedEWBDetails.toTrdName;
                        objTask.toAddr1 = taskeWayBill.ParsedEWBDetails.toAddr1;
                        objTask.toAddr2 = taskeWayBill.ParsedEWBDetails.toAddr2;
                        objTask.toPlace = taskeWayBill.ParsedEWBDetails.toPlace;
                        objTask.toPincode = Convert.ToInt32(taskeWayBill.ParsedEWBDetails.toPincode);
                        objTask.toStateCode = Convert.ToInt32(taskeWayBill.ParsedEWBDetails.toStateCode);
                        objTask.totalValue = taskeWayBill.ParsedEWBDetails.totalValue;
                        objTask.totInvValue = taskeWayBill.ParsedEWBDetails.totInvValue;
                        objTask.actualDist = Convert.ToInt32(taskeWayBill.ParsedEWBDetails.actualDist);
                        objTask.noValidDays = Convert.ToInt32(taskeWayBill.ParsedEWBDetails.noValidDays);
                        objTask.actFromStateCode = Convert.ToInt32(taskeWayBill.ParsedEWBDetails.actFromStateCode);
                        objTask.actToStateCode = Convert.ToInt32(taskeWayBill.ParsedEWBDetails.actToStateCode);

                    }
                    else
                    {
                        objTask.status = "FAIL";
                        objTask.errorMsg = "Data is not retrieve from the server";
                    }
                }
                else
                {
                    objTask.status = "FAIL";
                    objTask.errorMsg = taskeWayBill.ErrorMessage;
                }
            }
            catch (Exception ex)
            {
                objTask.status = "FAIL";
                objTask.errorMsg = ex.Message;
            }


            json = JsonConvert.SerializeObject(objTask);
            response = Request.CreateResponse(HttpStatusCode.OK);
            response.Content = new StringContent(json, Encoding.UTF8, "application/json");
            return response;
        }

   







    }


}

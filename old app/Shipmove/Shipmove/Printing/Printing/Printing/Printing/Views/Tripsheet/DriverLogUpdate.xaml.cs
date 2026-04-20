using Newtonsoft.Json;
using Printing.Classes;
using Printing.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using static Java.Util.Jar.Attributes;

namespace Printing.Views.Tripsheet
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class DriverLogUpdate : ContentPage
	{
        CommonAPI _commonAPI = new CommonAPI();
        private ViewCell lastCell;
        private List<ModelMainApi> IList = new List<ModelMainApi>();
        ModelMainApi document;
        string name = "";
        byte[] imageData;
        string DocketNo = "";
        public DriverLogUpdate (ModelMainApi _document)
		{
			InitializeComponent ();
            document= _document;
            stkPOD.IsVisible = false;
            btnDownloadPOD.IsEnabled = false;
           name = "";
            PopulateList();
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            
        }
        private async void btnDownloadPOD_Clicked(object sender, EventArgs e)
        {

            if (document != null)
            {

                if (!string.IsNullOrEmpty(document.PODFileName))
                {
                    DocketList docketList = new DocketList();
                    docketList.DocumentNamePath = document.PODFileName;
                    var fileView = new FileView(docketList);
                    await Navigation.PushAsync(fileView);
                }
                else
                {
                    await DisplayAlert("Alert", "POD not found", "OK");
                }
            }
        }
        private async void btnPhotoCapture_Clicked(object sender, EventArgs e)
        {
            try
            {
                if (!MediaPicker.IsCaptureSupported)
                {
                    await DisplayAlert("No Camera", ":( No camera avaialble.", "OK");
                    return;
                }

                if (DocketNo == "")
                {
                    await DisplayAlert("Alert", ":Docket No is not available", "OK");
                    return;
                }


                var mpo = new MediaPickerOptions()
                {
                    Title = "Photo"
                };

                var file = await MediaPicker.CapturePhotoAsync(mpo);

                if (file == null)
                {
                    return;
                }

                if (IList.Count > 0)
                {
                    name = "POD_"+DocketNo + "_" + DateTime.Now.ToString("yy_MM_dd_HH_mm_ss") + ".jpg";
                }
                else
                {
                    await DisplayAlert("Alert", "Please enter docket", "OK");
                    return;
                }

                var stream = file.OpenReadAsync().Result;
                using (MemoryStream ms = new MemoryStream())
                {
                    stream.CopyTo(ms);
                    imageData = ms.ToArray();
                }
                imageData = await ImageResizer.ResizeImage(imageData, 250, 250);
                image.Source = ImageSource.FromStream(() => new MemoryStream(imageData));

            }
            catch (Exception ex)
            {
                //Crashes.TrackError(ex);
                await DisplayAlert("Alert", ex.Message.ToString(), "OK");
            }
        }
            private async void PopulateList()
        {
            IList.Clear();
            try
            {
                DocketNo ="";
                name ="";

                if (_commonAPI.CheckInternet() == false)
                {
                    await DisplayAlert("Alert", "Please Connect Internet", "OK");
                    return;
                }

                string url = _commonAPI.API_URL() + "PopulateList";

                var _Client = new HttpClient();

                TripsheetRequest Mainobj = new TripsheetRequest();
                Mainobj.UserId =Application.Current.Properties["LoginUserId"].ToString();
                Mainobj.LocationId =Application.Current.Properties["LocationId"].ToString();
                Mainobj.CompanyId =Application.Current.Properties["CompanyId"].ToString();
                Mainobj.DocumentType ="DriverLogDetail";
                Mainobj.DocumentId =document.DocumentId;

                var json = JsonConvert.SerializeObject(Mainobj);
                HttpContent httpContent = new StringContent(json, Encoding.UTF8, "application/json");

                httpContent.Headers.Add("client-id", Application.Current.Properties["LoginUserID"].ToString());
                httpContent.Headers.Add("client-secret", Application.Current.Properties["LoginUserPassword"].ToString());
                var response = await _Client.PostAsync(url, httpContent);

                if (response.IsSuccessStatusCode)
                {
                    var httpResponseBody = await response.Content.ReadAsStringAsync();
                    var jsonResponse = JsonConvert.DeserializeObject<ModelMainApi>(httpResponseBody);

                    if (jsonResponse.IsSuccess)
                    {
                        IList = jsonResponse.DocumentList;

                        if (IList != null)
                        {
                            foreach (var item in IList)
                            {
                                lblDeliveryAddress.Text=item.ConsigneeName + "\n"+ item.To;
                                lblStartTime.Text ="Sart Time :- "+ item.StartDate;
                                lblEndTime.Text ="Out Time :- "+ item.EndDate;
                                DocketNo =item.DocketNo;

                                btnStartTime.IsVisible = false;
                                btnEndTime.IsVisible = false;
                                stkPOD.IsVisible = false;
                                btnDownloadPOD.IsEnabled = false;
                                if (!item.InCompleted)
                                {
                                    if (item.IsStarted)
                                    {
                                        btnEndTime.IsVisible = true;
                                        stkPOD.IsVisible = true;
                                    }
                                    else
                                    {
                                        btnStartTime.IsVisible = true;
                                    }
                                }
                                else
                                {
                                    btnDownloadPOD.IsEnabled = true;
                                }
                            }

                        }
                        
                    }
                    else
                    {
                        await DisplayAlert("Alert", jsonResponse.Message, "OK");
                    }
                }
            }
            catch(Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }

        }

        private async void btnStartTime_Clicked(object sender, EventArgs e)
        {

            var con = await this.DisplayAlert("Alert!", "Do you want to start trip?", "Yes", "No");

            if (!con)
            {
                return;
            }
            UpdateLog();
        }
        private async void btnEndTime_Clicked(object sender, EventArgs e)
        {
            if(name == "")
            {
                await DisplayAlert("Alert", "Please Scan POD", "OK");
                return;
            }
            var con = await this.DisplayAlert("Alert!", "Do you want to end trip?", "Yes", "No");

            if (!con)
            {
                return;
            }
            UpdateLog();
        }

        private async void UpdateLog()
        {
            string url = _commonAPI.API_URL() + "CreateTripsheetLog";

            var _Client = new HttpClient();
            decimal val;

            ModelMainApi Mainobj = new ModelMainApi();
            Mainobj.CompanyId =Application.Current.Properties["CompanyId"].ToString();
            Mainobj.LocationId =Application.Current.Properties["LocationId"].ToString();
            Mainobj.DocumentId =document.DocumentId;
            Mainobj.DocumentType ="UpdateLog";
            Mainobj.EntryBy =Application.Current.Properties["LoginUserId"].ToString();
           

            foreach (var item in IList)
            {
                Mainobj.IsStarted = item.IsStarted;
            }
            Mainobj.ImageData= null;

            if (Mainobj.IsStarted == true)
            {
                Mainobj.ImageData = imageData;
                Mainobj.PODFileName = name;
            }

            var json = JsonConvert.SerializeObject(Mainobj);
            HttpContent httpContent = new StringContent(json, Encoding.UTF8, "application/json");

            httpContent.Headers.Add("client-id", Application.Current.Properties["LoginUserID"].ToString());
            httpContent.Headers.Add("client-secret", Application.Current.Properties["LoginUserPassword"].ToString());
            var response = await _Client.PostAsync(url, httpContent);

            if (response.IsSuccessStatusCode)
            {
                var httpResponseBody = await response.Content.ReadAsStringAsync();
                var jsonResponse = JsonConvert.DeserializeObject<DocketCartonListByTripsheetResponse>(httpResponseBody);

                if (jsonResponse.IsSuccess)
                {
                    await DisplayAlert("Alert", "Record submitted successfully", "OK");
                    await Shell.Current.GoToAsync("//Tripsheet.DriverLogList");
                }
                else
                {
                    await DisplayAlert("Alert", jsonResponse.Message, "OK");
                }
            }
            else
            {
                await DisplayAlert("Alert", "Error in submission", "OK");
            }

        }


    }
}
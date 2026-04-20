using Java.Util;
using Newtonsoft.Json;
using Printing.Classes;
using Printing.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using static Java.Util.Jar.Attributes;

namespace Printing.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ScanPOD : ContentPage
    {
        CommonAPI _commonAPI = new CommonAPI();
        private ViewCell lastCell;
        private List<DocketList> IList = new List<DocketList>();
        string photoPath = "";
        string name = "";
        MultipartFormDataContent contentPhoto = null;
        byte[] resizedImage;
        byte[] imageData;
        public ScanPOD()
        {
            InitializeComponent();
        }
        private void ViewCell_Tapped(object sender, System.EventArgs e)
        {
            if (lastCell != null)
                lastCell.View.BackgroundColor = Xamarin.Forms.Color.Transparent;

            var viewCell = (ViewCell)sender;
            if (viewCell.View != null)
            {
                viewCell.View.BackgroundColor = Xamarin.Forms.Color.FromHex("#284567");
                lastCell = viewCell;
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

                var mpo = new MediaPickerOptions()
                {
                    Title = "Photo"
                };

                var file = await MediaPicker.CapturePhotoAsync(mpo);

                if (file == null)
                {
                    return;
                }

                if(IList.Count > 0)
                {
                    name = "POD_"+IList[0].DocketId.ToString() + "_" + DateTime.Now.ToString("yy_MM_dd_HH_mm_ss") + ".jpg";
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
        private async void btnSubmit_Clicked(object sender, EventArgs e)
        {

            if(imageData == null)
            {
                await DisplayAlert("Alert", "Please capture photo", "OK");
                return;
            }

            if (IList.Count == 0)
            {
                await DisplayAlert("Alert", "Please select docket", "OK");
                return;
            }

            if (_commonAPI.CheckInternet() == false)
            {
                await DisplayAlert("Alert", "Please Connect Internet", "OK");
            }
            var con = await this.DisplayAlert("Alert!", "Do you want to submit?", "Yes", "No");

            if (!con)
            {
                return;
            }
            string url = _commonAPI.API_URL() + "ScanPOD";

            var _Client = new HttpClient();

            TripsheetRequest Mainobj = new TripsheetRequest();

            Mainobj.DocumentId = IList[0].DocketId;
            Mainobj.DocumentName = name;
            Mainobj.EntryBy =Convert.ToInt32(Application.Current.Properties["LoginUserId"].ToString());
            Mainobj.ImageData  = imageData;
            Mainobj.CompanyId =Application.Current.Properties["CompanyId"].ToString();
            Mainobj.LocationId =Application.Current.Properties["LocationId"].ToString();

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
                    await DisplayAlert("Alert", jsonResponse.Message, "OK");

                    IList.Clear();
                    Item_List.ItemsSource = null;
                    GrdImage.IsVisible = false;
                    image.Source = null;
                    contentPhoto = null;
                    imageData = null;
                    txtSearchBar.Text= string.Empty;
                }
                else
                {
                    await DisplayAlert("Alert", jsonResponse.Message, "OK");
                }
            }


        }
        private async void btnReset_Clicked(object sender, EventArgs e)
        {
            IList.Clear();
            Item_List.ItemsSource = null;
            GrdImage.IsVisible = false;
            image.Source = null;
            contentPhoto = null;
            imageData = null;
            txtSearchBar.Text= string.Empty;
        }

        private async void Button_Clicked(object sender, EventArgs e)
        {
            DetailList();
        }
        private async void OnSearchButtonPressed(object sender, EventArgs e)
        {
            DetailList();
        }
        private async void DetailList()
        {
            IList.Clear();
            if (_commonAPI.CheckInternet() == false)
            {
                await DisplayAlert("Alert", "Please Connect Internet", "OK");
                return;
            }

            try
            {
                string url = _commonAPI.API_URL() + "DocketTracking";

                var _Client = new HttpClient();

                TripsheetRequest Mainobj = new TripsheetRequest();
                Mainobj.tripsheetNo =txtSearchBar.Text;
                Mainobj.DocumentType = "Scan";
                Mainobj.LocationId =Application.Current.Properties["LocationId"].ToString();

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
                        IList = jsonResponse.DocketList;
                        Item_List.ItemsSource = IList;
                        GrdImage.IsVisible = true;
                    }
                    else
                    {
                        GrdImage.IsVisible = false;
                        await DisplayAlert("Alert", jsonResponse.Message, "OK");
                        IList.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }


        }
    }
}
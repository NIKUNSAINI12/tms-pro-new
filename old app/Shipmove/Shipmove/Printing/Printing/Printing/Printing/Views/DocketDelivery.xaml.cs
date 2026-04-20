using Newtonsoft.Json;
using Printing.Classes;
using Printing.Models;
using Printing.ViewModels;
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

namespace Printing.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class DocketDelivery : ContentPage
    {
        CommonAPI _commonAPI = new CommonAPI();
        private ViewCell lastCell;
        private List<DocketList> IList = new List<DocketList>();
        private List<DeliveryStatus> StatusList = new List<DeliveryStatus>();
        private string StatusId ="";
        //
        string photoPath = "";
        string name = "";
        MultipartFormDataContent contentPhoto = null;
        byte[] resizedImage;
        byte[] imageData;
        TripsheetDocketCarton tripsheetDocketCarton = new TripsheetDocketCarton();
        AutocompleteViewModel autocompleteViewModel = new AutocompleteViewModel();
        private string UndeliveredReason = "";
        public DocketDelivery(TripsheetDocketCarton tripsheetDocketCarton)
        {
            InitializeComponent();
            PopulateStatus();
            this.tripsheetDocketCarton=tripsheetDocketCarton;
            lblDocumentNo.Text = tripsheetDocketCarton.DocumentNo;
            lblDocumentDate.Text= tripsheetDocketCarton.DocumentDate;
            lblpkt.Text = tripsheetDocketCarton.Pkt;
            lblMobileNo.Text =  tripsheetDocketCarton.ConsignorMobileNo;
            lblConsignee.Text = tripsheetDocketCarton.ConsignorName;
            lblAddress.Text = tripsheetDocketCarton.ConsignorAddress;
            PopulateUndelivered();

            lblUndelivered.IsVisible = false;
            PickUndeliveredReason.IsVisible = false;

        }
        private async void PopulateUndelivered()
        {
            await autocompleteViewModel.GetGenerals("42");
            PickUndeliveredReason.ItemsSource = autocompleteViewModel.Generals;
        }
        private void PickUndeliveredReason_SelectedIndexChanged(object sender, EventArgs e)
        {
            var ob = PickUndeliveredReason.SelectedItem as ModelAutoCompleteResult;
            autocompleteViewModel.GeneralId = ob.Value;
            UndeliveredReason = ob.Name;
        }
        private void PickStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            var ob = PickStatus.SelectedItem as DeliveryStatus;
            StatusId = ob.StatusId;
            GrdImage.IsVisible = false;
            lblUndelivered.IsVisible = false;
            PickUndeliveredReason.IsVisible = false;
            if (StatusId =="1")
            {
                GrdImage.IsVisible = true;
            }
            if (StatusId =="-1")
            {
                lblUndelivered.IsVisible = true;
                PickUndeliveredReason.IsVisible = true;
            }
        }
        private void PopulateStatus()
        {
            DeliveryStatus deliveryStatus;
            deliveryStatus = new DeliveryStatus();
            deliveryStatus.StatusId = "1";
            deliveryStatus.Status ="Delivered";
            StatusList.Add(deliveryStatus);

            deliveryStatus = new DeliveryStatus();
            deliveryStatus.StatusId = "-1";
            deliveryStatus.Status ="Undelivered";
            StatusList.Add(deliveryStatus);

            PickStatus.ItemsSource = StatusList;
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

                name = "POD_"+tripsheetDocketCarton.DocumentId.ToString() + "_" + DateTime.Now.ToString("yy_MM_dd_HH_mm_ss") + ".jpg";

                var stream = file.OpenReadAsync().Result;
                using (MemoryStream ms = new MemoryStream())
                {
                    stream.CopyTo(ms);
                    imageData = ms.ToArray();
                }
               // imageData = await ImageResizer.ResizeImage(imageData, 250, 250);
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

            if (imageData == null && StatusId =="1")
            {
                await DisplayAlert("Alert", "Please capture photo", "OK");
                return;
            }
            if(StatusId =="-1")
            {
                if(string.IsNullOrEmpty(autocompleteViewModel.GeneralId))
                {
                    await DisplayAlert("Alert", "Please select Undelivered Reason", "OK");
                    return;
                }
            }
            //autocompleteViewModel.GeneralId

            if (_commonAPI.CheckInternet() == false)
            {
                await DisplayAlert("Alert", "Please Connect Internet", "OK");
            }
            var con = await this.DisplayAlert("Alert!", "Do you want to submit?", "Yes", "No");

            if (!con)
            {
                return;
            }
            string url = _commonAPI.API_URL() + "DocketDelivery";

            var _Client = new HttpClient();

            TripsheetRequest Mainobj = new TripsheetRequest();

            Mainobj.DocumentId = tripsheetDocketCarton.DocumentId;
            Mainobj.DocumentName = name;
            Mainobj.EntryBy =Convert.ToInt32(Application.Current.Properties["LoginUserId"].ToString());
            Mainobj.ImageData  = imageData;
            Mainobj.CompanyId =Application.Current.Properties["CompanyId"].ToString();
            Mainobj.LocationId =Application.Current.Properties["LocationId"].ToString();
            Mainobj.StatusId = StatusId;

            if (string.IsNullOrEmpty(txtRemarks.Text))
            {
                Mainobj.Remarks = "";
            }
            else
            {
                Mainobj.Remarks = txtRemarks.Text;
            }

            if (StatusId =="1")
            {
                UndeliveredReason ="";
            }

            if (string.IsNullOrEmpty(UndeliveredReason))
            {
                UndeliveredReason ="";
            }

            if(UndeliveredReason !="")
            {
                Mainobj.Remarks = Mainobj.Remarks + ", " + UndeliveredReason;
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
                    await DisplayAlert("Alert", jsonResponse.Message, "OK");
                    GrdImage.IsVisible = false;
                    image.Source = null;
                    contentPhoto = null;
                    imageData = null;
                    await Navigation.PopAsync();
                }
                else
                {
                    await DisplayAlert("Alert", jsonResponse.Message, "OK");
                }
            }


        }

    }
}
using Newtonsoft.Json;
using Printing.Classes;
using Printing.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Printing.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class DocketTracking : ContentPage
    {
        CommonAPI _commonAPI = new CommonAPI();
        private ViewCell lastCell;
        private List<DocketList> IList = new List<DocketList>();

        public DocketTracking()
        {
            InitializeComponent();
        }
        private async void btnDownloadPOD_Clicked(object sender, EventArgs e)
        {
            if(IList.Count >0)
            {
                DocketList docketList = IList[0] as DocketList;


                if (docketList != null)
                {
                
                    if(!string.IsNullOrEmpty(docketList.DocumentName))
                    {
                        var fileView = new FileView(docketList);
                        await Navigation.PushAsync(fileView);
                    }
                    else
                    {
                        await DisplayAlert("Alert", "POD not found", "OK");
                    }
                }
            }
            else
            {
                await DisplayAlert("Alert", "POD not found", "OK");
            }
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
                Mainobj.DocumentType = "Tracking";
                Mainobj.LocationId ="";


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
        private void ViewCell_Tapped(object sender, System.EventArgs e)
        {
            if (lastCell != null)
                lastCell.View.BackgroundColor = Color.Transparent;

            var viewCell = (ViewCell)sender;
            if (viewCell.View != null)
            {
                viewCell.View.BackgroundColor = Color.FromHex("#284567");
                lastCell = viewCell;
            }

        }
    }
}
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
    public partial class QuickDocketList : ContentPage
    {
        CommonAPI _commonAPI = new CommonAPI();
        private ViewCell lastCell;
        private List<DocumentList> IList = new List<DocumentList>();

        public QuickDocketList()
        {
            InitializeComponent();
            PRSDetailList();
        }
        private async void PRSDetailList()
        {
            IList.Clear();

            string url = _commonAPI.API_URL() + "PRSList";

            var _Client = new HttpClient();

            TripsheetRequest Mainobj = new TripsheetRequest();
            Mainobj.UserId =Application.Current.Properties["LoginUserId"].ToString();
            Mainobj.LocationId =Application.Current.Properties["LocationId"].ToString();
            Mainobj.CompanyId =Application.Current.Properties["CompanyId"].ToString();
            Mainobj.DocumentType ="QuickDocket";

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
                    IList = jsonResponse.DocumentList;
                    Item_List.ItemsSource = IList;
                }
                else
                {
                    await DisplayAlert("Alert", jsonResponse.Message, "OK");
                }
            }
        }
        private void SearchBar_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(e.NewTextValue))
            {
                Item_List.ItemsSource = IList;
            }
            else
            {
                Item_List.ItemsSource = IList.Where(x => x.DocumentNo.ToLower().StartsWith(e.NewTextValue.ToLower()) || x.DocumentDate.ToLower().StartsWith(e.NewTextValue.ToLower())
                 || x.ConsignorName.ToLower().StartsWith(e.NewTextValue.ToLower())
                 || x.CustomerName.ToLower().StartsWith(e.NewTextValue.ToLower())
                 || x.ConsigneeName.ToLower().StartsWith(e.NewTextValue.ToLower())
                 || x.Pkt.ToString().ToLower().StartsWith(e.NewTextValue.ToLower())
                 || x.Weight.ToString().ToLower().StartsWith(e.NewTextValue.ToLower())
                 || x.Paybas.ToLower().StartsWith(e.NewTextValue.ToLower())
                 || x.TransportMode.ToLower().StartsWith(e.NewTextValue.ToLower()));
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
        public async void OnItemTapped(object o, ItemTappedEventArgs e)
        {
            var dataItem = e.Item as DocumentList;

            if (dataItem != null)
            {
                var frm = new ScanBox_Test(dataItem.DocumentNo);
                await Navigation.PushAsync(frm);
            }
        }
    }
}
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
    public partial class DRSDocketDeliveryList : ContentPage
    {
        CommonAPI _commonAPI = new CommonAPI();
        private ViewCell lastCell;
        private List<TripsheetDocketCarton> IList = new List<TripsheetDocketCarton>();
        static long DocumentId = 0;


        public DRSDocketDeliveryList(long _DocumentId)
        {
            InitializeComponent();
            DocumentId = _DocumentId;
            PRSDetailList(_DocumentId);
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            PRSDetailList(DocumentId);
        }
        private async void PRSDetailList(long DocumentId)
        {
            IList.Clear();

            string url = _commonAPI.API_URL() + "DocketCartonListByPRSId";

            var _Client = new HttpClient();

            TripsheetRequest Mainobj = new TripsheetRequest();
            Mainobj.DocumentId = DocumentId;
            Mainobj.DocumentType ="DRSDocketDelivery";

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
                    IList = jsonResponse.TripsheetDocketCartonList;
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
                 || x.ConsignorName.ToLower().StartsWith(e.NewTextValue.ToLower()));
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
            var dataItem = e.Item as TripsheetDocketCarton;

            if (dataItem != null)
            {
                var frm = new DocketDelivery(dataItem);
                await Navigation.PushAsync(frm);
            }
        }
    }
}
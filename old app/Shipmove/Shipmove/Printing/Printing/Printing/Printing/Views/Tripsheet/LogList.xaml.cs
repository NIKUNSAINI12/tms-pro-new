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

namespace Printing.Views.Tripsheet
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class LogList : ContentPage
	{
        CommonAPI _commonAPI = new CommonAPI();
        private ViewCell lastCell;
        private List<ModelMainApi> IList = new List<ModelMainApi>();
        DocumentList document;
        public LogList (DocumentList documentList)
		{
			InitializeComponent ();
            lblTripsheet.Text="Tripsheet No :- "+ documentList.DocumentNo;
            document = documentList;
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            PopulateList();
        }
        private async void txtCreateLog_Clicked(object sender, EventArgs e)
        {
            var addTripsheet = new AddLog(document);

            await Navigation.PushAsync(addTripsheet);
        }
        private async void PopulateList()
        {
            IList.Clear();

            string url = _commonAPI.API_URL() + "PopulateList";

            var _Client = new HttpClient();

            TripsheetRequest Mainobj = new TripsheetRequest();
            Mainobj.UserId =Application.Current.Properties["LoginUserId"].ToString();
            Mainobj.LocationId =Application.Current.Properties["LocationId"].ToString();
            Mainobj.CompanyId =Application.Current.Properties["CompanyId"].ToString();
            Mainobj.DocumentType ="LogList";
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
                Item_List.ItemsSource = IList.Where(x => x.DocketNo.ToLower().StartsWith(e.NewTextValue.ToLower()) 
                 || x.From.ToLower().StartsWith(e.NewTextValue.ToLower())
                 || x.To.ToLower().StartsWith(e.NewTextValue.ToLower())
                 || x.ConsigneeName.ToLower().StartsWith(e.NewTextValue.ToLower())
                 || x.VehicleNo.ToLower().StartsWith(e.NewTextValue.ToLower())
                 || x.DriverName.ToLower().StartsWith(e.NewTextValue.ToLower())

                 );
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
            var dataItem = e.Item as ModelMainApi;

            if (dataItem != null)
            {
                //var drsScanBox = new LogList(dataItem);

              //  await Navigation.PushAsync(drsScanBox);
            }
        }
    }
}
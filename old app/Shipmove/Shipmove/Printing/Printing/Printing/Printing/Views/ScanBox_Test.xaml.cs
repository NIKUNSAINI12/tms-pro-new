using Newtonsoft.Json;
using Printing.Classes;
using Printing.Models;
using Printing.Services;
using SkiaSharp;
using Syncfusion.Pdf.Barcode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using ZXing;
using ZXing.Net.Mobile.Forms;

namespace Printing.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ScanBox_Test : ContentPage
    {
        public List<TripsheetDocketCarton> lst = new List<TripsheetDocketCarton>();
        CommonAPI _commonAPI = new CommonAPI();
        static int totalBox = 0;
        static int Scaned = 0;
        public ScanBox_Test(string docketNo)
        {
            InitializeComponent();

            if (!string.IsNullOrEmpty(docketNo))
            {
                btnReset.IsEnabled = false;
                txtSearchBar.Text = docketNo;
                SearchDocket();
                grdDocket.IsVisible= false;
                lblHeader.Text ="Docket - "+ docketNo;
            }

        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            txtSearchBar.IsEnabled = true;
            btnSearchManual.IsVisible = true;
            btnSearch.IsVisible = false;

            if (Application.Current.Properties.ContainsKey("ScanningMode"))
            {
                if (Application.Current.Properties["ScanningMode"].ToString() !="")
                {
                    if (Application.Current.Properties["ScanningMode"].ToString() =="Mobile")
                    {
                        txtSearchBar.IsEnabled = false;
                        btnSearchManual.IsVisible = false;
                        btnSearch.IsVisible = true;
                    }
                }
            }

        }
        private async void btnReset_Clicked(object sender, EventArgs e)
        {
            lst.Clear();
            myListView.ItemsSource = null;
            totalBox = 0;
            lblCount.Text="";
            txtSearchBar.Text="";
            lblCount.IsVisible=false;
        }
        private async void btnPrint_Clicked(object sender, EventArgs e)
        {
            try
            {
                IPrintService service = DependencyService.Get<IPrintService>();

                if (!Application.Current.Properties.ContainsKey("Printer"))
                {
                    await DisplayAlert("Alert", "Please choose printer from Printer setup option", "OK");
                    return;
                }

                string selectedDevice = Application.Current.Properties["Printer"].ToString();
                int PaperSize = 4;
                string CompanyName = "SHIP MOVEXPRESS PRIVATE LIMITED";
                foreach (var item in lst)
                {
                    item.TotalBox = totalBox;
                }

                if (lst.Count > 0)
                {
                    await service.BluetoothPrint(selectedDevice, lst, PaperSize, CompanyName);
                }

                foreach (var item in lst)
                {
                    item.Scaned = "Done";
                }
                myListView.ItemsSource = null;
                myListView.ItemsSource = lst;
            }
            catch (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }
        }
        private async void OnSearchButtonPressed(object sender, EventArgs e)
        {
            Button_Clicked(sender, e);
        }
        private async void btnSearch_Clicked(object sender, EventArgs e)
        {
            try
            {
                var scaner = new ZXingScannerPage();
                await Navigation.PushModalAsync(scaner);
                scaner.OnScanResult += async (result) =>
                {
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        await Navigation.PopModalAsync();
                        txtSearchBar.Text = result.Text;
                        Button_Clicked(sender, e);
                    });

                };
            }
            catch(Exception ex)
            {

            }

        }
        private async void Button_Clicked(object sender, EventArgs e)
        {
            SearchDocket();
            ////try
            ////{
            ////    string searchText = txtSearchBar.Text;

            ////    if (searchText == "")
            ////    {
            ////        return;
            ////    }

            ////    if (_commonAPI.CheckInternet() == false)
            ////    {
            ////        await DisplayAlert("Alert", "Please Connect Internet", "OK");
            ////        return;
            ////    }

            ////    myListView.ItemsSource = null;

            ////    string url = _commonAPI.API_URL() + "DocketBarcodeList";
            ////    var _Client = new HttpClient();

            ////    TripsheetRequest Mainobj = new TripsheetRequest();
            ////    Mainobj.DocketNo = searchText;
            ////    Mainobj.DocumentType = "PrintBarcode";

            ////    var json = JsonConvert.SerializeObject(Mainobj);
            ////    HttpContent httpContent = new StringContent(json, Encoding.UTF8, "application/json");

            ////    httpContent.Headers.Add("client-id", Application.Current.Properties["LoginUserID"].ToString());
            ////    httpContent.Headers.Add("client-secret", Application.Current.Properties["LoginUserPassword"].ToString());
            ////    var response = await _Client.PostAsync(url, httpContent);
            ////    if (response.IsSuccessStatusCode)
            ////    {
            ////        var httpResponseBody = await response.Content.ReadAsStringAsync();
            ////        var jsonResponse = JsonConvert.DeserializeObject<DocketCartonListByTripsheetResponse>(httpResponseBody);

            ////        if (jsonResponse.IsSuccess)
            ////        {
            ////            lst = jsonResponse.TripsheetDocketCartonList;
            ////            myListView.ItemsSource = lst;
            ////            totalBox = lst.Count;
            ////            lblCount.Text="Total Box : "+totalBox.ToString()+"    Scaned Box";
            ////            lblCount.IsVisible=true;
            ////        }
            ////        else
            ////        {
            ////            await DisplayAlert("Alert", jsonResponse.Message, "OK");
            ////        }
            ////    }
            ////}
            ////catch
            ////(Exception ex)
            ////{
            ////    await DisplayAlert("Alert", ex.Message, "OK");
            ////}
        }

        private async void SearchDocket()
        {
            string searchText = txtSearchBar.Text;

            if (searchText == "")
            {
                return;
            }

            if (_commonAPI.CheckInternet() == false)
            {
                await DisplayAlert("Alert", "Please Connect Internet", "OK");
                return;
            }
            try
            {
                myListView.ItemsSource = null;

                string url = _commonAPI.API_URL() + "DocketBarcodeList";
                var _Client = new HttpClient();

                TripsheetRequest Mainobj = new TripsheetRequest();
                Mainobj.DocketNo = searchText;
                Mainobj.DocumentType = "PrintBarcode";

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
                        lst = jsonResponse.TripsheetDocketCartonList;
                        myListView.ItemsSource = lst;
                        totalBox = lst.Count;
                        lblCount.Text="Total Box : "+totalBox.ToString()+"    Scaned Box";
                        lblCount.IsVisible=true;
                    }
                    else
                    {
                        await DisplayAlert("Alert", jsonResponse.Message, "OK");
                    }
                }
            }
            catch
            (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }

        }


    }
}
using Java.Util;
using Newtonsoft.Json;
using Printing.Classes;
using Printing.Models;
using Printing.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Xamarin.Essentials;
using ZXing;
using ZXing.Net.Mobile.Forms;

namespace Printing.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PRSScanBox : ContentPage
    {
        DocumentList documentlst;
        CommonAPI _commonAPI = new CommonAPI();
        public List<TripsheetDocketCarton> lst = new List<TripsheetDocketCarton>();
        static int totalBox = 0;
        static int Scaned = 0;
        public PRSScanBox(DocumentList document)
        {
            InitializeComponent();
            documentlst = document;
            lblHeaderTabName.Text = document.DocumentNo;
            lblCount.Text="Total Box    Scaned Box";
            PRSDetailList();

        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            btnScan.IsVisible = false;
            txtScan.IsVisible = true;

            if (Application.Current.Properties.ContainsKey("ScanningMode"))
            {
                if (Application.Current.Properties["ScanningMode"].ToString() !="")
                {
                    if (Application.Current.Properties["ScanningMode"].ToString() =="Mobile")
                    {
                        btnScan.IsVisible = true;
                        txtScan.IsVisible = false;
                    }
                }
            }

            if (txtScan.IsVisible)
            {
                await Task.Run(async () =>
                {
                    await Task.Delay(100);
                    Device.BeginInvokeOnMainThread(async () =>
                    {
                        txtScan.Focus();
                    });
                });
            }
        }
        private async void PRSDetailList()
        {
            lst.Clear();

            string url = _commonAPI.API_URL() + "DocketCartonListByPRSId";

            var _Client = new HttpClient();

            TripsheetRequest Mainobj = new TripsheetRequest();
            Mainobj.DocumentId = documentlst.DocumentId;
            Mainobj.DocumentType ="PRS";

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
                    foreach(var item in jsonResponse.TripsheetDocketCartonList)
                    {
                        item.BarCodeNo  = RemoveBadChars(item.BarCodeNo);
                    }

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
        private async void btnSubmit_Clicked(object sender, EventArgs e)
        {
            int index = 1;

            foreach (var item in lst)
            {
                if (item.IsScaned == false)
                {
                    index= 0;
                    break;
                }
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

            string url = _commonAPI.API_URL() + "DocketCartonListByPRSInsert";

            var _Client = new HttpClient();

            TripsheetRequest Mainobj = new TripsheetRequest();

            Mainobj.DocumentId = documentlst.DocumentId;
            Mainobj.DocumentType = "PRS";
            Mainobj.EntryBy =Convert.ToInt32(Application.Current.Properties["LoginUserId"].ToString());
            Mainobj.TripsheetDocketCartonList = lst;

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
                    await Shell.Current.GoToAsync("//PRSList");
                }
                else
                {
                    await DisplayAlert("Alert", jsonResponse.Message, "OK");
                }
            }
        }
        string RemoveBadChars(string word)
        {
            string txt = "";
            int val = 0;
            for (int i = 0; i<word.Length; i++)
            {
                string c = word.Substring(i, 1);

                txt = txt + CheckChar(c);
            }

            return txt;
        }
        private string CheckChar(string c)
        {
            c = c.ToLower();
            if (c == "a" || c == "b" || c == "c" || c == "d" || c == "e" || c == "f" || c == "g" || c == "h"
                || c == "i" || c == "j" || c == "k" || c == "l" || c == "m" || c == "n" || c == "o" || c == "p"
                || c == "q" || c == "r" || c == "s" || c == "t" || c == "u" || c == "v" || c == "w" || c == "x"
                || c == "y" || c == "z")
            {
                c ="";
            }

            return c;
        }
        private async void scanning()
        {
            try
            {
                bool flag;
                string ErrorMsg = string.Empty;
                int PaperSize = 1;
                flag = false;

                if (txtScan.Text == "")
                {
                    return;
                }

                foreach (var item in lst)
                {
                    if (item.BarCodeNo == txtScan.Text && item.IsScaned == false)
                    {
                        item.Scaned="Done";
                        item.IsScaned=true;
                    }
                }
                myListView.ItemsSource = null;
                myListView.ItemsSource = lst;
                Scaned = 0;

                foreach (var item in lst)
                {
                    if (item.Scaned == "Done" && item.IsScaned == true)
                    {
                        Scaned = Scaned + 1;

                    }
                }

                lblCount.Text="Total Box : "+totalBox.ToString()+"    Scaned Box : "+ Scaned.ToString();

                txtScan.Text="";
                txtScan.Focus();

            }
            catch (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }
        }

        private async void txtScan_TextChanged(object sender, TextChangedEventArgs e)
        {
           scanning();
        }

        private async void btnScan_Clicked(object sender, EventArgs e)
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
                        txtScan.Text =result.Text;
                        scanning();
                    });

                };
            }
            catch (Exception ex)
            {

            }
        }
    }
}
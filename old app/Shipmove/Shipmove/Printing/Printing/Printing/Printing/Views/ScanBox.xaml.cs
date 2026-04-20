using Java.Util;
using Newtonsoft.Json;
using Printing.Classes;
using Printing.Models;
using Printing.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace Printing.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class ScanBox : ContentPage
    {
        CommonAPI _commonAPI = new CommonAPI();
        public List<TripsheetDocketCarton> lst = new List<TripsheetDocketCarton>();
        static int totalBox = 0;
        static int Scaned = 0;
        public ScanBox()
        {
            InitializeComponent();
            lblCount.Text="Total Box    Scaned Box";
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
           // Reset();
        }
        private async void OnSearchButtonPressed(object sender, EventArgs e)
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
                string url = _commonAPI.API_URL() + "DocketCartonListByPRSId";
                var _Client = new HttpClient();

                TripsheetRequest Mainobj = new TripsheetRequest();
                Mainobj.tripsheetNo = searchText;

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
                        txtSearchBar.IsEnabled = false;
                        lblCount.IsVisible=true;
                        txtScan.IsVisible=true;
                        txtScan.Focus();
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

        //private void txtScan_TextChanged(object sender, TextChangedEventArgs e)
        //{
        //    string txt = txtScan.Text;
           
        //    //if (txt == "")
        //    //{
        //    //    txtScan.Focus();
        //    //    return;
        //    //}
        //    //int index = -1;

        //    //foreach(var item in lst)
        //    //{
        //    //    index = index + 1;
        //    //    if(item.BarCodeNo == txt && item.IsScaned == false)
        //    //    {
        //    //        item.IsScaned = true;
        //    //        item.BarCodeNo ="Done";
        //    //        break;
        //    //    }
        //    //}
        //    //  myListView.ItemsSource = null;


        //    //txtScan.Text="";
        //    //txtScan.Focus();
        //}

        private void txtReset_Clicked(object sender, EventArgs e)
        {
            Reset();
        }
        private void Reset()
        {
            lst.Clear();
            myListView.ItemsSource = lst;
            totalBox = lst.Count;
            Scaned = 0;
            lblCount.Text="Total Box : "+totalBox.ToString()+"    Scaned Box : "+ Scaned.ToString();
            txtScan.Text="";
            lblCount.IsVisible=false;
            txtScan.IsVisible=false;
            txtSearchBar.IsEnabled = true;
            txtSearchBar.Focus();
        }

        private async void btnSubmit_Clicked(object sender, EventArgs e)
        {

            bool flag;
            string ErrorMsg = string.Empty;
            int PaperSize = 1;
            string CompanyName = Application.Current.Properties["CompanyName"].ToString();
            flag = false;
            ErrorMsg= "Please select printer in setting menu";

            try
            {
                if (Application.Current.Properties.ContainsKey("Printer"))
                {
                    if (Application.Current.Properties["Printer"].ToString() !="")
                    {
                        flag = true;
                        ErrorMsg= "";
                    }
                }

                if(flag == true)
                {
                    flag = false;
                    ErrorMsg= "Please select paper size in setting menu";

                    if (Application.Current.Properties.ContainsKey("PaperSize"))
                    {
                        if (Application.Current.Properties["PaperSize"].ToString() !="")
                        {
                            flag = true;
                            ErrorMsg= "";

                            if (Application.Current.Properties["PaperSize"].ToString() == "SIZE 60 mm,35 mm")
                            {
                                PaperSize = 1;
                            }
                            else if (Application.Current.Properties["PaperSize"].ToString() == "SIZE 60 mm,60 mm")
                            {
                                PaperSize = 2;
                            }
                        }
                    }
                }


                if (flag == false)
                {
                    await DisplayAlert("Alert", ErrorMsg, "OK");
                    return;
                }

                if (lst.Count==0)
                {
                    await DisplayAlert("Alert", "Carton box has not found", "OK");
                    return;
                }

                if (totalBox != Scaned)
                {
                    await DisplayAlert("Alert", "Total box and Scaned qty is not matched", "OK");
                    return;
                }
                var con = await this.DisplayAlert("Alert!", "Do you want to all print?", "Yes", "No");

                if (!con)
                {
                    return;
                }

                IPrintService service = DependencyService.Get<IPrintService>();

                string selectedDevice = Application.Current.Properties["Printer"].ToString();
                if (lst.Count>0)
                {
                    await service.BluetoothPrint(selectedDevice, lst, PaperSize, CompanyName);
                }

            }
            catch (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }
        }

        private async void txtScan_TextChanged(object sender, TextChangedEventArgs e)
        {

            try
            {


                bool flag;
                string ErrorMsg = string.Empty;
                int PaperSize = 1;
                string CompanyName = Application.Current.Properties["CompanyName"].ToString();
                flag = false;
                ErrorMsg= "Please select printer in setting menu";

                if (Application.Current.Properties.ContainsKey("Printer"))
                {
                    if (Application.Current.Properties["Printer"].ToString() !="")
                    {
                        flag = true;
                        ErrorMsg= "";
                    }
                }

                if (flag == true)
                {
                    flag = false;
                    ErrorMsg= "Please select paper size in setting menu";

                    if (Application.Current.Properties.ContainsKey("PaperSize"))
                    {
                        if (Application.Current.Properties["PaperSize"].ToString() !="")
                        {
                            flag = true;
                            ErrorMsg= "";

                            if (Application.Current.Properties["PaperSize"].ToString() == "SIZE 60 mm,35 mm")
                            {
                                PaperSize = 1;
                            }
                            else if (Application.Current.Properties["PaperSize"].ToString() == "SIZE 60 mm,60 mm")
                            {
                                PaperSize = 2;
                            }
                        }
                    }
                }

                if (flag == false)
                {
                    await DisplayAlert("Alert", ErrorMsg, "OK");
                    return;
                }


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

                        List<TripsheetDocketCarton> lstPrint = new List<TripsheetDocketCarton>();
                        lstPrint.Add(item);

                        IPrintService service = DependencyService.Get<IPrintService>();
                        string selectedDevice = Application.Current.Properties["Printer"].ToString();
                        if (lstPrint.Count>0)
                        {
                            await service.BluetoothPrint(selectedDevice, lstPrint, PaperSize, CompanyName);
                        }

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
                DisplayAlert("Alert", ex.Message, "OK");
            }
        }
    }
}
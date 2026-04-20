using System;
using System.ComponentModel;
using System.Drawing.Imaging;
using System.IO;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using Printing.Services;
using System.Collections.Generic;
using ZXing.OneD;
using Xamarin.Essentials;
using Microcharts;
using SkiaSharp;
using Microcharts.Forms;
using Printing.Classes;
using Printing.Models;
using Newtonsoft.Json;
using System.Net.Http;
using System.Text;
using static Java.Util.Jar.Attributes;

namespace Printing.Views
{
    public partial class AboutPage : ContentPage
    {
        List<ChartEntry> Entries { get; set; }
        CommonAPI _commonAPI = new CommonAPI();
        private ViewCell lastCell;
        private List<ModelMainApi> IList = new List<ModelMainApi>();
        DocumentList document;
        public AboutPage()
        {
            InitializeComponent();
        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            PopulateList();
        }
        private async void PopulateList()
        {
            IList.Clear();
            try
            {
                string url = _commonAPI.API_URL() + "PopulateList";

                var _Client = new HttpClient();

                TripsheetRequest Mainobj = new TripsheetRequest();
                Mainobj.UserId =Application.Current.Properties["LoginUserId"].ToString();
                Mainobj.LocationId =Application.Current.Properties["LocationId"].ToString();
                Mainobj.CompanyId =Application.Current.Properties["CompanyId"].ToString();
                Mainobj.DocumentType ="UserDashboard";

                if (Application.Current.Properties.ContainsKey("IsDriver"))
                {
                    if(Application.Current.Properties["IsDriver"].ToString().ToUpper()=="TRUE")
                    {
                        Mainobj.DocumentType ="DriverDashboard";
                    }
                }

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
                        foreach (var item in jsonResponse.DocumentList)
                        {
                            lblTotal.Text = item.TotalTrip.ToString();
                            lblComplete.Text = item.CompleteTrip.ToString();
                            lblPending.Text = item.PendingTrip.ToString();
                        }
                        GetEntries(jsonResponse.DocumentList);
                        CreateChart();

                    }
                    else
                    {
                        await DisplayAlert("Alert", jsonResponse.Message, "OK");
                    }
                }

            }
            catch (Exception ex)
            {
                await DisplayAlert("Alert", ex.Message, "OK");
            }
        }

        private void CreateChart()
        {
            //var chart = new LineChart
            //{
            //    Entries = Entries,
            //    LineMode = LineMode.Straight,
            //    LineSize = 8,
            //    LabelTextSize = 26,
            //    PointSize = 18,
            //    BackgroundColor = SKColor.Empty,
            //};

            //// Add the chart to the ContentView
            //viewLineChart.Content = new ChartView { Chart = chart };

            var chart1 = new BarChart
            {
                Entries = Entries,
                LabelTextSize = 26,
                PointSize = 18,
                BackgroundColor = SKColor.Empty,
              
            };

            // Add the chart to the ContentView
            viewBarChart.Content = new ChartView { Chart = chart1 };

            //var chart2 = new PieChart
            //{
            //    Entries = Entries,
            //    LabelTextSize = 26,
            //    BackgroundColor = SKColor.Empty,
            //};

            //// Add the chart to the ContentView
            //viewPieChart.Content = new ChartView { Chart = chart2 };

            //var chart3 = new PointChart
            //{
            //    Entries = Entries,
            //    LabelTextSize = 26,
            //    BackgroundColor = SKColor.Empty,
            //};

            //// Add the chart to the ContentView
            //viewPointChart.Content = new ChartView { Chart = chart3 };

            //var chart4 = new DonutChart
            //{
            //    Entries = Entries,
            //    LabelTextSize = 26,
            //    BackgroundColor = SKColor.Empty,
            //};

            //// Add the chart to the ContentView
            //viewDonutChart.Content = new ChartView { Chart = chart4 };

            //var chart5 = new RadarChart
            //{
            //    Entries = Entries,
            //    LabelTextSize = 26,
            //    BackgroundColor = SKColor.Empty,
            //};

            //// Add the chart to the ContentView
            //viewRadarChart.Content = new ChartView { Chart = chart5 };

            //<!--Add a layout to display the chart -->
            //<ContentView x: Name="viewLineChart" HeightRequest="200">
            //    <!--The chart will be added dynamically here -->
            //</ContentView>

            //<ContentView x: Name="viewPieChart" HeightRequest="200">
            //    <!--The chart will be added dynamically here -->
            //</ContentView>

            //<ContentView x: Name="viewPointChart" HeightRequest="200">
            //    <!--The chart will be added dynamically here -->
            //</ContentView>

            //<ContentView x: Name="viewDonutChart" HeightRequest="200">
            //    <!--The chart will be added dynamically here -->
            //</ContentView>

            //<ContentView x: Name="viewRadarChart" HeightRequest="200">
            //    <!--The chart will be added dynamically here -->
            //</ContentView>

        }
        private void GetEntries(List<ModelMainApi> lst)
        {

            if(lst.Count > 0)
            {
                Entries = new List<ChartEntry>
                {
                    new ChartEntry(lst[0].TotalTrip)
                    {
                        Label = "Total",
                        ValueLabel = lst[0].TotalTrip.ToString(),
                        Color = SKColor.Parse("#266489"),
                    },
                    new ChartEntry(lst[0].CompleteTrip)
                    {
                        Label = "Complate",
                        ValueLabel = lst[0].CompleteTrip.ToString(),
                        Color = SKColor.Parse("#c9bbcf"),
                    },

                    new ChartEntry(lst[0].PendingTrip)
                    {
                        Label = "Pending",
                        ValueLabel = lst[0].PendingTrip.ToString(),
                        Color = SKColor.Parse("#fb4d46"),
                    },
                };

            }

        }

        void Prntbutton_Clicked(System.Object sender, System.EventArgs e)
        {
            try
            {
                string content = "-----------CompanyXYZ-----------\n " +
                "                                                \n " +
                "Date : ---------- 2022/6/21 \n " +
                "A/C No: --------- 9859353535353 \n " +
                "A/C Name -------- Samir GC \n " +
                "Name: ----------- Samir GC \n " +
                "Address: -------  Kathmandu,Nepal\n " +
                "Deposit Amt: ---- 434242424 \n " +
                "Collector Code: -- AS244242 \n" +
                "                                                \n " +
                "                                                \n ";
                string fileName = "text.pdf";
                IPrintService service = DependencyService.Get<IPrintService>();
                if (service != null)
                {
                    service.CreatePdf(fileName, content);
                }

            }
            catch (Exception ex)
            {

            }


        }

        private async void btnOPenApp_Clicked(object sender, EventArgs e)
        {
            //await Launcher.OpenAsync("http://maps.google.com/?daddr=San+Francisco,+CA&saddr=Mountain+View");
            double latitude = 37.7749; // Replace with the desired latitude
            double longitude = -122.4194; // Replace with the desired longitude
            string locationName = "San Francisco"; // Replace with the desired location name

            // Open the map app with the specified location
            await Launcher.OpenAsync($"geo:{latitude},{longitude}?q={latitude},{longitude}({locationName})");
        }
    }
}
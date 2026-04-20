using Android.Views;
using Java.Util;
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
using static Android.App.Assist.AssistStructure;

namespace Printing.Views.Tripsheet
{
	[XamlCompilation(XamlCompilationOptions.Compile)]
	public partial class AddLog : ContentPage
	{
		DocumentList document;
        CommonAPI _commonAPI = new CommonAPI();
        public AddLog (DocumentList documentList)
		{
			InitializeComponent ();
            document = documentList;

        }
        private void txtReset_Clicked(object sender, EventArgs e)
        {
            Reset();
        }
        private void Reset()
        {

            txtDocketNo.Text = string.Empty;
            txtFrom.Text = string.Empty;
            txtTo.Text = string.Empty;
            txtConsignee.Text = string.Empty;
            txtEWaybillNo.Text = string.Empty;
            txtInvoiceNo.Text = string.Empty;
            //txtInvoiceValue.Text = string.Empty;
            txtNoOfPackages.Text = string.Empty;
            txtWeight.Text = string.Empty;
            txtDeliveredpkgs.Text = string.Empty;
           // txtStatus.Text = string.Empty;
            txtRemarks.Text = string.Empty;
           // txtTollTaxCharges.Text = string.Empty;
           // txtParkingCharges.Text = string.Empty;
            txtDetentionNightCharges.Text = string.Empty;
            txtUnloadingCharges.Text = string.Empty;
         //   txtSundayHolidayCharges.Text = string.Empty;
        }

        private async void btnSubmit_Clicked(object sender, EventArgs e)
        {

            if (_commonAPI.CheckInternet() == false)
            {
                await DisplayAlert("Alert", "Please Connect Internet", "OK");
                return;
            }
            else if (string.IsNullOrEmpty(txtDocketNo.Text))
            {
                await DisplayAlert("Alert", "Please Enter Docket No", "OK");
                txtDocketNo.Focus();
                return;
            }
           else if (string.IsNullOrEmpty(txtFrom.Text))
            {
               await DisplayAlert("Alert", "Please Enter From", "OK");
                txtFrom.Focus();
                return;
            }
            else if (string.IsNullOrEmpty(txtTo.Text))
            {
                await DisplayAlert("Alert", "Please Enter To", "OK");
                txtTo.Focus();
                return;
            }
            else if (string.IsNullOrEmpty(txtConsignee.Text))
            {
                await DisplayAlert("Alert", "Please Enter Consignee", "OK");
                txtConsignee.Focus();
                return;
            }

            var con = await this.DisplayAlert("Alert!", "Do you want to add log?", "Yes", "No");

            if (!con)
            {
                return;
            }
            string url = _commonAPI.API_URL() + "CreateTripsheetLog";

            var _Client = new HttpClient();
            decimal val;

            ModelMainApi Mainobj = new ModelMainApi();
            Mainobj.CompanyId =Application.Current.Properties["CompanyId"].ToString();
            Mainobj.LocationId =Application.Current.Properties["LocationId"].ToString();
            Mainobj.DocumentId =document.DocumentId;

            Mainobj.DocketNo = txtDocketNo.Text;
            Mainobj.From =txtFrom.Text;
            Mainobj.To =txtTo.Text ;
            Mainobj.ConsigneeName =txtConsignee.Text ;
            Mainobj.EWaybillNo =txtEWaybillNo.Text ;
            Mainobj.InvoiceNo =txtInvoiceNo.Text ;

            //decimal.TryParse(txtInvoiceValue.Text, out val);
            val=0;
            Mainobj.InvoiceValue =val;


            decimal.TryParse(txtNoOfPackages.Text, out val);
            Mainobj.NoOfPackages =val;


            decimal.TryParse(txtWeight.Text, out val);
            Mainobj.Weight =val;

            decimal.TryParse(txtDeliveredpkgs.Text, out val);
            Mainobj.Deliveredpkgs =val;

            Mainobj.Status ="1";//txtStatus.Text ;
            Mainobj.Remarks =txtRemarks.Text ;


            //decimal.TryParse(txtTollTaxCharges.Text, out val);
            val = 0;
            Mainobj.TollTaxCharges =val;
            val =0;
            //decimal.TryParse(txtParkingCharges.Text, out val);
            Mainobj.ParkingCharges =val;


            decimal.TryParse(txtDetentionNightCharges.Text, out val);
            Mainobj.DetentionNightCharges =val;

            decimal.TryParse(txtUnloadingCharges.Text, out val);
            Mainobj.UnloadingCharges =val;

            //decimal.TryParse(txtSundayHolidayCharges.Text, out val);
            val=0;
            Mainobj.SundayHolidayCharges =val;

            Mainobj.EntryBy =Application.Current.Properties["LoginUserId"].ToString();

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
                    await DisplayAlert("Alert", "Record submitted successfully", "OK");
                    Reset();
                    var form = new LogList(document);
                    await Navigation.PushAsync(form);
                }
                else
                {
                    await DisplayAlert("Alert", jsonResponse.Message, "OK");
                }
            }
            else
            {
                await DisplayAlert("Alert", "Error in submission", "OK");
            }

        }
    }
}
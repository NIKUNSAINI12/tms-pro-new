using Newtonsoft.Json;
using Printing.Classes;
using Printing.Models;
using Printing.ViewModels;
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
    public partial class LoginPage : ContentPage
    {
        CommonAPI _commonAPI = new CommonAPI();
        bool IsLogged = false;
        public LoginPage()
        {
            InitializeComponent();
            this.BindingContext = new LoginViewModel();
            txtUserName.Text = string.Empty;
            txtPassword.Text = string.Empty;

            if (Application.Current.Properties.ContainsKey("LoginUserID"))
            {
                getMenuAccess();

                //if(IsLogged)
                //{
                    // Delay for 3 seconds (2000 milliseconds)
                    Device.StartTimer(TimeSpan.FromMilliseconds(3000), () =>
                    {
                        // Return false to stop the timer (set to true if you want to repeat)
                        return false;
                    });

                    Shell.Current.GoToAsync("//AboutPage");
               // }
            }

        }
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            txtUserName.Text = string.Empty;
            txtPassword.Text = string.Empty;
  
            await Task.Run(async () =>
            {
                await Task.Delay(100);
                Device.BeginInvokeOnMainThread(async () =>
                {
                    txtUserName.Focus();
                });
            });
        }
        private async void getMenuAccess()
        {
            IsLogged = false;
            try
            {
                if (_commonAPI.CheckInternet() == false)
                {

                    await DisplayAlert("Alert", "Please Connect Internet", "OK");
                    return;
                }

                if (string.IsNullOrEmpty(Application.Current.Properties["LoginUserID"].ToString()))
                {
                    return;
                }

                string url = _commonAPI.API_URL() + "LoginNew";
                var _Client = new HttpClient();

                ApiLoginDetailRequest Mainobj = new ApiLoginDetailRequest();
                Mainobj.UserName = Application.Current.Properties["LoginUserID"].ToString();
                Mainobj.Password = Application.Current.Properties["LoginUserPassword"].ToString();

                var json = JsonConvert.SerializeObject(Mainobj);
                HttpContent httpContent = new StringContent(json, Encoding.UTF8, "application/json");

                httpContent.Headers.Add("client-id", Application.Current.Properties["LoginUserID"].ToString());
                httpContent.Headers.Add("client-secret", Application.Current.Properties["LoginUserPassword"].ToString());

                var response = await _Client.PostAsync(url, httpContent);
                if (response.IsSuccessStatusCode)
                {
                    var httpResponseBody = await response.Content.ReadAsStringAsync();
                    var jsonResponse = JsonConvert.DeserializeObject<MasterUserDetail>(httpResponseBody);

                    if (jsonResponse.IsSuccess)
                    {
                        if (jsonResponse.Message != "")
                        {
                            ModelMenu modelMenu = jsonResponse.menu;
                            if (modelMenu != null)
                            {
                                addProperties("IsDriver", modelMenu.IsDriver.ToString());
                            }
                            (Shell.Current as AppShell).SetLabel();
                            (Shell.Current as AppShell).SetMenuAccess(modelMenu);

                            IsLogged = true;
                        }
                    }
                    else
                    {
                        // Hide loader after the operation
                        // loader.IsVisible = false;
                        await DisplayAlert("Alert", jsonResponse.Message, "OK");
                        await Shell.Current.GoToAsync("//LoginPage");
                    }
                }
                else
                {
                    await Shell.Current.GoToAsync("//LoginPage");
                }
            }
            catch (System.Exception ex)
            {
                // Hide loader after the operation
                await DisplayAlert("Alert", ex.Message, "OK");
                await Shell.Current.GoToAsync("//LoginPage");
            }

        }
        private async void btnLogin_Clicked(object sender, EventArgs e)
        {

            try
            {
                if (_commonAPI.CheckInternet() == false)
                {
                    await DisplayAlert("Alert", "Please Connect Internet", "OK");
                    return;
                }
                else if (string.IsNullOrEmpty(txtUserName.Text))
                {
                    await DisplayAlert("Alert", "Please enter User Name", "OK");
                    txtUserName.Focus();
                    return;
                }
                else if (string.IsNullOrEmpty(txtPassword.Text))
                {
                    await DisplayAlert("Alert", "Please enter Password", "OK");
                    txtPassword.Focus();
                    return;
                }

                string url = _commonAPI.API_URL() + "LoginNew";
                var _Client = new HttpClient();

                ApiLoginDetailRequest Mainobj = new ApiLoginDetailRequest();
                Mainobj.UserName =txtUserName.Text.Trim();
                Mainobj.Password =txtPassword.Text.Trim();

                var json = JsonConvert.SerializeObject(Mainobj);
                HttpContent httpContent = new StringContent(json, Encoding.UTF8, "application/json");

                httpContent.Headers.Add("client-id", txtUserName.Text.Trim());
                httpContent.Headers.Add("client-secret", txtPassword.Text.Trim());

                var response = await _Client.PostAsync(url, httpContent);

                if (response.IsSuccessStatusCode)
                {
                    var httpResponseBody = await response.Content.ReadAsStringAsync();
                    var jsonResponse = JsonConvert.DeserializeObject<MasterUserDetail>(httpResponseBody);

                    if (jsonResponse.IsSuccess)
                    {
                        if (jsonResponse.Message != "")
                        {
                            //Application.Current.Properties["LoginUserId"] = jsonResponse.UserId;
                            addProperties("LoginUserId", jsonResponse.UserId.ToString());

                           // Application.Current.Properties["LoginUserName"] = jsonResponse.UserName;
                            addProperties("LoginUserName", jsonResponse.UserName.ToString());

                           // Application.Current.Properties["CompanyName"] = jsonResponse.CompanyName;
                            addProperties("CompanyName", jsonResponse.CompanyName.ToString());

                            //Application.Current.Properties["Designation"] = "User";
                            addProperties("Designation", "User");


                            //Application.Current.Properties["LoginUserID"] = txtUserName.Text.Trim();
                            addProperties("LoginUserID", txtUserName.Text.Trim());

                           // Application.Current.Properties["LoginUserPassword"] = txtPassword.Text.Trim();
                            addProperties("LoginUserPassword", txtPassword.Text.Trim());


                            //Application.Current.Properties["LocationId"] = jsonResponse.LocationId;
                            addProperties("LocationId", jsonResponse.LocationId.ToString());

//                            Application.Current.Properties["CompanyId"] = jsonResponse.CompanyId;
                            addProperties("CompanyId", jsonResponse.CompanyId.ToString());

                            ModelMenu modelMenu = jsonResponse.menu;
                            if (modelMenu != null)
                            {
                                addProperties("IsDriver", modelMenu.IsDriver.ToString());
                            }

                            (Shell.Current as AppShell).SetLabel();
                            (Shell.Current as AppShell).SetMenuAccess(modelMenu);

                            await Shell.Current.GoToAsync("//AboutPage");
                        }
                    }
                    else
                    {
                        await DisplayAlert("Alert", jsonResponse.Message, "OK");
                    }
                }
            }
            catch (Exception ex) {
                await DisplayAlert("Alert", ex.Message, "OK");
            }

        }
        private void addProperties(string key, string value)
        {
            // Check if the key already exists, and if not, add it
            if (!Application.Current.Properties.ContainsKey(key))
            {
                Application.Current.Properties[key] = value;
                Application.Current.SavePropertiesAsync(); // Save the changes to persist the modifications
            }
        }


    }
}
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Printing.Classes;
using Printing.Models;
using Xamarin.Forms;

namespace Printing.ViewModels
{
    public class AutocompleteViewModel
    {
        CommonAPI _commonAPI = new CommonAPI();
        public List<ModelAutoCompleteResult> Customers { get; set; } = new List<ModelAutoCompleteResult>();
        public List<ModelAutoCompleteResult> Vehicles { get; set; } = new List<ModelAutoCompleteResult>();
        public List<ModelAutoCompleteResult> Pincodes { get; set; } = new List<ModelAutoCompleteResult>();
        public List<ModelAutoCompleteResult> Citys { get; set; } = new List<ModelAutoCompleteResult>();
        public List<ModelAutoCompleteResult> Locations { get; set; } = new List<ModelAutoCompleteResult>();
        public List<ModelAutoCompleteResult> Paybass { get; set; } = new List<ModelAutoCompleteResult>();
        public List<ModelAutoCompleteResult> Transports { get; set; } = new List<ModelAutoCompleteResult>();
        public List<ModelAutoCompleteResult> Services { get; set; } = new List<ModelAutoCompleteResult>();
        public List<ModelAutoCompleteResult> Generals { get; set; } = new List<ModelAutoCompleteResult>();

        public MasterVehicle Vehicle { get; set; } = new MasterVehicle();
        public ModelPincode modelPincode { get; set; } = new ModelPincode();
        public ModelDocketConfig modelDocketConfig { get; set; } = new ModelDocketConfig();
        public ModelAutoCompleteResult modelCity { get; set; } = new ModelAutoCompleteResult();

        public string CustomerId { get; set; } = string.Empty;
        public string VehicleId { get; set; } = string.Empty;
        public string ConsigneeId { get; set; } = string.Empty;
        public string ConsignorId { get; set; } = string.Empty;
        public string FromLocationId { get; set; } = string.Empty;
        public string ToLocationId { get; set; } = string.Empty;
        public string FromCityId { get; set; } = string.Empty;
        public string ToCityId { get; set; } = string.Empty;
        public string ToPincodeId { get; set; } = string.Empty;
        public string PaybasId { get; set; } = string.Empty;
        public string TransportModeId { get; set; } = string.Empty;
        public string ServiceTypeId { get; set; } = string.Empty;
        public string GeneralId { get; set; } = string.Empty;

        public async Task Reset()
        {
            try
            {
                CustomerId = string.Empty;
                VehicleId = string.Empty;
                ConsigneeId = string.Empty;
                ConsignorId = string.Empty;
                FromLocationId = string.Empty;
                ToLocationId = string.Empty;
                FromCityId = string.Empty;
                ToCityId = string.Empty;
                ToPincodeId = string.Empty;
            }
            catch (Exception ex)
            {
            }
        }

        public async Task GetGenerals(string Id)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = _commonAPI.API_URL() + "GetGenerals";
                    string apiUrl = $"{url}?Id={Id}";
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string content = await response.Content.ReadAsStringAsync();

                        var jsonResponse = JsonConvert.DeserializeObject<List<ModelAutoCompleteResult>>(content);

                        if (jsonResponse != null)
                        {
                            Generals = jsonResponse;
                        }
                        else
                        {
                            Generals.Clear();
                        }

                    }
                    else
                    {
                        Generals.Clear();
                    }
                }

            }
            catch (Exception ex)
            {
                Generals.Clear();
            }
        }
        public async Task GetAutocompletePincodes(string query, string CompanyId)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = _commonAPI.API_URL() + "GetPincodeAutocomplete";
                    string apiUrl = $"{url}?query={query}&CompanyId={CompanyId}";
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string content = await response.Content.ReadAsStringAsync();
                        Pincodes = JsonConvert.DeserializeObject<List<ModelAutoCompleteResult>>(content);

                        foreach (var result in Pincodes)
                        {
                            result.BackgroundColor = Color.White;
                        }
                    }
                    else
                    {
                        Pincodes.Clear();
                    }
                }

            }
            catch (Exception ex)
            {
                Pincodes.Clear();
            }
        }
        public async Task GetAutocompleteCustomers(string query, string CompanyId)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = _commonAPI.API_URL() + "GetCustomerAutocomplete";
                    string apiUrl = $"{url}?query={query}&CompanyId={CompanyId}";
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string content = await response.Content.ReadAsStringAsync();
                        Customers = JsonConvert.DeserializeObject<List<ModelAutoCompleteResult>>(content);

                        foreach (var result in Customers)
                        {
                            result.BackgroundColor = Color.White;
                        }
                    }
                    else
                    {
                        Customers.Clear();
                    }
                }

            }
            catch (Exception ex)
            {
                Customers.Clear();
            }
        }

        public async Task GetAutocompleteVehicles(string query, string locationId)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = _commonAPI.API_URL() + "GetVehicleAutocomplete";
                    string apiUrl = $"{url}?query={query}&locationId={locationId}";
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string content = await response.Content.ReadAsStringAsync();
                        Vehicles = JsonConvert.DeserializeObject<List<ModelAutoCompleteResult>>(content);

                        foreach (var result in Vehicles)
                        {
                            result.BackgroundColor = Color.White;
                        }
                    }
                    else
                    {
                        Vehicles.Clear();
                    }
                }

            }
            catch (Exception ex)
            {
                Vehicles.Clear();
            }
        }
        public async Task GetVehicleGetById(string VehicleId)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = _commonAPI.API_URL() + "GetVehicleGetById";
                    string apiUrl = $"{url}?VehicleId={VehicleId}";
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string content = await response.Content.ReadAsStringAsync();

                        var jsonResponse = JsonConvert.DeserializeObject<DocketCartonListByTripsheetResponse>(content);

                        if (jsonResponse.IsSuccess)
                        {
                            Vehicle = jsonResponse.Vehicle;
                        }
                        else
                        {
                            Vehicle = null;
                        }
                    }
                    else
                    {
                        Vehicle = null;
                    }
                }

            }
            catch (Exception ex)
            {
                Vehicle = null;
            }
        }
        public async Task GetPincodeGetById(string PincodeId)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = _commonAPI.API_URL() + "GetPincodeGetById";
                    string apiUrl = $"{url}?Pincode={PincodeId}";
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string content = await response.Content.ReadAsStringAsync();

                        var jsonResponse = JsonConvert.DeserializeObject<ModelPincode>(content);

                        if (jsonResponse != null)
                        {
                            modelPincode = jsonResponse;
                        }
                        else
                        {
                            modelPincode =null;
                        }

                    }
                    else
                    {
                        modelPincode = null;
                    }
                }

            }
            catch (Exception ex)
            {
                modelPincode = null;
            }
        }
        public async Task GetDocketConfig(string UserId)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = _commonAPI.API_URL() + "GetDocketConfig";
                    string apiUrl = $"{url}?UserId={UserId}";
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string content = await response.Content.ReadAsStringAsync();

                        var jsonResponse = JsonConvert.DeserializeObject<ModelDocketConfig>(content);

                        if (jsonResponse != null)
                        {
                            modelDocketConfig = jsonResponse;
                        }
                        else
                        {
                            modelDocketConfig =null;
                        }

                    }
                    else
                    {
                        modelDocketConfig = null;
                    }
                }

            }
            catch (Exception ex)
            {
                modelDocketConfig = null;
            }
        }

        public async Task GetAutocompleteLocation(string query)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = _commonAPI.API_URL() + "GetLocationAutocomplete";
                    string apiUrl = $"{url}?query={query}";
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string content = await response.Content.ReadAsStringAsync();
                        Locations = JsonConvert.DeserializeObject<List<ModelAutoCompleteResult>>(content);

                        foreach (var result in Locations)
                        {
                            result.BackgroundColor = Color.White;
                        }
                    }
                    else
                    {
                        Locations.Clear();
                    }
                }

            }
            catch (Exception ex)
            {
                Locations.Clear();
            }
        }
        public async Task GetCityAutocomplete(string query)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = _commonAPI.API_URL() + "GetCityAutocomplete";
                    string apiUrl = $"{url}?query={query}";
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string content = await response.Content.ReadAsStringAsync();
                        Citys = JsonConvert.DeserializeObject<List<ModelAutoCompleteResult>>(content);

                        foreach (var result in Citys)
                        {
                            result.BackgroundColor = Color.White;
                        }
                    }
                    else
                    {
                        Citys.Clear();
                    }
                }

            }
            catch (Exception ex)
            {
                Citys.Clear();
            }
        }
        public async Task GetCityListByLocationId(string LocationId)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = _commonAPI.API_URL() + "GetCityListByLocationId";
                    string apiUrl = $"{url}?LocationId={LocationId}";
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string content = await response.Content.ReadAsStringAsync();
                        var CityList = JsonConvert.DeserializeObject<List<ModelAutoCompleteResult>>(content);
                        //modelCity
                        foreach (var result in CityList)
                        {
                            result.BackgroundColor = Color.White;
                            modelCity = result;
                        }
                    }
                    else
                    {
                        modelCity = null;
                    }
                }

            }
            catch (Exception ex)
            {
                modelCity = null;
            }
        }

        public async Task GetCityListByCustomerId(string CustomerId)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = _commonAPI.API_URL() + "GetCityListByCustomerId";
                    string apiUrl = $"{url}?CustomerId={CustomerId}";
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string content = await response.Content.ReadAsStringAsync();
                        var CityList = JsonConvert.DeserializeObject<List<ModelAutoCompleteResult>>(content);

                        foreach (var result in CityList)
                        {
                            result.BackgroundColor = Color.White;
                            modelCity = result;
                        }
                    }
                    else
                    {
                        modelCity = null;
                    }
                }

            }
            catch (Exception ex)
            {
                modelCity = null;
            }
        }

        public async Task GetPaybas(string UserId)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = _commonAPI.API_URL() + "GetPaybas";
                    string apiUrl = $"{url}?UserId={CustomerId}";
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string content = await response.Content.ReadAsStringAsync();
                        Paybass = JsonConvert.DeserializeObject<List<ModelAutoCompleteResult>>(content);

                        foreach (var result in Paybass)
                        {
                            result.BackgroundColor = Color.White;
                        }
                    }
                    else
                    {
                        Paybass.Clear();
                    }
                }

            }
            catch (Exception ex)
            {
                Paybass.Clear();
            }
        }
        public async Task GetTransportMode(string CustomerId)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = _commonAPI.API_URL() + "GetTransportMode";
                    string apiUrl = $"{url}?CustomerId={CustomerId}";
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string content = await response.Content.ReadAsStringAsync();
                        Transports = JsonConvert.DeserializeObject<List<ModelAutoCompleteResult>>(content);

                        foreach (var result in Transports)
                        {
                            result.BackgroundColor = Color.White;
                        }
                    }
                    else
                    {
                        Transports.Clear();
                    }
                }

            }
            catch (Exception ex)
            {
                Transports.Clear();
            }
        }
        public async Task GetServices(string CustomerId)
        {
            try
            {
                using (HttpClient client = new HttpClient())
                {
                    string url = _commonAPI.API_URL() + "GetServices";
                    string apiUrl = $"{url}?CustomerId={CustomerId}";
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string content = await response.Content.ReadAsStringAsync();
                        Services = JsonConvert.DeserializeObject<List<ModelAutoCompleteResult>>(content);

                        foreach (var result in Services)
                        {
                            result.BackgroundColor = Color.White;
                        }
                    }
                    else
                    {
                        Services.Clear();
                    }
                }

            }
            catch (Exception ex)
            {
                Services.Clear();
            }
        }


    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Xamarin.Essentials;
using Xamarin.Forms;
namespace Printing.Classes
{
    public class CommonAPI
    {
        public string API_URL()
        {
            return "http://103.13.97.213/shipmove/api/Docket/";
        }
        public bool CheckInternet()
        {
            bool _rValue = false;

            try
            {
                var current = Connectivity.NetworkAccess;

                if (current == NetworkAccess.Internet)
                {
                    _rValue = true;
                }
                else
                {
                    _rValue = false;
                }
            }
            catch (Exception ex)
            {
                _rValue = false;
            }

            return _rValue;
        }
        public async void TextSpeech(string Speech)
        {
            IEnumerable<Locale> locales = await TextToSpeech.GetLocalesAsync();

            Xamarin.Essentials.TextToSpeech.SpeakAsync(Speech, new SpeechOptions
            {
                Locale = locales.Single(l => l.Name == "Hindi (India)")
            });
        }
        public IEnumerable<Entry> GetAllEntries(VisualElement view)
        {
            var entries = new List<Entry>();

            return entries;
        }

        public void addProperties(string key, string value)
        {
            // Check if the key already exists, and if not, add it
            if(Application.Current.Properties.ContainsKey(key))
            {
                Application.Current.Properties.Remove(key);
            }

            if (!Application.Current.Properties.ContainsKey(key))
            {
                Application.Current.Properties[key] = value;
                Application.Current.SavePropertiesAsync(); // Save the changes to persist the modifications
            }
        }

    }
}

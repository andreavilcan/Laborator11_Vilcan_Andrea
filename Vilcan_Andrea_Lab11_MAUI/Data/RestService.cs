using Newtonsoft.Json;
using System.Text;
using Vilcan_Andrea_Lab11.Models;

namespace Vilcan_Andrea_Lab11_MAUI.Data
{
    public class RestService : IRestService
    {
        HttpClient client;

        // modifici cu host/portul tau (ex: localhost:5013)
        string RestUrl = "http://localhost:5013/api/ShopLists/{0}";

        public List<ShopList> Items { get; private set; }

        public RestService()
        {
            client = new HttpClient();
        }

        public async Task<List<ShopList>> RefreshDataAsync()
        {
            Items = new List<ShopList>();
            Uri uri = new Uri(string.Format(RestUrl, string.Empty));

            try
            {
                HttpResponseMessage response = await client.GetAsync(uri);
                if (response.IsSuccessStatusCode)
                {
                    string content = await response.Content.ReadAsStringAsync();
                    Items = JsonConvert.DeserializeObject<List<ShopList>>(content);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(@"\tERROR {0}", ex.Message);
            }

            return Items;
        }

        public async Task SaveShopListAsync(ShopList item, bool isNewItem = true)
        {
            Uri uri = new Uri(string.Format(RestUrl, string.Empty));

            try
            {
                string json = JsonConvert.SerializeObject(item);
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response;
                if (isNewItem)
                    response = await client.PostAsync(uri, content);
                else
                    response = await client.PutAsync(uri, content);

                if (response.IsSuccessStatusCode)
                    Console.WriteLine(@"\tShopList successfully saved.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(@"\tERROR {0}", ex.Message);
            }
        }

        public async Task DeleteShopListAsync(int id)
        {
            Uri uri = new Uri(string.Format(RestUrl, id));

            try
            {
                HttpResponseMessage response = await client.DeleteAsync(uri);
                if (response.IsSuccessStatusCode)
                    Console.WriteLine(@"\tShopList successfully deleted.");
            }
            catch (Exception ex)
            {
                Console.WriteLine(@"\tERROR {0}", ex.Message);
            }
        }
    }
}

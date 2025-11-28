using Newtonsoft.Json;
using System.Net.Http;
using System.Text;

namespace APIRESTFULL.Controllers
{
    public static class PersonasController
    {
        static string baseUrl = "https://192.168.101.6/crud-php/";

        // CREATE
        public static async Task<Models.Msg> CreatePerson(Models.Personas p)
        {
            return await SendRequest<Models.Msg>("PostPersons.php", HttpMethod.Post, p);
        }

        // READ
        public static async Task<List<Models.Personas>> GetPersons()
        {
            using HttpClient client = new HttpClient();
            var json = await client.GetStringAsync(baseUrl + "GetPersons.php");
            return JsonConvert.DeserializeObject<List<Models.Personas>>(json);
        }

        // UPDATE
        public static async Task<Models.Msg> UpdatePerson(Models.Personas p)
        {
            return await SendRequest<Models.Msg>("UpdatePersons.php", HttpMethod.Put, p);
        }

        // DELETE
        public static async Task<Models.Msg> DeletePerson(int id)
        {
            var body = new { id = id };
            return await SendRequest<Models.Msg>("DeletePersons.php", HttpMethod.Delete, body);
        }

        private static async Task<T> SendRequest<T>(string url, HttpMethod method, object data)
        {
            var json = JsonConvert.SerializeObject(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            using HttpClient client = new HttpClient();
            var req = new HttpRequestMessage(method, baseUrl + url);
            req.Content = content;

            var res = await client.SendAsync(req);
            var result = await res.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<T>(result);
        }
    }
}

using Openmeteo_Wpf.Model;
using System.Net.Http;
using System.Net.Http.Json;

namespace Openmeteo_Wpf.Services
{
    internal static class HetnaposService
    {
        public static HttpClient client = new HttpClient();
        public static async Task<Hetnapos> GetHetnapos(String url)
        {
            Hetnapos data = await client.GetFromJsonAsync<Hetnapos>(url);
            return data;
        }
    }
}
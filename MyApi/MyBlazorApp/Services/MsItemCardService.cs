using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using MyApi.Models;
using MyBlazorApp.Shared;

public class MsItemCardService
{
    private readonly HttpClient _httpClient;

    public MsItemCardService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<MsItemCard[]> GetMsItemCards()
    {
        return await _httpClient.GetFromJsonAsync<MsItemCard[]>("api/MsItemCards");
    }

    public async Task<MsItemCard> GetMsItemCard(int id)
    {
        return await _httpClient.GetFromJsonAsync<MsItemCard>($"api/MsItemCards/{id}");
    }

    public async Task<HttpResponseMessage> CreateMsItemCard(MsItemCard msItemCard)
    {
        return await _httpClient.PostAsJsonAsync("api/MsItemCards", msItemCard);
    }

    public async Task<HttpResponseMessage> UpdateMsItemCard(int id, MsItemCard msItemCard)
    {
        return await _httpClient.PutAsJsonAsync($"api/MsItemCards/{id}", msItemCard);
    }

    public async Task<HttpResponseMessage> DeleteMsItemCard(int id)
    {
        return await _httpClient.DeleteAsync($"api/MsItemCards/{id}");
    }
}

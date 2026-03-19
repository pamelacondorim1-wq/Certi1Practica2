using CitizenRegistryApi.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;

namespace CitizenRegistryApi.Services;

public class PersonalAssetService
{
    private readonly IConfiguration _configuration;
    private readonly HttpClient _httpClient;

    public PersonalAssetService(IConfiguration configuration)
    {
        _configuration = configuration;
        _httpClient = new HttpClient();
    }

    public async Task<List<ExternalObject>> GetObjectsAsync()
    {
        var baseUrl = _configuration["ExternalApi:BaseUrl"];

        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            throw new InvalidOperationException("La URL de la API externa no está configurada.");
        }

        var response = await _httpClient.GetAsync(baseUrl);

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception("No se pudo obtener la lista de objetos desde la API externa.");
        }

        var content = await response.Content.ReadAsStringAsync();

        var objects = JsonConvert.DeserializeObject<List<ExternalObject>>(content);

        return objects ?? new List<ExternalObject>();
    }

    public async Task<string> GetRandomAssetNameAsync()
    {
        var objects = await GetObjectsAsync();

        if (objects.Count == 0)
        {
            throw new Exception("La API externa no devolvió objetos.");
        }

        var random = new Random();
        var selectedObject = objects[random.Next(objects.Count)];

        return selectedObject.Name;
    }
}
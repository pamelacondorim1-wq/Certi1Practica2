using CitizenRegistryApi.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using Serilog;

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
            Log.Error("La URL de la API externa no está configurada.");
            throw new InvalidOperationException("La URL de la API externa no está configurada.");
        }

        Log.Information("Consultando API externa para obtener objetos personales.");

        var response = await _httpClient.GetAsync(baseUrl);

        if (!response.IsSuccessStatusCode)
        {
            Log.Error("La API externa devolvió un código no exitoso: {StatusCode}", response.StatusCode);
            throw new Exception("No se pudo obtener la lista de objetos desde la API externa.");
        }

        var content = await response.Content.ReadAsStringAsync();
        var objects = JsonConvert.DeserializeObject<List<ExternalObject>>(content);

        if (objects == null)
        {
            Log.Error("No se pudo deserializar la respuesta de la API externa.");
            return new List<ExternalObject>();
        }

        Log.Information("La API externa devolvió {Cantidad} objetos.", objects.Count);

        return objects;
    }

    public async Task<string> GetRandomAssetNameAsync()
    {
        var objects = await GetObjectsAsync();

        if (objects.Count == 0)
        {
            Log.Error("La API externa no devolvió objetos para asignar un activo personal.");
            throw new Exception("La API externa no devolvió objetos.");
        }

        var random = new Random();
        var selectedObject = objects[random.Next(objects.Count)];

        Log.Debug("Activo personal seleccionado: {AssetName}", selectedObject.Name);

        return selectedObject.Name;
    }
}
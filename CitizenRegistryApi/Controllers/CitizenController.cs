using CitizenRegistryApi.Dtos;
using CitizenRegistryApi.Models;
using CitizenRegistryApi.Services;
using CitizenRegistryApi.Utils;
using Microsoft.AspNetCore.Mvc;
using Serilog;

namespace CitizenRegistryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CitizenController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly string _csvPath;

    public CitizenController(IConfiguration configuration)
    {
        _configuration = configuration;

        _csvPath = _configuration["Data:Location"] ?? string.Empty;

        if (string.IsNullOrWhiteSpace(_csvPath))
        {
            throw new InvalidOperationException("La ruta del archivo CSV no está configurada.");
        }
    }

    [HttpGet]
    public ActionResult<List<Citizen>> GetAll()
    {
        try
        {
            var citizens = CsvHelper.ReadCitizens(_csvPath);
            Log.Information("Se obtuvieron {Cantidad} ciudadanos.", citizens.Count);
            return Ok(citizens);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ocurrió un error al obtener los ciudadanos.");
            return StatusCode(500, $"Ocurrió un error al obtener los ciudadanos: {ex.Message}");
        }
    }

    [HttpGet("{ci}")]
    public ActionResult<Citizen> GetByCi(string ci)
    {
        try
        {
            var citizens = CsvHelper.ReadCitizens(_csvPath);
            var citizen = citizens.Find(c => c.CI == ci);

            if (citizen == null)
            {
                Log.Warning("No se encontró un ciudadano con CI {CI}.", ci);
                return NotFound("Ciudadano no encontrado.");
            }

            Log.Information("Se obtuvo el ciudadano con CI {CI}.", ci);
            return Ok(citizen);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ocurrió un error al buscar el ciudadano con CI {CI}.", ci);
            return StatusCode(500, $"Ocurrió un error al buscar el ciudadano: {ex.Message}");
        }
    }

    [HttpPost]
    public async Task<ActionResult<Citizen>> Create([FromBody] CreateCitizenDto data)
    {
        try
        {
            var citizens = CsvHelper.ReadCitizens(_csvPath);
            var existingCitizen = citizens.Find(c => c.CI == data.CI);

            if (existingCitizen != null)
            {
                Log.Warning("Intento de crear ciudadano duplicado con CI {CI}.", data.CI);
                return BadRequest("Ya existe un ciudadano con ese CI.");
            }

            var personalAssetService = new PersonalAssetService(_configuration);

            var citizen = new Citizen
            {
                FirstName = data.FirstName,
                LastName = data.LastName,
                CI = data.CI,
                BloodGroup = BloodGroupHelper.GetRandomBloodGroup(),
                PersonalAsset = await personalAssetService.GetRandomAssetNameAsync()
            };

            citizens.Add(citizen);
            CsvHelper.WriteCitizens(_csvPath, citizens);

            Log.Information(
                "Se creó un ciudadano con CI {CI}, grupo sanguíneo {BloodGroup} y activo personal {PersonalAsset}.",
                citizen.CI,
                citizen.BloodGroup,
                citizen.PersonalAsset
            );

            return Ok(citizen);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ocurrió un error al crear el ciudadano con CI {CI}.", data.CI);
            return StatusCode(500, $"Ocurrió un error al crear el ciudadano: {ex.Message}");
        }
    }

    [HttpPut("{ci}")]
    public ActionResult<Citizen> Update(string ci, [FromBody] UpdateCitizenDto data)
    {
        try
        {
            var citizens = CsvHelper.ReadCitizens(_csvPath);
            var citizen = citizens.Find(c => c.CI == ci);

            if (citizen == null)
            {
                Log.Warning("No se encontró un ciudadano para actualizar con CI {CI}.", ci);
                return NotFound("Ciudadano no encontrado.");
            }

            citizen.FirstName = data.FirstName;
            citizen.LastName = data.LastName;

            CsvHelper.WriteCitizens(_csvPath, citizens);

            Log.Information("Se actualizó el ciudadano con CI {CI}.", ci);

            return Ok(citizen);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ocurrió un error al actualizar el ciudadano con CI {CI}.", ci);
            return StatusCode(500, $"Ocurrió un error al actualizar el ciudadano: {ex.Message}");
        }
    }

    [HttpDelete("{ci}")]
    public ActionResult<Citizen> Delete(string ci)
    {
        try
        {
            var citizens = CsvHelper.ReadCitizens(_csvPath);
            var citizen = citizens.Find(c => c.CI == ci);

            if (citizen == null)
            {
                Log.Warning("No se encontró un ciudadano para eliminar con CI {CI}.", ci);
                return NotFound("Ciudadano no encontrado.");
            }

            citizens.Remove(citizen);
            CsvHelper.WriteCitizens(_csvPath, citizens);

            Log.Information("Se eliminó el ciudadano con CI {CI}.", ci);

            return Ok(citizen);
        }
        catch (Exception ex)
        {
            Log.Error(ex, "Ocurrió un error al eliminar el ciudadano con CI {CI}.", ci);
            return StatusCode(500, $"Ocurrió un error al eliminar el ciudadano: {ex.Message}");
        }
    }
}
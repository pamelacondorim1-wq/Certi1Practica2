using CitizenRegistryApi.Dtos;
using CitizenRegistryApi.Models;
using CitizenRegistryApi.Services;
using CitizenRegistryApi.Utils;
using Microsoft.AspNetCore.Mvc;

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
        var citizens = CsvHelper.ReadCitizens(_csvPath);
        return Ok(citizens);
    }

    [HttpGet("{ci}")]
    public ActionResult<Citizen> GetByCi(string ci)
    {
        var citizens = CsvHelper.ReadCitizens(_csvPath);
        var citizen = citizens.Find(c => c.CI == ci);

        if (citizen == null)
        {
            return NotFound("Ciudadano no encontrado.");
        }

        return Ok(citizen);
    }

    [HttpPost]
    public async Task<ActionResult<Citizen>> Create([FromBody] CreateCitizenDto data)
    {
        var citizens = CsvHelper.ReadCitizens(_csvPath);

        var existingCitizen = citizens.Find(c => c.CI == data.CI);

        if (existingCitizen != null)
        {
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

        return Ok(citizen);
    }

    [HttpPut("{ci}")]
    public ActionResult<Citizen> Update(string ci, [FromBody] UpdateCitizenDto data)
    {
        var citizens = CsvHelper.ReadCitizens(_csvPath);
        var citizen = citizens.Find(c => c.CI == ci);

        if (citizen == null)
        {
            return NotFound("Ciudadano no encontrado.");
        }

        citizen.FirstName = data.FirstName;
        citizen.LastName = data.LastName;

        CsvHelper.WriteCitizens(_csvPath, citizens);

        return Ok(citizen);
    }

    [HttpDelete("{ci}")]
    public ActionResult<Citizen> Delete(string ci)
    {
        var citizens = CsvHelper.ReadCitizens(_csvPath);
        var citizen = citizens.Find(c => c.CI == ci);

        if (citizen == null)
        {
            return NotFound("Ciudadano no encontrado.");
        }

        citizens.Remove(citizen);
        CsvHelper.WriteCitizens(_csvPath, citizens);

        return Ok(citizen);
    }
}
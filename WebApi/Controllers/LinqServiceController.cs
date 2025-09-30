using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("[controller]")]
public class LinqServiceController : Controller
{
    private LinqService service;

    public LinqServiceController(LinqService service)
    {
        this.service = service;
    }
    
    //1
    [HttpGet("get-all-in-three-million")]
    public async Task<IActionResult> GetAllInThreeMillion()
    {
        return Ok(await service.GetAllInThreeMillion());
    }
    
    //2
    [HttpGet("count-people")]
    public async Task<IActionResult> CountPeople()
    {
        return Ok(await service.CountPeople());
    }
    
    //3
    [HttpGet("get-higher-then-avg")]
    public async Task<IActionResult> GetHigherThenAvg()
    {
        return Ok(await service.GetHigherThenAvg());
    }
    
    //4
    [HttpGet("get-empty")]
    public async Task<IActionResult> GetEmpty()
    {
        return Ok(await service.GetEmpty());
    }
    
    //5
    [HttpGet("get-max-population")]
    public async Task<IActionResult> GetMaxPopulation()
    {
        return Ok(await service.GetMaxPopulation());
    }
    
    //6
    [HttpGet("get-people-with-city")]
    public async Task<IActionResult> GetPeopleWithCity()
    {
        return Ok(await service.GetPeopleWithCity());
    }
    
    //7
    [HttpGet("get-cities-with-Dilnoza")]
    public async Task<IActionResult> GetCitiesWithDilnoza()
    {
        return Ok(await service.GetCitiesWithDilnoza());
    }
    
    //8
    [HttpGet("get-oldest-in-city")]
    public async Task<IActionResult> GetOldestInCity()
    {
        return Ok(await service.GetOldestInCity());
    }
    
    //9_1
    [HttpGet("get-person-by-city")]
    public async Task<IActionResult> GetPersonByCity(string? cityName)
    {
        return Ok(await service.GetPersonByCity(cityName));
    }
    
    //9_2
    [HttpGet("get-youngest-in-country")]
    public async Task<IActionResult> GetYoungestInCountry()
    {
        return Ok(await service.GetYoungestInCountry());
    }
    
    //10
    [HttpGet("get-by-age")]
    public async Task<IActionResult> GetByAge(int? minAge, int? maxAge)
    {
        return Ok(service.GetByAge(minAge, maxAge));
    }
}
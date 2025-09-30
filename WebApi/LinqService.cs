using Microsoft.EntityFrameworkCore;
using WebApi.Dtos.City;
using WebApi.Dtos.Country;
using WebApi.Dtos.Person;
using WebApi.Entities;

namespace WebApi;

public class LinqService
{
    private AppDbContext context;

    public LinqService(AppDbContext context)
    {
        this.context = context;
    }
    
    //1
    public async Task<List<GetPersonDto>> GetAllInThreeMillion()
    {
        return await context.People
            .Where(person => person.City.Population >= 3000000)
            .Select(person => new GetPersonDto()
            {
                Age = person.Age,
                CityId = person.CityId,
                Id = person.Id,
                Name = person.Name
            }).ToListAsync();
    }
    
    //2
    public async Task<List<PeopleCountDto>> CountPeople()
    {
        return await context.Cities
            .Select(city => new PeopleCountDto()
            {
                City = city,
                NumberOfPeople = city.People.Count
            }).ToListAsync();
    }
    
    //3
    public async Task<List<GetCityDto>> GetHigherThenAvg()
    {
        return await context.Cities
            .Where(city => city.Population > context.Cities.Where(city1 => city1.CountryId == city.CountryId).Sum(city1 => city1.Population) 
                                            / context.Cities.Count(city1 => city1.CountryId == city.CountryId)
            )
            .Select(city => new GetCityDto()
            {
                Id = city.Id,
                Name = city.Name,
                Population = city.Population,
                CountryId = city.CountryId
            }).ToListAsync();
    }
    
    //4
    public async Task<List<GetCityDto>> GetEmpty()
    {
        return await context.Cities
            .Where(city => city.People.Count == 0)
            .Select(city => new GetCityDto()
            {
                Id = city.Id,
                Name = city.Name,
                Population = city.Population,
                CountryId = city.CountryId
            }).ToListAsync();
    }
    
    //5
    public async Task<List<HighestPopulationDto>> GetMaxPopulation()
    {
        return await context.Countries
            .Select(country => new HighestPopulationDto()
            {
                Country = country,
                City = context.Cities
                    .Where(city => city.CountryId == country.Id)
                    .MaxBy(city => city.Population),
            }).ToListAsync();
    }
    
    //6
    public async Task<List<PersonWithCity>> GetPeopleWithCity()
    {
        return await context.People
            .Select(person => new PersonWithCity()
            {
                Id = person.Id,
                Name = person.Name,
                Age = person.Age,
                CityName = person.City.Name,
                CountryName = person.City.Country.Name
            }).ToListAsync();
    }
    
    //7
    public async Task<List<GetCityDto>> GetCitiesWithDilnoza()
    {
        return await context.Cities
            .Where(city => city.People.Any(person => person.Name == "Dilnoza"))
            .Select(city => new GetCityDto()
            {
                Id = city.Id,
                Name = city.Name,
                Population = city.Population,
                CountryId = city.CountryId
            }).ToListAsync();
    }
    
    //8
    public async Task<List<OldestInCity>> GetOldestInCity()
    {
        return await context.Cities
            .Select(city => new OldestInCity()
            {
                City = city,
                Person = context.People
                    .Where(person => person.CityId == city.Id)
                    .MaxBy(person => person.Age)
            }).ToListAsync();
    }
    
    //9_1
    public async Task<List<GetPersonDto>> GetPersonByCity(string? cityName)
    {
        var query = context.People.AsQueryable();

        if (cityName != null)
        {
            query = query.Where(person => person.City.Name == cityName);
        }
        
        return await query
            .Select(person => new GetPersonDto()
            {
                Age = person.Age,
                CityId = person.CityId,
                Id = person.Id,
                Name = person.Name
            }).ToListAsync();
    }
    
    //9_2
    public async Task<List<YoungestInCountry>> GetYoungestInCountry()
    {
        return await context.Countries
            .Select(country => new YoungestInCountry()
            {
                Country = country,
                Person = context.People
                    .Where(person => person.City.CountryId == country.Id)
                    .MinBy(person => person.Age)
            }).ToListAsync();
    }
    
    //10
    public AgeRangeDto GetByAge(int? minAge, int? maxAge)
    {
        var query = context.People.AsQueryable();
        
        if (minAge > 0)
        {
            query = query.Where(person => person.Age >= minAge);
        }
        if (maxAge > 0)
        {
            query = query.Where(person => person.Age <= maxAge);
        }

        return query
            .GroupBy(person => person.City)
            .Select(grouping => new AgeRangeDto()
            {
                City = grouping.Key,
                NumOfPeople = grouping.Count()
            }).ToList().MaxBy(dto => dto.NumOfPeople);
    }
}
namespace WebApi.Dtos.City;

public class GetCityDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int Population { get; set; }

    public int CountryId { get; set; }
}
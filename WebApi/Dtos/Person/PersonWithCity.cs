namespace WebApi.Dtos.Person;

public class PersonWithCity
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int Age { get; set; }
    public string CityName { get; set; }
    public string CountryName { get; set; }
}
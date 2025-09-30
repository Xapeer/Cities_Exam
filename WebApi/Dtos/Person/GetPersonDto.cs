namespace WebApi.Dtos.Person;

public class GetPersonDto
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public int Age { get; set; }

    public int CityId { get; set; }
}
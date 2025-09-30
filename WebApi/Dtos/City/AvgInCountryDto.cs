namespace WebApi.Dtos.City;

public class AvgInCountryDto
{
    public Entities.Country Country { get; set; }
    public int AvgNumOfPeople { get; set; }
}
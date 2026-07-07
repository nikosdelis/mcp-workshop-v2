namespace DogShelter.Api;

public enum DogSize { Small, Medium, Large }

public enum DogStatus { Available, Adopted }

public class Dog
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public required string Breed { get; set; }
    public int AgeYears { get; set; }
    public DogSize Size { get; set; }
    public string[] Traits { get; set; } = [];
    public required string Description { get; set; }
    public DogStatus Status { get; set; } = DogStatus.Available;
    public DateOnly IntakeDate { get; set; }
}

public class Adoption
{
    public int Id { get; set; }
    public int DogId { get; set; }
    public required string AdopterName { get; set; }
    public DateOnly Date { get; set; }
}

public record NewDogRequest(string Name, string Breed, int AgeYears, DogSize Size, string[] Traits, string Description);

public record AdoptionRequest(int DogId, string AdopterName);

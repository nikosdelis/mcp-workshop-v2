using System.Text.Json.Serialization;
using DogShelter.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddSingleton<ShelterData>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
    options.SwaggerDoc("v1", new()
    {
        Title = "Tierheim Wuffhausen API",
        Version = "v1",
        Description = "A perfectly ordinary REST API for a dog shelter. It has no idea AI agents exist."
    }));

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();

// GET /dogs — list all dogs, optionally filtered
app.MapGet("/dogs", (ShelterData data, DogStatus? status, DogSize? size, string? trait) =>
{
    var dogs = data.Dogs.AsEnumerable();
    if (status is not null) dogs = dogs.Where(d => d.Status == status);
    if (size is not null) dogs = dogs.Where(d => d.Size == size);
    if (trait is not null) dogs = dogs.Where(d => d.Traits.Contains(trait, StringComparer.OrdinalIgnoreCase));
    return Results.Ok(dogs);
})
.WithSummary("List dogs, optionally filtered by status, size or trait")
.WithTags("Dogs");

// GET /dogs/{id} — single dog
app.MapGet("/dogs/{id:int}", (ShelterData data, int id) =>
{
    var dog = data.Dogs.FirstOrDefault(d => d.Id == id);
    return dog is null ? Results.NotFound() : Results.Ok(dog);
})
.WithSummary("Get one dog by id")
.WithTags("Dogs");

// POST /dogs — register a new dog at the shelter
app.MapPost("/dogs", (ShelterData data, NewDogRequest request) =>
{
    var dog = new Dog
    {
        Id = data.NextDogId(),
        Name = request.Name,
        Breed = request.Breed,
        AgeYears = request.AgeYears,
        Size = request.Size,
        Traits = request.Traits,
        Description = request.Description,
        IntakeDate = DateOnly.FromDateTime(DateTime.Today)
    };
    data.Dogs.Add(dog);
    return Results.Created($"/dogs/{dog.Id}", dog);
})
.WithSummary("Register a new dog at the shelter")
.WithTags("Dogs");

// POST /adoptions — adopt a dog
app.MapPost("/adoptions", (ShelterData data, AdoptionRequest request) =>
{
    var dog = data.Dogs.FirstOrDefault(d => d.Id == request.DogId);
    if (dog is null) return Results.NotFound();
    if (dog.Status == DogStatus.Adopted) return Results.Conflict();

    dog.Status = DogStatus.Adopted;
    var adoption = new Adoption
    {
        Id = data.NextAdoptionId(),
        DogId = dog.Id,
        AdopterName = request.AdopterName,
        Date = DateOnly.FromDateTime(DateTime.Today)
    };
    data.Adoptions.Add(adoption);
    return Results.Created($"/adoptions/{adoption.Id}", adoption);
})
.WithSummary("Adopt a dog")
.WithTags("Adoptions");

// GET /stats — shelter statistics
app.MapGet("/stats", (ShelterData data) =>
{
    var available = data.Dogs.Where(d => d.Status == DogStatus.Available).ToList();
    var longestResident = available.OrderBy(d => d.IntakeDate).FirstOrDefault();
    return Results.Ok(new
    {
        TotalDogs = data.Dogs.Count,
        Available = available.Count,
        Adopted = data.Dogs.Count(d => d.Status == DogStatus.Adopted),
        LongestResident = longestResident is null ? null : new
        {
            longestResident.Id,
            longestResident.Name,
            longestResident.IntakeDate,
            DaysInShelter = DateOnly.FromDateTime(DateTime.Today).DayNumber - longestResident.IntakeDate.DayNumber
        },
        ByBreed = data.Dogs.GroupBy(d => d.Breed).ToDictionary(g => g.Key, g => g.Count())
    });
})
.WithSummary("Shelter statistics")
.WithTags("Stats");

app.Run();

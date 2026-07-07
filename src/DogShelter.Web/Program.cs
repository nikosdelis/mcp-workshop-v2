using DogShelter.Web.Components;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents();

// When started via the Aspire AppHost, ShelterApiUrl is injected; standalone it falls back to the fixed port.
builder.Services.AddHttpClient("shelter", client =>
    client.BaseAddress = new Uri(builder.Configuration["ShelterApiUrl"] ?? "http://localhost:5199"));

var app = builder.Build();

app.UseAntiforgery();
app.MapRazorComponents<App>();

app.Run();

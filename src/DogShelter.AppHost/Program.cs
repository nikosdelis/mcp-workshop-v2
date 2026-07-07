var builder = DistributedApplication.CreateBuilder(args);

// Endpoints are unproxied so both apps keep their fixed launchSettings ports:
// the MCP server (from M2 on) expects the API at http://localhost:5199.
var api = builder.AddProject<Projects.DogShelter_Api>("api")
    .WithEndpoint("http", e => e.IsProxied = false);

builder.AddProject<Projects.DogShelter_Web>("web")
    .WithEndpoint("http", e => e.IsProxied = false)
    .WithEnvironment("ShelterApiUrl", api.GetEndpoint("http"))
    .WaitFor(api);

builder.Build().Run();

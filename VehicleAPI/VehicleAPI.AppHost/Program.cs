var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.VehicleAPI>("VehicleAPI");

builder.Build().Run();

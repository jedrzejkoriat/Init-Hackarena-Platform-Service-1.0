var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.InIT_backend_02_HackArena>("init-backend-02-hackarena");

builder.Build().Run();

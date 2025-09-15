var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.RestApiDemo>("restapidemo");

builder.Build().Run();

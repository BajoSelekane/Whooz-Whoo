var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.App_WebApi>("app-webapi");

builder.Build().Run();

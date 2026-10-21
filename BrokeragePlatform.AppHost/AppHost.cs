var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.BrokeragePlatform_Api>("brokerageplatform-api");

builder.Build().Run();

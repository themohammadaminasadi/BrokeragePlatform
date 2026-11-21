var builder = DistributedApplication.CreateBuilder(args);

builder.AddProject<Projects.BrokeragePlatform_Api>("brokerageplatform-api");

builder.AddProject<Projects.BrokeragePlatform_OMS_Api>("brokerageplatform-oms-api");

builder.AddProject<Projects.BrokeragePlatform_MarketSimulator_Api>("brokerageplatform-marketsimulator-api");

builder.Build().Run();

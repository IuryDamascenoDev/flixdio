using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services
    .Configure<KestrelServerOptions>(options =>
    {
        options.Limits.MaxRequestBodySize = 104857600;
    });

builder.Services.AddSingleton(s =>
{
    string connectionString = Environment.GetEnvironmentVariable("CosmosDbConnectionString");
    return new CosmosClient(connectionString);
});

builder.Build().Run();

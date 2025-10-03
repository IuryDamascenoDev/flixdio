using flixdio.model;
using Microsoft.AspNetCore.Http;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace flixdio;

public class fnFilterDatabase
{
    private readonly ILogger<fnFilterDatabase> _logger;
    private readonly CosmosClient _cosmosClient;

    public fnFilterDatabase(ILogger<fnFilterDatabase> logger, CosmosClient cosmosClient)
    {
        _logger = logger;
        _cosmosClient = cosmosClient;
    }

    [Function("fnFilterDatabase")]
    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequestData req)
    {
        _logger.LogInformation("Iniciando extração de filme.");
        var container = _cosmosClient.GetContainer("cosmosdb-flixdio", "movies");
        var id = req.Query["id"];

        var query = "SELECT * FROM c WHERE c.id = @id";
        var queryDefinition = new QueryDefinition(query).WithParameter("@id", id.ToString());

        var result = container.GetItemQueryIterator<Movie>(queryDefinition);
        var results = new List<Movie>();

        while (result.HasMoreResults)
        {
            foreach (var item in await result.ReadNextAsync())
            {
                results.Add(item);
            }
        }

        var responseMessage = req.CreateResponse(System.Net.HttpStatusCode.OK);
        await responseMessage.WriteAsJsonAsync(results.FirstOrDefault());

        return responseMessage;
    }

}
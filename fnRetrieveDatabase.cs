using flixdio.model;
using Microsoft.AspNetCore.Http;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace flixdio;

public class fnRetrieveDatabase
{
    private readonly ILogger<fnRetrieveDatabase> _logger;
    private readonly CosmosClient _cosmosClient;

    public fnRetrieveDatabase(ILogger<fnRetrieveDatabase> logger, CosmosClient cosmosClient)
    {
        _logger = logger;
        _cosmosClient = cosmosClient;
    }

    [Function("fnRetrieveDatabase")]
    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequestData req)
    {
        _logger.LogInformation("Iniciando extração de todos os filmes.");
        var container = _cosmosClient.GetContainer("cosmosdb-flixdio", "movies");

        var query = "SELECT * FROM c";
        var queryDefinition = new QueryDefinition(query);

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
        await responseMessage.WriteAsJsonAsync(results);

        return responseMessage;
    }
}
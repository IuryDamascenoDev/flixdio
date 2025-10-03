using flixdio.model;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Net;

namespace flixdio
{
    public class FnPostDatabase
    {
        private readonly ILogger<FnPostDatabase> _logger;

        public FnPostDatabase(ILogger<FnPostDatabase> logger)
        {
            _logger = logger;
        }

        [Function("fnPostDatabase")]
        public async Task<FnPostDatabaseResponse> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req
            )
        {
            string content = await new StreamReader(req.Body).ReadToEndAsync();

            Movie movie;
            try
            {
                movie = JsonConvert.DeserializeObject<Movie>(content)
                        ?? throw new Exception("Request body is empty");
            }
            catch (Exception ex)
            {
                var badResp = req.CreateResponse(HttpStatusCode.BadRequest);
                await badResp.WriteStringAsync($"Error: {ex.Message}");
                return new FnPostDatabaseResponse(badResp, null);
            }
            _logger.LogInformation($"Received movie: {JsonConvert.SerializeObject(movie)}");

            var okResp = req.CreateResponse(HttpStatusCode.OK);
            await okResp.WriteAsJsonAsync(movie);

            return new FnPostDatabaseResponse(okResp, movie);
        }
    }

    public class FnPostDatabaseResponse
    {
        public HttpResponseData HttpResponse { get; }
        [CosmosDBOutput(
            databaseName: "%DatabaseName%",
            containerName: "movies",
            Connection = "CosmosDBConnectionString",
            PartitionKey = "/id")]
        public Movie? Movie { get; }

        public FnPostDatabaseResponse(HttpResponseData response, Movie? movie)
        {
            HttpResponse = response;
            Movie = movie;
        }
    }
}

using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;
using Telegram.Bot.Types;

#pragma warning disable CA1031 // Do not catch general exception types

namespace Telegram.Bot.Examples.AzureFunctions.IsolatedProcess.Webhook;

public class TelegramBot3(ILogger<TelegramBot3> logger, UpdateService updateService)
{
    [Function("TelegramBot3")]
    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Anonymous, "post")] HttpRequestData request)
    {
        logger.LogInformation("C# HTTP trigger function processed a request. 45567786");
        var response = request.CreateResponse(HttpStatusCode.OK);
        try
        {
            var body = await request.ReadAsStringAsync() ?? throw new ArgumentNullException(nameof(request));
            var update = JsonSerializer.Deserialize<Update>(body, JsonBotAPI.Options);
            if (update is null)
            {
                logger.LogWarning("Unable to deserialize Update object. 98563463");
                return response;
            }

            await updateService.EchoAsync(update);
        }
        catch (Exception e)
        {
            logger.LogError("Exception 54645462: {Message}", e.Message);
        }
        return response;
    }
}

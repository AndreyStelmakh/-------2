using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Telegram.Bot;
using Telegram.Bot.Examples.AzureFunctions.IsolatedProcess.Webhook;
using Microsoft.Azure.Functions.Worker.Builder;

//Установка вебхука
//https://api.telegram.org/bot[TOKEN]/setWebhook?url=telegrambot2.azurewebsites.net/api/TelegramBot3

string tgToken = Environment.GetEnvironmentVariable("TELEGRAM_BOT_TOKEN", EnvironmentVariableTarget.Process)
                    ?? throw new ArgumentException("Can not get token. Set token in environment setting");

var builder = FunctionsApplication.CreateBuilder(args);

builder.Services.AddHttpClient("tgclient")
    .AddTypedClient<ITelegramBotClient>(httpClient => new TelegramBotClient(tgToken, httpClient));

builder.Services.AddScoped<UpdateService>();

builder
    .Build()
    .Run();

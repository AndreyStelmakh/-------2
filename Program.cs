using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Telegram.Bot;
using Telegram.Bot.Examples.AzureFunctions.IsolatedProcess.Webhook;
using Microsoft.Azure.Functions.Worker.Builder;

//Установка вебхука
//https://api.telegram.org/bot[TOKEN]/setWebhook?url=telegrambot2.azurewebsites.net/api/TelegramBot3

var builder = FunctionsApplication.CreateBuilder(args);

string tgToken = builder.Configuration["TELEGRAM_BOT_TOKEN"]
    ?? Environment.GetEnvironmentVariable("TELEGRAM_BOT_TOKEN")
    ?? throw new InvalidOperationException("TELEGRAM_BOT_TOKEN is not configured");

builder.Services.AddHttpClient("tgclient")
    .AddTypedClient<ITelegramBotClient>(httpClient => new TelegramBotClient(tgToken, httpClient));

builder.Services.AddScoped<UpdateService>();

builder
    .Build()
    .Run();

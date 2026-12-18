using Microsoft.Extensions.Logging;
using Telegram.Bot.Types;

namespace Telegram.Bot.Examples.AzureFunctions.IsolatedProcess.Webhook;

public class UpdateService(ITelegramBotClient botClient, ILogger<UpdateService> logger)
{
    public async Task EchoAsync(Update update)
    {
        logger.LogInformation("Invoked telegram update function 8576456435");

        if (update is not { Message: { } message }) return;

        logger.LogInformation("{ChatId}: {MessageText} : 5433676787", message.Chat.Id, message.Text);
        await botClient.SendMessage(message.Chat, $"Echo : {message.Text}" + Environment.NewLine + 
                                                  $"Hello, {message.From.FirstName}!" + Environment.NewLine +
                                                  $"Thank you for your message!"); 
    }
}

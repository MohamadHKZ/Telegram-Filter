using AiProviderContracts.Interfaces;
using BuisnessLayer;
using BuisnessLayer.models;
using System.Text.Json;
using telegram_listner.DTOs;
using telegram_listner.Services;
namespace TelegramFilterServices
{
    public class ForwardFilteredMessagesService
    {
        private readonly MessagesService _messagesService;
        private readonly IAiProvider _aiProvider;

        public ForwardFilteredMessagesService(MessagesService messagesService, IAiProvider aiProvider)
        {
            _messagesService = messagesService;
            _aiProvider = aiProvider;
        }

        public async Task<bool> FilterMessageToSend(Message message, string context, string prompt)
        {
            if (message == null)
            {
                Console.WriteLine("message is null");
                return false;
            }

            (byte[], string)[]? images = null;
            if (message.Image != null)
            {
                images = new[] { (message.Image.Bytes, message.Image.ImageType) };
            }

            string? result;
            try
            {
                result = await _aiProvider.Prompt(context, prompt, images);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                return false;
            }

            MatchResult? matchResult = JsonSerializer.Deserialize<MatchResult>(result);
            if (matchResult == null)
            {
                Console.WriteLine("error in deserializing the result");
                return false;
            }
            MessageFilter messageFilter = new MessageFilter(matchResult);
            if (messageFilter.IsFit())
            {
                try
                {
                    await _messagesService.ForwardMessage(message.FromId, message.ID, _messagesService.GetCurrentUser()?.id ?? -1);
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
            }
            return false;
        }
    }
}

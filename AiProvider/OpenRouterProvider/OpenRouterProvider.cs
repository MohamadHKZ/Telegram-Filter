using AiProviderContracts.Interfaces;
using Microsoft.Extensions.Options;
using OpenRouterProvider.ChatCompletions;
using OpenRouterProvider.ChatCompletions.ChatCompletionRequestModels;
using OpenRouterProvider.ChatCompletions.ChatCompletionResponseModels;
using OpenRouterProvider.Extensions;
using OpenRouterProvider.ListModels;
using OpenRouterProvider.ListModels.ListModelsResponseModels;
using OpenRouterProvider.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace OpenRouterProvider
{
    public class OpenRouterProvider : IAiProvider
    {
        private readonly ModelsService _ModelsService;
        private readonly ChatCompletionService _ChatCompletionService;
        private readonly OpenRouterOptions _openRouterOptions;

        public OpenRouterProvider(ModelsService modelsService, ChatCompletionService chatCompletionService, IOptions<OpenRouterOptions> openRouterOptions)
        {
            _ModelsService = modelsService;
            _ChatCompletionService = chatCompletionService;
            _openRouterOptions = openRouterOptions.Value ?? throw new ArgumentNullException(nameof(OpenRouterOptions));
        }

        public async Task<string?> Prompt(string context, string prompt, (byte[], string)[]? images = null)
        {
            List<string> inputModalities = new List<string>() { Modality.Text.ToString() };

            if (images != null)
                inputModalities.Add(Modality.Image.ToString());

            var availabeModels = (await _ModelsService.GetAllModels()).ModelsSortedByContextLength().FilterFreeModels().FilterModelsByArchitecture(inputModalities.ToArray(), new[] { Modality.Text.ToString() });

            List<ChatMessage> messages = new List<ChatMessage>();

            messages.Add(new ChatMessage(MessageRole.System, new[] { new ContentItem(ContentType.Text, context) }));

            List<ContentItem> userPromptItem = new List<ContentItem> { new ContentItem(ContentType.Text, prompt) };

            if (images != null)
            {
                foreach (var image in images)
                {
                    userPromptItem.Add(new ContentItem(ContentType.Image_url, $"data:image/{image.Item2};base64,{Convert.ToBase64String(image.Item1)}"));
                }
            }
            messages.Add(new ChatMessage(MessageRole.User, userPromptItem.ToArray()));


            ChatCompletionRequest request = new ChatCompletionRequest(images == null ? _openRouterOptions.FavoriteModelIdText : _openRouterOptions.FavoriteModelIdImage, messages);
            var response = await _ChatCompletionService.SendChatCompletionRequest(request);

            if (response != null)
                return response?.Choices?[0].Message?.Content;

            foreach (var item in availabeModels)
            {
                request = new ChatCompletionRequest(item.Id, messages);
                response = await _ChatCompletionService.SendChatCompletionRequest(request);
                if (response == null)
                    continue;
                return response?.Choices?[0].Message?.Content;
            }
            return null;
        }
    }
}

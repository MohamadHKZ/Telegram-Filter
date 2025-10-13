using OpenRouterProvider.ListModels;
using OpenRouterProvider.ListModels.ListModelsResponseModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace OpenRouterProvider.Services
{
    public class ModelsService
    {
        internal async Task<List<ModelMinimal>> GetAllModels()
        {
            var endpoint = new ListModelsEndpoint();
            List<ModelMinimal>? models = null;
            try
            {
                models = (await endpoint.SendAsync() as ListModelsResponse)?.Models;
            }
            catch
            (Exception ex)
            {
                // Log the exception (you can use any logging framework you prefer)
                Console.WriteLine($"Error fetching models: {ex.Message}");
            }
            return models ?? new List<ModelMinimal>();
        }
    }
}

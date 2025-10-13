using OpenRouterProvider.ListModels.ListModelsResponseModels;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace OpenRouterProvider.Extensions
{
    internal static class ModelsExtensions
    {
        internal static IEnumerable<ModelMinimal> FilterFreeModels(this IEnumerable<ModelMinimal> models)
        {
            return models.Where((model) => model.Pricing != null ? model.Pricing.isFree() : false);
        }


        internal static ModelMinimal? GetModelById(this IEnumerable<ModelMinimal> models, string id)
        {
            return models.FirstOrDefault(m => m.Id == id);
        }

        internal static IEnumerable<ModelMinimal> FilterModelsByArchitecture(this IEnumerable<ModelMinimal> models, string[] input_modalities, string[] output_modalities)
        {
            return models.Where(model =>
            {
                var inputOk = input_modalities.Aggregate(true, (current, modality) => current && model.Architecture.InputModalities.Contains(modality, StringComparer.OrdinalIgnoreCase));
                var outputOk = output_modalities.Aggregate(true, (current, modality) => current && model.Architecture.OutputModalities.Contains(modality, StringComparer.OrdinalIgnoreCase));
                return inputOk && outputOk;
            }).ToList();
        }


        internal static IEnumerable<ModelMinimal> ModelsSortedByContextLength(this IEnumerable<ModelMinimal> models)
        {
            return models.OrderByDescending(m => m.ContextLength).ToList();
        }

    }
}

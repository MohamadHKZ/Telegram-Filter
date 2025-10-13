using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRouterProvider.interfaces
{
    public interface IOpenRouterEndpoint
    {
        public Task<IOpenRouterResponse?> SendAsync(IOpenRouterRequest request);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OpenRouterProvider
{
    public class OpenRouterOptions
    {
        public string ApiKey { set; get; } = "";
        public string FavoriteModelIdText { set; get; } = "";
        public string FavoriteModelIdImage { set; get; } = "";
    }
}

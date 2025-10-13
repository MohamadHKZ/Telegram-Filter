using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using telegram_listner.Core;
using telegram_listner.Services.Models;

namespace telegram_listner.Services
{
    public class LoginService
    {
        public Account? Account { get; private set; }
        private readonly IOptions<TelegramListnerServiceOptions> _options;
        public LoginService(IOptions<TelegramListnerServiceOptions> options)
        {
            _options = options;
        }

        public async Task Login(string phone_number, Func<string> verficationCodeDelegate)
        {
            Account = await Account.Create(phone_number, _options.Value.ApiId, _options.Value.ApiHash, verficationCodeDelegate);
        }
    }
}

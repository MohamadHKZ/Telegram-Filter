using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using telegram_listner.Core;
using TL;

namespace telegram_listner.Services
{
    public class TelegramService
    {
        protected Account? Account => _loginService.Account;
        private readonly LoginService _loginService;
        public TelegramService(LoginService loginService)
        {
            _loginService = loginService;
        }

        public User? GetCurrentUser()
        {
            return Account?.CurrentUser;
        }

        public static OperationResult<T> Ok<T>(T? data) => new() { Success = true, Data = data };

        public static OperationResult<T> NotOk<T>(string error) => new() { Success = false, ErrorMessage = error };
    }
}

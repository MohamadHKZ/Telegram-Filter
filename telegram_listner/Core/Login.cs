using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using telegram_listner.DTOs;
using TL;
using WTelegram;
namespace telegram_listner.Core
{
    internal class Login
    {
        private string? _phone_number;
        private string? _api_id;
        private string? _api_hash;
        private string? _verification_code;
        private string? Config(string what)
        {
            switch (what)
            {
                case "api_id": return _api_id;
                case "api_hash": return _api_hash;
                case "phone_number": return _phone_number;
                case "verification_code": return _verification_code;
                default: return null;
            }
        }

        public Login()
        {

        }

        public async Task<Client> SignIn(string phone_number, string api_id, string api_hash, Func<string> verficationCodeDelegate)
        {
            _phone_number = phone_number;
            _api_id = api_id;
            _api_hash = api_hash;
            Client client = new Client(Config);
            string requiredInput = "phone_number";
            do
            {
                if (requiredInput == "verification_code")
                {
                    _verification_code = verficationCodeDelegate();
                }
                string? value = Config(requiredInput);
                try
                {
                    requiredInput = await client.Login(value);
                }
                catch (Exception ex)
                {
                    client.Dispose();
                    throw new Exception($"{ex.Message}", ex);
                }
            }
            while (requiredInput != null);
            return client;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TL;
using WTelegram;
namespace telegram_listner.Core
{
    internal class Login
    {
        private static string? _phone_number;
        private static string? _api_id;
        private static string? _api_hash;
        private static string? _verification_code;
        private static string? Config(string what)
        {
            switch (what)
            {
                case "api_id": return _api_id;
                case "api_hash": return _api_hash;
                case "phone_number": return _phone_number;
                case "verification_code": return _verification_code;
                case "password": Console.Write("Password: "); return Console.ReadLine();
                case "first_name": throw new Exception("account isnt signed in telegram please make an account then retry.");
                default: return null;
            }
        }

        Login()
        {

        }

        public static async Task<Client> SignIn(string phone_number, string api_id, string api_hash, Func<string> verficationCodeDelegate)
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
                catch (TL.RpcException ex)
                {
                    client.Dispose();
                    throw new Exception($"Failed to login: {ex.Message}", ex);
                }
            }
            while (requiredInput != null);
            return client;
        }
    }
}

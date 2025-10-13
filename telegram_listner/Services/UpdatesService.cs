using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using telegram_listner.DTOs;

namespace telegram_listner.Services
{
    public class UpdatesService : TelegramService
    {
        public UpdatesService(LoginService loginService) : base(loginService)
        {

        }

        public OperationResult<object> StartListening(long[]? listenTo = null)
        {
            try
            {
                Account?.ListenForUpdates(listenTo);
                return Ok<object>(null);
            }
            catch (Exception ex)
            {
                return NotOk<object>(ex.Message);
            }
        }

        public void SubscribeToUpdates(Action<Message> onNewMessage)
        {
            Account?.SubscribeForNewMessages(onNewMessage);
        }

        public void unsubscribeToUpdates(Action<Message> onNewMessage)
        {
            Account?.UnsubscribeForNewMessages(onNewMessage);
        }

    }
}

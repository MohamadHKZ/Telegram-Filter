using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using telegram_listner;
using telegram_listner.Core;
using telegram_listner.Interfaces;
using telegram_listner.Wrappers;
using TL;
namespace telegram_listner.Services
{
    public class ChatsService : TelegramService
    {
        public ChatsService(LoginService loginService) : base(loginService)
        {

        }

        public async Task<OperationResult<KeyValuePair<long, IDialog>[]>> GetAllChats()
        {
            try
            {
                var chats = await Account!.GetAllChats();
                return Ok(chats);
            }
            catch (Exception ex)
            {
                return NotOk<KeyValuePair<long, IDialog>[]>(ex.Message);
            }
        }

        public async Task<OperationResult<IDialog>> GetChatById(long chatId)
        {
            try
            {
                var chat = await Account!.GetChatByID(chatId);
                return Ok(chat);
            }
            catch (Exception ex)
            {
                return NotOk<IDialog>(ex.Message);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using telegram_listner.DTOs;
using telegram_listner.Extensions;

namespace telegram_listner.Services
{
    public class MessagesService : TelegramService
    {
        private readonly ChatsService _chatsService;

        public MessagesService(LoginService loginService, ChatsService chatsService) : base(loginService)
        {
            _chatsService = chatsService;
        }

        public async Task<OperationResult<Message[]>> GetLastMessagesForChat(long chatID, int number_of_messages)
        {
            try
            {
                var chat = await _chatsService.GetChatById(chatID);
                if (!chat.Success)
                    return NotOk<Message[]>($"Chat with ID {chatID} not found.");
                var messages = await Account!.GetLastMessagesForChat(chat.Data!, number_of_messages);
                return Ok(messages);
            }
            catch (Exception ex)
            {
                return NotOk<Message[]>(ex.Message);
            }
        }

        public async Task<OperationResult<object>> ForwardMessage(long fromId, int messageId, long toId)
        {
            try
            {
                var fromChat = await _chatsService.GetChatById(fromId);
                if (!fromChat.Success)
                    return NotOk<object>($"Source chat with ID {fromId} not found.");
                var toChatResult = await _chatsService.GetChatById(toId);
                if (!toChatResult.Success)
                    return NotOk<object>($"Destination chat with ID {toId} not found.");
                await Account!.ForwardMessage(fromChat.Data!.ToUnifiedInputPeer(), messageId, toChatResult.Data!.ToUnifiedInputPeer());
                return Ok<object>(null);
            }
            catch (Exception ex)
            {
                return NotOk<object>(ex.Message);
            }
        }

        public async Task<OperationResult<object>> SendMessage(string messageText, long toId)
        {
            try
            {
                var toChatResult = await _chatsService.GetChatById(toId);
                if (!toChatResult.Success)
                    return NotOk<object>($"Destination chat with ID {toId} not found.");
                await Account!.SendMessage(messageText, toChatResult.Data!.ToUnifiedInputPeer());
                return Ok<object>(null);
            }
            catch (Exception ex)
            {
                return NotOk<object>(ex.Message);
            }
        }

        public async Task<OperationResult<string>> GetMessageLink(long channelId, int messageId)
        {
            try
            {
                string link = await Account!.GetMessageLink(channelId, messageId);
                return Ok(link);
            }
            catch (Exception ex)
            {
                return NotOk<string>(ex.Message);
            }
        }

    }
}

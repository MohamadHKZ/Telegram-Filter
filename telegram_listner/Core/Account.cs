using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using telegram_listner.DTOs;
using telegram_listner.Extensions;
using telegram_listner.Interfaces;
using telegram_listner.Wrappers;
using TL;
using WTelegram;

namespace telegram_listner.Core
{
    /// <summary>
    /// Represents a Telegram account session with functionalities for
    /// authentication, retrieving chats and messages, forwarding messages,
    /// and listening to updates.
    /// </summary>
    public class Account
    {
        private Client _client;
        private UpdateManager _manager;
        public User CurrentUser { get; private set; }
        /// <summary>
        /// Raised when a new message is received that matches the listening criteria.
        /// </summary>
        private event Action<DTOs.Message>? OnNewMessage;

        /// <summary>
        /// Initializes a new instance of the <see cref="Account"/> class.
        /// Private to enforce use of the <see cref="Create"/> factory method.
        /// </summary>
        Account()
        {

        }

        /// <summary>
        /// Creates and logs in a new <see cref="Account"/> instance.
        /// </summary>
        /// <param name="phone_number">The phone number associated with the Telegram account.</param>
        /// <returns>An authenticated <see cref="Account"/> object.</returns>
        public static async Task<Account> Create(string phone_number, string api_id, string api_hash, Func<string> verficationCodeDelegate)
        {
            var account = new Account();
            Login login = new Login();
            account._client = await login.SignIn(phone_number, api_id, api_hash, verficationCodeDelegate);
            account.CurrentUser = account._client.User;
            return account;
        }

        /// <summary>
        /// Retrieves the most recent messages for a given chat.
        /// </summary>
        /// <param name="chat">The chat object (user, group, or channel).</param>
        /// <param name="number_of_messages">The number of messages to fetch.</param>
        /// <returns>An array of <see cref="Message"/> objects representing the chat history.</returns>
        public async Task<DTOs.Message[]> GetLastMessagesForChat(IDialog chat, int number_of_messages)
        {
            var msgs = await _client.Messages_GetHistory(chat.ToUnifiedInputPeer(), limit: number_of_messages);

            List<DTOs.Message> messages = new List<DTOs.Message>();
            foreach (var msg in msgs.Messages)
            {
                if (msg is TL.Message message)
                {
                    messages.Add(await message.ToMessage(_client));
                }
            }
            return messages.ToArray();
        }

        /// <summary>
        /// Retrieves all chats (users, groups, and channels) associated with the account.
        /// </summary>
        /// <returns>
        /// An array of <see cref="KeyValuePair{TKey, TValue}"/> where the key is the chat ID
        /// and the value is the corresponding <see cref="IObject"/>.
        /// </returns>
        public async Task<KeyValuePair<long, IDialog>[]> GetAllChats()
        {
            var dialogs = await _client.Messages_GetAllDialogs();

            var users = dialogs.users.Select(kv => new KeyValuePair<long, IDialog>(kv.Key, new UserWrapper(kv.Value)));
            var chats = dialogs.chats.Select(kv => new KeyValuePair<long, IDialog>(kv.Key, new ChatWrapper(kv.Value)));

            var allChats = users.Concat(chats).ToArray();

            return allChats;
        }

        /// <summary>
        /// Forwards a message from one chat to another.
        /// </summary>
        /// <param name="from">The source chat (peer).</param>
        /// <param name="message_id">The ID of the message to forward.</param>
        /// <param name="to">The destination chat (peer).</param>
        public async Task ForwardMessage(InputPeer from, int message_id, InputPeer to)
        {
            await _client.Messages_ForwardMessages(from, new int[] { message_id }, new long[] { Helpers.RandomLong() }, to);
        }

        /// <summary>
        /// Sends a text message to a specific chat or user.
        /// </summary>
        /// <param name="message_text">The text content of the message to send.</param>
        /// <param name="to">The target peer (user, group, or channel) to send the message to.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        public async Task SendMessage(string message_text, InputPeer to)
        {
            await _client.Messages_SendMessage(to, message_text, Helpers.RandomLong());
        }

        /// <summary>
        /// Retrieves a shareable link to a specific message in a Telegram channel.
        /// </summary>
        /// <param name="channel_id">The unique identifier of the channel containing the message.</param>
        /// <param name="message_id">The unique identifier of the message to get the link for.</param>
        /// <returns>
        /// A task that represents the asynchronous operation.  
        /// The task result contains the message link as a string.
        /// </returns>
        /// <exception cref="Exception">Thrown if the specified chat is not a channel.</exception>
        public async Task<string> GetMessageLink(long channel_id, int message_id)
        {
            string link;
            var chat = await GetChatByID(channel_id);
            if (chat.DialogType == EnumDialogType.Channel.ToString())
            {
                var wrapper = chat as ChatWrapper;
                var channel = wrapper?.chat as TL.Channel;
                var messageInfo = await _client.Channels_ExportMessageLink(new InputChannel(channel_id, channel.access_hash), message_id);
                link = messageInfo.link;
            }
            else
            {
                throw new Exception("Chat is not a channel");
            }
            return link;
        }


        /// <summary>
        /// Retrieves a chat by its unique ID.
        /// </summary>
        /// <param name="id">The unique chat ID.</param>
        /// <returns>The <see cref="IObject"/> representing the chat, or <c>null</c> if not found.</returns>
        public async Task<IDialog> GetChatByID(long id)
        {
            var chats = await GetAllChats();
            var chat = chats.FirstOrDefault(c => c.Key == id).Value;

            return chat;
        }

        /// <summary>
        /// Starts listening for new message updates from Telegram.
        /// </summary>
        /// <param name="listenTo">
        /// An optional array of user IDs to filter messages by. If <c>null</c>, listens to all messages.
        /// </param>
        public void ListenForUpdates(long[]? listenTo = null)
        {
            _manager = _client.WithUpdateManager(async (update) =>
            {
                switch (update)
                {
                    case UpdateNewMessage unm:
                        bool emitOrNot = listenTo == null ? true : listenTo.Aggregate(false, (acc, val) => acc || val == unm.message.Peer.ID);
                        if (unm.message is TL.Message message && emitOrNot)
                        {
                            if (OnNewMessage != null)
                                OnNewMessage(await message.ToMessage(_client));
                        }
                        break;
                    default:
                        break;
                }
            }, "Updates.state");
        }

        public void SubscribeForNewMessages(Action<DTOs.Message> onNewMessage)
        {
            OnNewMessage += onNewMessage;
        }

        public void UnsubscribeForNewMessages(Action<DTOs.Message> onNewMessage)
        {
            OnNewMessage -= onNewMessage;
        }
    }
}

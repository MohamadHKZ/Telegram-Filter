using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using telegram_listner.Interfaces;
using TL;

namespace telegram_listner.Wrappers
{
    public class ChatWrapper : IDialog
    {
        public readonly ChatBase chat;

        public long Id => chat.ID;

        public string Title => chat.Title;

        public string DialogType => chat.IsChannel ? EnumDialogType.Channel.ToString() : EnumDialogType.Group.ToString();


        public ChatWrapper(ChatBase chat)
        {
            this.chat = chat;
        }
    }
}

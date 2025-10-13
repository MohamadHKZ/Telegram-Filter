using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using telegram_listner.Interfaces;
using telegram_listner.Wrappers;
using TL;

namespace telegram_listner.Extensions
{
    public static class IDialogExtensions
    {
        public static InputPeer ToUnifiedInputPeer(this IDialog obj)
        {
            switch (obj)
            {
                case UserWrapper user:
                    return user.user.ToInputPeer();
                case ChatWrapper chat:
                    return chat.chat.ToInputPeer();
                default:
                    throw new ArgumentException($"Unsupported type: {obj.GetType()}");
            }
        }

        public static long GetID(this IDialog obj)
        {
            switch (obj)
            {
                case UserWrapper user:
                    return user.user.ID;
                case ChatWrapper chat:
                    return chat.chat.ID;
                default:
                    throw new ArgumentException($"Unsupported type: {obj.GetType()}");
            }
        }
    }
}

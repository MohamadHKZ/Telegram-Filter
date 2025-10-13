using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace telegram_listner.Interfaces
{
    public interface IDialog
    {
        public long Id { get; }
        public string Title { get; }
        public string DialogType { get; }
    }

    public enum EnumDialogType
    {
        User,
        Group,
        Channel
    }
}

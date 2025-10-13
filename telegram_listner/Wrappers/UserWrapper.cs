using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using telegram_listner.Interfaces;
using TL;
namespace telegram_listner.Wrappers
{
    public class UserWrapper : IDialog
    {
        public readonly UserBase user;

        public long Id => user.ID;

        public string Title => user is User usr ? usr.first_name + " " + usr.last_name : "Empty User";

        public string DialogType => EnumDialogType.User.ToString();

        public UserWrapper(UserBase user)
        {
            this.user = user;
        }
    }
}

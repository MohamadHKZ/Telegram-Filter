using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace telegram_listner.DTOs
{
    public class Message
    {
        public int ID { get; }
        public string Text { get; }
        public Image? Image { get; }
        public long FromId { get; }
        public Message(int id, string text, Image? image, long fromId)
        {
            ID = id;
            Text = text;
            Image = image;
            FromId = fromId;
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using telegram_listner.DTOs;
using WTelegram;

namespace telegram_listner.Extensions
{
    public static class TLMessageExtensions
    {
        public async static Task<Message> ToMessage(this TL.Message msg, Client client)
        {
            Image? image = null;
            if (msg.media != null && msg.media is TL.MessageMediaPhoto)
            {
                var photo = msg.media as TL.MessageMediaPhoto;
                var stream = new MemoryStream();
                string imageType = (await client.DownloadFileAsync(photo?.photo as TL.Photo, stream)).ToString();
                image = new Image(stream.GetBuffer(), imageType);
            }
            return new Message(msg.id, msg.message, image, msg.Peer.ID);
        }
    }
}

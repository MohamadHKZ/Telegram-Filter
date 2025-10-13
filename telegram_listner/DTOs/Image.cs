using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace telegram_listner.DTOs
{
    public class Image
    {
        public byte[] Bytes { set; get; }
        public string ImageType { set; get; }
        public Image(byte[] bytes, string imageType)
        {
            Bytes = bytes;
            ImageType = imageType;
        }
    }
}

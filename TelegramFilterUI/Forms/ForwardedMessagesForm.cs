using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TelegramFilterUI.Forms
{
    public partial class ForwardedMessagesCounterForm : Form
    {
        private int _forwardedCount = 0;

        public ForwardedMessagesCounterForm()
        {
            InitializeComponent();
        }

        // Call this whenever a message is successfully forwarded
        public void IncrementCounter(string messageText, Image? messageImage = null)
        {
            _forwardedCount++;
            lblCounter.Text = _forwardedCount.ToString();

            // Show last message text
            txtLastMessage.Text = messageText;

            // Show last message image if available
            if (messageImage != null)
            {
                picLastImage.Image = messageImage;
                picLastImage.Visible = true;
            }
            else
            {
                picLastImage.Image = null;
                picLastImage.Visible = false;
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            _forwardedCount = 0;
            lblCounter.Text = "0";
            txtLastMessage.Text = "";
            picLastImage.Image = null;
            picLastImage.Visible = false;
        }
    }
}

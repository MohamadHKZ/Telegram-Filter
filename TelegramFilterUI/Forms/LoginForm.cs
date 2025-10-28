using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using telegram_listner.DTOs;
using telegram_listner.Services;
using TelegramFilterServices;
namespace TelegramFilterUI.Forms
{
    public partial class LoginForm : Form
    {
        public string PhoneNumber => txtPhone.Text;
        private readonly ForwardFilteredMessagesService _forwardFilteredMessagesService;
        private readonly LoginService _loginService;
        private readonly ChatsService _chatsService;
        private readonly UpdatesService _updatesService;
        public LoginForm(ForwardFilteredMessagesService forwardFilteredMessagesService, LoginService loginService, ChatsService chatsService, UpdatesService updatesService)
        {
            InitializeComponent();
            _forwardFilteredMessagesService = forwardFilteredMessagesService;
            _loginService = loginService;
            _chatsService = chatsService;
            _updatesService = updatesService;
        }

        private async void btnNext_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Please enter your phone number.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoginResult task = await _loginService!.Login(PhoneNumber, () =>
            {
                VerificationForm verificationForm = new VerificationForm();
                verificationForm.ShowDialog();
                string code = verificationForm.VerificationCode;
                return code;
            });

            if (!task.Success)
            {
                if (task.ErrorMessage == "PHONE_NUMBER_INVALID")
                    MessageBox.Show($"Login failed: Phone Number Is Invalid\nPlease enter a valid phone number.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else if (task.ErrorMessage == "PHONE_CODE_INVALID")
                    MessageBox.Show($"Login failed: Phone code Is Invalid\nPlease try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                else
                    MessageBox.Show($"Login failed: {task.ErrorMessage}\nPlease try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            this.Hide();

            var chats = await _chatsService!.GetAllChats();
            ChatsForm chatsForm = new ChatsForm(chats.Data?.Select((chat) => new Chat() { Id = chat.Key, Name = chat.Value.Title }).ToList());
            chatsForm.ShowDialog();

            _updatesService.StartListening(chatsForm.SelectedChats.Select((chat) => chat.Id).ToArray());
            ForwardedMessagesCounterForm counterForm = new ForwardedMessagesCounterForm();
            Action<telegram_listner.DTOs.Message> action = async (message) =>
            {
                bool forwarded = await _forwardFilteredMessagesService.FilterMessageToSend(message, File.ReadAllText(chatsForm.ContextFilePath), File.ReadAllText(chatsForm.PromptFilePath));
                if (forwarded)
                    counterForm.IncrementCounter(message.Text, message.Image != null ? System.Drawing.Image.FromStream(new MemoryStream(message.Image.Bytes)) : null);
            };
            _updatesService.SubscribeToUpdates(action);
            counterForm.ShowDialog();
            this.Close();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}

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

    public partial class ChatsForm : Form
    {
        public List<Chat> SelectedChats { get; private set; } = new();
        public string ContextFilePath { get; private set; } = string.Empty;
        public string PromptFilePath { get; private set; } = string.Empty;

        public ChatsForm(List<Chat>? chats)
        {
            InitializeComponent();

            gridChats.AutoGenerateColumns = false;

            // bind columns to Chat properties
            colName.DataPropertyName = "Name";
            colId.DataPropertyName = "Id";

            gridChats.DataSource = chats;
        }

        private void btnSelectFiles_Click(object sender, EventArgs e)
        {
            // Context file
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Select Context File";
                ofd.Filter = "Text Files|*.txt|All Files|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    ContextFilePath = ofd.FileName;
                }
                else
                {
                    MessageBox.Show("You must select a context file to continue.",
                        "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            // Prompt file
            using (var ofd = new OpenFileDialog())
            {
                ofd.Title = "Select Prompt File";
                ofd.Filter = "Text Files|*.txt|All Files|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    PromptFilePath = ofd.FileName;
                }
                else
                {
                    MessageBox.Show("You must select a prompt file to continue.",
                        "Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }

            txtSelectedFiles.Text =
                $"Files Selected:\r\nContext: {ContextFilePath}\r\nPrompt: {PromptFilePath}";
        }

        private void btnListen_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ContextFilePath) || string.IsNullOrEmpty(PromptFilePath))
            {
                MessageBox.Show("You must select both context and prompt files before continuing.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            SelectedChats.Clear();
            foreach (DataGridViewRow row in gridChats.Rows)
            {
                if (row.Cells["ColSelect"].Value is bool isChecked && isChecked)
                {
                    if (row.DataBoundItem is Chat chat)
                        SelectedChats.Add(chat);
                }
            }

            if (SelectedChats.Count == 0)
            {
                MessageBox.Show("Please select at least one chat to listen to.",
                    "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
public class Chat
{
    public string Name { get; set; } = string.Empty;
    public long Id { get; set; }
}

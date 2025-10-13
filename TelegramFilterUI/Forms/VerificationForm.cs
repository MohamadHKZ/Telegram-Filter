using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.CompilerServices.RuntimeHelpers;

namespace TelegramFilterUI.Forms
{
    public partial class VerificationForm : Form
    {
        public string VerificationCode => txtCode.Text;

        public VerificationForm()
        {
            InitializeComponent();
        }

        private void btnVerify_Click(object sender, EventArgs e)
        {
            if (txtCode.Text.Length != 5 || !int.TryParse(txtCode.Text, out _))
            {
                MessageBox.Show("Please enter a valid 5-digit code.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}

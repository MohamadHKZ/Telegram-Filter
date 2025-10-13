namespace TelegramFilterUI.Forms
{
    partial class VerificationForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblInstruction;
        private MaskedTextBox txtCode;
        private Button btnVerify;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblInstruction = new Label();
            txtCode = new MaskedTextBox();
            btnVerify = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(77, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(277, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Enter Verification Code";
            // 
            // lblInstruction
            // 
            lblInstruction.AutoSize = true;
            lblInstruction.Font = new Font("Segoe UI", 10F);
            lblInstruction.Location = new Point(12, 57);
            lblInstruction.Name = "lblInstruction";
            lblInstruction.Size = new Size(385, 23);
            lblInstruction.TabIndex = 1;
            lblInstruction.Text = "Please enter the 5-digit code sent to your phone:";
            // 
            // txtCode
            // 
            txtCode.Font = new Font("Segoe UI", 12F);
            txtCode.Location = new Point(107, 93);
            txtCode.Mask = "00000";
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(200, 34);
            txtCode.TabIndex = 2;
            txtCode.TextAlign = HorizontalAlignment.Center;
            // 
            // btnVerify
            // 
            btnVerify.BackColor = Color.FromArgb(0, 120, 215);
            btnVerify.FlatStyle = FlatStyle.Flat;
            btnVerify.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnVerify.ForeColor = Color.White;
            btnVerify.Location = new Point(107, 144);
            btnVerify.Name = "btnVerify";
            btnVerify.Size = new Size(200, 35);
            btnVerify.TabIndex = 3;
            btnVerify.Text = "Verify";
            btnVerify.UseVisualStyleBackColor = false;
            btnVerify.Click += btnVerify_Click;
            // 
            // VerificationForm
            // 
            AcceptButton = btnVerify;
            ClientSize = new Size(402, 204);
            Controls.Add(lblTitle);
            Controls.Add(lblInstruction);
            Controls.Add(txtCode);
            Controls.Add(btnVerify);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "VerificationForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Verification Code";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
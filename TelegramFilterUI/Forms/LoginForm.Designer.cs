namespace TelegramFilterUI.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblPhone;
        private MaskedTextBox txtPhone;
        private Button btnNext;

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
            lblPhone = new Label();
            txtPhone = new MaskedTextBox();
            btnNext = new Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(35, 19);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(287, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Telegram Listener Login";
            lblTitle.Click += lblTitle_Click;
            // 
            // lblPhone
            // 
            lblPhone.AutoSize = true;
            lblPhone.Font = new Font("Segoe UI", 10F);
            lblPhone.Location = new Point(50, 70);
            lblPhone.Name = "lblPhone";
            lblPhone.Size = new Size(131, 23);
            lblPhone.TabIndex = 1;
            lblPhone.Text = "Phone Number:";
            // 
            // txtPhone
            // 
            txtPhone.Font = new Font("Segoe UI", 10F);
            txtPhone.Location = new Point(50, 100);
            txtPhone.Mask = "+000000000000000";
            txtPhone.Name = "txtPhone";
            txtPhone.PromptChar = ' ';
            txtPhone.Size = new Size(250, 30);
            txtPhone.TabIndex = 2;
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.FromArgb(0, 120, 215);
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNext.ForeColor = Color.White;
            btnNext.Location = new Point(50, 150);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(250, 35);
            btnNext.TabIndex = 3;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = false;
            btnNext.Click += btnNext_Click;
            // 
            // LoginForm
            // 
            AcceptButton = btnNext;
            ClientSize = new Size(343, 220);
            Controls.Add(lblTitle);
            Controls.Add(lblPhone);
            Controls.Add(txtPhone);
            Controls.Add(btnNext);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
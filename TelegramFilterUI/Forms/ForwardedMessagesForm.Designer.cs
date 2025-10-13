namespace TelegramFilterUI.Forms
{
    partial class ForwardedMessagesCounterForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Label lblCounter;
        private Button btnReset;
        private Label lblLastMsgTitle;
        private TextBox txtLastMessage;
        private PictureBox picLastImage;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            lblCounter = new Label();
            btnReset = new Button();
            lblLastMsgTitle = new Label();
            txtLastMessage = new TextBox();
            picLastImage = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)picLastImage).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.Location = new Point(26, 21);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(254, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Forwarded Messages";
            // 
            // lblCounter
            // 
            lblCounter.AutoSize = true;
            lblCounter.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblCounter.Location = new Point(126, 53);
            lblCounter.Name = "lblCounter";
            lblCounter.Size = new Size(46, 54);
            lblCounter.TabIndex = 1;
            lblCounter.Text = "0";
            // 
            // btnReset
            // 
            btnReset.BackColor = Color.FromArgb(0, 120, 215);
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnReset.ForeColor = Color.White;
            btnReset.Location = new Point(20, 110);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(260, 35);
            btnReset.TabIndex = 2;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            // 
            // lblLastMsgTitle
            // 
            lblLastMsgTitle.AutoSize = true;
            lblLastMsgTitle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblLastMsgTitle.Location = new Point(20, 160);
            lblLastMsgTitle.Name = "lblLastMsgTitle";
            lblLastMsgTitle.Size = new Size(120, 23);
            lblLastMsgTitle.TabIndex = 3;
            lblLastMsgTitle.Text = "Last Message:";
            // 
            // txtLastMessage
            // 
            txtLastMessage.Location = new Point(20, 185);
            txtLastMessage.Multiline = true;
            txtLastMessage.Name = "txtLastMessage";
            txtLastMessage.ReadOnly = true;
            txtLastMessage.ScrollBars = ScrollBars.Vertical;
            txtLastMessage.Size = new Size(260, 60);
            txtLastMessage.TabIndex = 4;
            // 
            // picLastImage
            // 
            picLastImage.Location = new Point(20, 260);
            picLastImage.Name = "picLastImage";
            picLastImage.Size = new Size(260, 160);
            picLastImage.SizeMode = PictureBoxSizeMode.Zoom;
            picLastImage.TabIndex = 5;
            picLastImage.TabStop = false;
            picLastImage.Visible = false;
            // 
            // ForwardedMessagesCounterForm
            // 
            ClientSize = new Size(310, 450);
            Controls.Add(lblTitle);
            Controls.Add(lblCounter);
            Controls.Add(btnReset);
            Controls.Add(lblLastMsgTitle);
            Controls.Add(txtLastMessage);
            Controls.Add(picLastImage);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "ForwardedMessagesCounterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Forwarded Messages Counter";
            ((System.ComponentModel.ISupportInitialize)picLastImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
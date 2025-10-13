namespace TelegramFilterUI.Forms
{
    partial class ChatsForm
    {
        private DataGridView gridChats;
        private Button btnSelectFiles;
        private Button btnListen;
        private TextBox txtSelectedFiles;
        private DataGridViewCheckBoxColumn colSelect;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colId;

        private void InitializeComponent()
        {
            gridChats = new DataGridView();
            colSelect = new DataGridViewCheckBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colId = new DataGridViewTextBoxColumn();
            btnSelectFiles = new Button();
            btnListen = new Button();
            txtSelectedFiles = new TextBox();
            lblTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)gridChats).BeginInit();
            SuspendLayout();
            // 
            // gridChats
            // 
            gridChats.AllowUserToAddRows = false;
            gridChats.AllowUserToDeleteRows = false;
            gridChats.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridChats.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridChats.Columns.AddRange(new DataGridViewColumn[] { colSelect, colName, colId });
            gridChats.Location = new Point(12, 95);
            gridChats.MultiSelect = false;
            gridChats.Name = "gridChats";
            gridChats.RowHeadersVisible = false;
            gridChats.RowHeadersWidth = 51;
            gridChats.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridChats.Size = new Size(460, 300);
            gridChats.TabIndex = 0;
            // 
            // colSelect
            // 
            colSelect.HeaderText = "Select";
            colSelect.MinimumWidth = 6;
            colSelect.Name = "colSelect";
            // 
            // colName
            // 
            colName.HeaderText = "Name";
            colName.MinimumWidth = 6;
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colId
            // 
            colId.HeaderText = "Id";
            colId.MinimumWidth = 6;
            colId.Name = "colId";
            colId.ReadOnly = true;
            // 
            // btnSelectFiles
            // 
            btnSelectFiles.Location = new Point(12, 405);
            btnSelectFiles.Name = "btnSelectFiles";
            btnSelectFiles.Size = new Size(460, 35);
            btnSelectFiles.TabIndex = 1;
            btnSelectFiles.Text = "Select Context and Prompt Files";
            btnSelectFiles.Click += btnSelectFiles_Click;
            // 
            // btnListen
            // 
            btnListen.Location = new Point(12, 515);
            btnListen.Name = "btnListen";
            btnListen.Size = new Size(460, 35);
            btnListen.TabIndex = 3;
            btnListen.Text = "Listen to Selected Chats";
            btnListen.Click += btnListen_Click;
            // 
            // txtSelectedFiles
            // 
            txtSelectedFiles.Location = new Point(12, 445);
            txtSelectedFiles.Multiline = true;
            txtSelectedFiles.Name = "txtSelectedFiles";
            txtSelectedFiles.ReadOnly = true;
            txtSelectedFiles.ScrollBars = ScrollBars.Vertical;
            txtSelectedFiles.Size = new Size(460, 60);
            txtSelectedFiles.TabIndex = 2;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Arial Rounded MT Bold", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(12, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(462, 56);
            lblTitle.TabIndex = 4;
            lblTitle.Text = "Select chats to listen to ";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ChatsForm
            // 
            ClientSize = new Size(486, 559);
            Controls.Add(lblTitle);
            Controls.Add(gridChats);
            Controls.Add(btnSelectFiles);
            Controls.Add(txtSelectedFiles);
            Controls.Add(btnListen);
            FormBorderStyle = FormBorderStyle.None;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ChatsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Select Chats";
            ((System.ComponentModel.ISupportInitialize)gridChats).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
        private Label lblTitle;
    }
}
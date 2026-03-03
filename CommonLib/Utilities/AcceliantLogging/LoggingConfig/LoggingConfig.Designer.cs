namespace Acceliant.LoggingConfig
{
    partial class LoggingConfig
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblLogFiles = new System.Windows.Forms.Label();
            this.txtLogFiles = new System.Windows.Forms.TextBox();
            this.fbDialog = new System.Windows.Forms.FolderBrowserDialog();
            this.btnSelectDir = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.dgvComponents = new System.Windows.Forms.DataGridView();
            this.ComponentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.LogMessage = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.LogException = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.lblNote = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvComponents)).BeginInit();
            this.SuspendLayout();
            // 
            // lblLogFiles
            // 
            this.lblLogFiles.AutoSize = true;
            this.lblLogFiles.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLogFiles.Location = new System.Drawing.Point(38, 398);
            this.lblLogFiles.Name = "lblLogFiles";
            this.lblLogFiles.Size = new System.Drawing.Size(109, 15);
            this.lblLogFiles.TabIndex = 1;
            this.lblLogFiles.Text = "Log files directory";
            // 
            // txtLogFiles
            // 
            this.txtLogFiles.Location = new System.Drawing.Point(171, 398);
            this.txtLogFiles.Name = "txtLogFiles";
            this.txtLogFiles.Size = new System.Drawing.Size(406, 21);
            this.txtLogFiles.TabIndex = 2;
            // 
            // btnSelectDir
            // 
            this.btnSelectDir.Location = new System.Drawing.Point(583, 397);
            this.btnSelectDir.Name = "btnSelectDir";
            this.btnSelectDir.Size = new System.Drawing.Size(109, 23);
            this.btnSelectDir.TabIndex = 3;
            this.btnSelectDir.Text = "Select Folder";
            this.btnSelectDir.UseVisualStyleBackColor = true;
            this.btnSelectDir.Click += new System.EventHandler(this.btnLogFiles_Click);
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.LightBlue;
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Location = new System.Drawing.Point(37, 447);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(75, 23);
            this.btnSave.TabIndex = 4;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Visible = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Gray;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Location = new System.Drawing.Point(129, 447);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // dgvComponents
            // 
            this.dgvComponents.AllowUserToAddRows = false;
            this.dgvComponents.AllowUserToDeleteRows = false;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.AliceBlue;
            this.dgvComponents.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvComponents.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvComponents.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvComponents.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvComponents.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.ComponentName,
            this.LogMessage,
            this.LogException});
            this.dgvComponents.EnableHeadersVisualStyles = false;
            this.dgvComponents.Location = new System.Drawing.Point(41, 19);
            this.dgvComponents.Name = "dgvComponents";
            this.dgvComponents.Size = new System.Drawing.Size(651, 342);
            this.dgvComponents.TabIndex = 0;
            this.dgvComponents.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.dgvComponents_CellFormatting);
            // 
            // ComponentName
            // 
            this.ComponentName.HeaderText = "Assembly Name";
            this.ComponentName.Name = "ComponentName";
            this.ComponentName.Width = 217;
            // 
            // LogMessage
            // 
            this.LogMessage.HeaderText = "Log Message";
            this.LogMessage.Name = "LogMessage";
            this.LogMessage.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.LogMessage.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.LogMessage.Width = 180;
            // 
            // LogException
            // 
            this.LogException.HeaderText = "Log Exception";
            this.LogException.Name = "LogException";
            this.LogException.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.LogException.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.LogException.Width = 180;
            // 
            // lblNote
            // 
            this.lblNote.AutoSize = true;
            this.lblNote.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNote.ForeColor = System.Drawing.Color.Red;
            this.lblNote.Location = new System.Drawing.Point(38, 362);
            this.lblNote.Name = "lblNote";
            this.lblNote.Size = new System.Drawing.Size(375, 14);
            this.lblNote.TabIndex = 6;
            this.lblNote.Text = "Add / delete assemblies by altering LogConfig.xml file in the current folder.";
            // 
            // LoggingConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(735, 486);
            this.Controls.Add(this.lblNote);
            this.Controls.Add(this.dgvComponents);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnSelectDir);
            this.Controls.Add(this.txtLogFiles);
            this.Controls.Add(this.lblLogFiles);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaximizeBox = false;
            this.Name = "LoggingConfig";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Logging Config";
            this.Load += new System.EventHandler(this.LoggingConfig_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvComponents)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblLogFiles;
        private System.Windows.Forms.TextBox txtLogFiles;
        private System.Windows.Forms.FolderBrowserDialog fbDialog;
        private System.Windows.Forms.Button btnSelectDir;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridView dgvComponents;
        private System.Windows.Forms.DataGridViewTextBoxColumn ComponentName;
        private System.Windows.Forms.DataGridViewCheckBoxColumn LogMessage;
        private System.Windows.Forms.DataGridViewCheckBoxColumn LogException;
        private System.Windows.Forms.Label lblNote;
    }
}


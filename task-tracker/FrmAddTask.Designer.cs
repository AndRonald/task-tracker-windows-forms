namespace task_tracker
{
    partial class FrmAddTask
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
            label1 = new Label();
            txtDescriptionTask = new TextBox();
            btnAddTask = new Button();
            cmbTaskStatus = new ComboBox();
            label2 = new Label();
            cmbUsersName = new ComboBox();
            lblUserName = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 7);
            label1.Name = "label1";
            label1.Size = new Size(102, 15);
            label1.TabIndex = 0;
            label1.Text = "describe your task";
            // 
            // txtDescriptionTask
            // 
            txtDescriptionTask.Location = new Point(10, 24);
            txtDescriptionTask.Margin = new Padding(3, 2, 3, 2);
            txtDescriptionTask.Multiline = true;
            txtDescriptionTask.Name = "txtDescriptionTask";
            txtDescriptionTask.Size = new Size(396, 78);
            txtDescriptionTask.TabIndex = 1;
            // 
            // btnAddTask
            // 
            btnAddTask.BackColor = Color.PaleGreen;
            btnAddTask.Location = new Point(10, 208);
            btnAddTask.Margin = new Padding(3, 2, 3, 2);
            btnAddTask.Name = "btnAddTask";
            btnAddTask.Size = new Size(95, 22);
            btnAddTask.TabIndex = 2;
            btnAddTask.Text = "TO ADD";
            btnAddTask.UseVisualStyleBackColor = false;
            btnAddTask.Click += btnAddTask_Click;
            // 
            // cmbTaskStatus
            // 
            cmbTaskStatus.FormattingEnabled = true;
            cmbTaskStatus.Location = new Point(10, 128);
            cmbTaskStatus.Margin = new Padding(3, 2, 3, 2);
            cmbTaskStatus.Name = "cmbTaskStatus";
            cmbTaskStatus.Size = new Size(133, 23);
            cmbTaskStatus.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 110);
            label2.Name = "label2";
            label2.Size = new Size(62, 15);
            label2.TabIndex = 4;
            label2.Text = "task status";
            // 
            // cmbUsersName
            // 
            cmbUsersName.FormattingEnabled = true;
            cmbUsersName.Location = new Point(273, 128);
            cmbUsersName.Margin = new Padding(3, 2, 3, 2);
            cmbUsersName.Name = "cmbUsersName";
            cmbUsersName.Size = new Size(133, 23);
            cmbUsersName.TabIndex = 5;
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.Location = new Point(343, 110);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(63, 15);
            lblUserName.TabIndex = 6;
            lblUserName.Text = "User name";
            // 
            // FrmAddTask
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(416, 239);
            Controls.Add(lblUserName);
            Controls.Add(cmbUsersName);
            Controls.Add(label2);
            Controls.Add(cmbTaskStatus);
            Controls.Add(btnAddTask);
            Controls.Add(txtDescriptionTask);
            Controls.Add(label1);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmAddTask";
            Text = "FrmAddTask";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtDescriptionTask;
        private Button btnAddTask;
        private ComboBox cmbTaskStatus;
        private Label label2;
        private ComboBox cmbUsersName;
        private Label lblUserName;
    }
}
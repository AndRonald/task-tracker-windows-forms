namespace task_tracker
{
    partial class FrmAuth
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
            components = new System.ComponentModel.Container();
            contextMenuStrip1 = new ContextMenuStrip(components);
            lblEmail = new Label();
            lblTaskTracker = new Label();
            lblSenha = new Label();
            txtEmail = new TextBox();
            txtSenha = new TextBox();
            LOGIN = new Button();
            SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // lblEmail
            // 
            lblEmail.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEmail.Location = new Point(35, 97);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(93, 41);
            lblEmail.TabIndex = 2;
            lblEmail.Text = "E-mail";
            // 
            // lblTaskTracker
            // 
            lblTaskTracker.Font = new Font("Segoe UI Semibold", 26F, FontStyle.Bold);
            lblTaskTracker.Location = new Point(65, 9);
            lblTaskTracker.Name = "lblTaskTracker";
            lblTaskTracker.Size = new Size(260, 56);
            lblTaskTracker.TabIndex = 1;
            lblTaskTracker.Text = "TASK TRACKER";
            // 
            // lblSenha
            // 
            lblSenha.Font = new Font("Segoe UI", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSenha.Location = new Point(35, 153);
            lblSenha.Name = "lblSenha";
            lblSenha.Size = new Size(93, 41);
            lblSenha.TabIndex = 3;
            lblSenha.Text = "Senha";
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(134, 112);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(191, 23);
            txtEmail.TabIndex = 4;
            // 
            // txtSenha
            // 
            txtSenha.Location = new Point(134, 168);
            txtSenha.Name = "txtSenha";
            txtSenha.Size = new Size(191, 23);
            txtSenha.TabIndex = 5;
            // 
            // LOGIN
            // 
            LOGIN.Location = new Point(128, 229);
            LOGIN.Name = "LOGIN";
            LOGIN.Size = new Size(134, 36);
            LOGIN.TabIndex = 6;
            LOGIN.Text = "Login";
            LOGIN.UseVisualStyleBackColor = true;
            LOGIN.Click += LOGIN_Click;
            // 
            // FrmAuth
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(391, 311);
            Controls.Add(LOGIN);
            Controls.Add(txtSenha);
            Controls.Add(txtEmail);
            Controls.Add(lblSenha);
            Controls.Add(lblTaskTracker);
            Controls.Add(lblEmail);
            Name = "FrmAuth";
            Text = "FrmAuth";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ContextMenuStrip contextMenuStrip1;
        private Label lblEmail;
        private Label lblTaskTracker;
        private Label lblSenha;
        private TextBox txtEmail;
        private TextBox txtSenha;
        private Button LOGIN;
    }
}
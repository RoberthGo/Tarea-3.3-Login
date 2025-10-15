namespace GermanBDPrueba
{
    partial class registerUser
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
            panelRegister = new Panel();
            lblTitle = new Label();
            lblName = new Label();
            txtName = new TextBox();
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblConfirmPassword = new Label();
            txtConfirmPassword = new TextBox();
            chkShowPassword = new CheckBox();
            btnRegister = new Button();
            btnCancel = new Button();
            lblLoginLink = new Label();
            linkLogin = new LinkLabel();
            panelRegister.SuspendLayout();
            SuspendLayout();
            // 
            // panelRegister
            // 
            panelRegister.BackColor = Color.White;
            panelRegister.BorderStyle = BorderStyle.FixedSingle;
            panelRegister.Controls.Add(linkLogin);
            panelRegister.Controls.Add(lblLoginLink);
            panelRegister.Controls.Add(btnCancel);
            panelRegister.Controls.Add(btnRegister);
            panelRegister.Controls.Add(chkShowPassword);
            panelRegister.Controls.Add(txtConfirmPassword);
            panelRegister.Controls.Add(lblConfirmPassword);
            panelRegister.Controls.Add(txtPassword);
            panelRegister.Controls.Add(lblPassword);
            panelRegister.Controls.Add(txtUsername);
            panelRegister.Controls.Add(lblUsername);
            panelRegister.Controls.Add(txtEmail);
            panelRegister.Controls.Add(lblEmail);
            panelRegister.Controls.Add(txtLastName);
            panelRegister.Controls.Add(lblLastName);
            panelRegister.Controls.Add(txtName);
            panelRegister.Controls.Add(lblName);
            panelRegister.Controls.Add(lblTitle);
            panelRegister.Location = new Point(150, 20);
            panelRegister.Name = "panelRegister";
            panelRegister.Size = new Size(500, 610);
            panelRegister.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 122, 204);
            lblTitle.Location = new Point(130, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(240, 37);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Registro de Usuario";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 10F);
            lblName.Location = new Point(40, 80);
            lblName.Name = "lblName";
            lblName.Size = new Size(64, 19);
            lblName.TabIndex = 1;
            lblName.Text = "Nombre:";
            // 
            // txtName
            // 
            txtName.Font = new Font("Segoe UI", 10F);
            txtName.Location = new Point(40, 102);
            txtName.Name = "txtName";
            txtName.Size = new Size(420, 25);
            txtName.TabIndex = 2;
            // 
            // lblLastName
            // 
            lblLastName.AutoSize = true;
            lblLastName.Font = new Font("Segoe UI", 10F);
            lblLastName.Location = new Point(40, 140);
            lblLastName.Name = "lblLastName";
            lblLastName.Size = new Size(69, 19);
            lblLastName.TabIndex = 3;
            lblLastName.Text = "Apellido:";
            // 
            // txtLastName
            // 
            txtLastName.Font = new Font("Segoe UI", 10F);
            txtLastName.Location = new Point(40, 162);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(420, 25);
            txtLastName.TabIndex = 4;
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 10F);
            lblEmail.Location = new Point(40, 200);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(124, 19);
            lblEmail.TabIndex = 5;
            lblEmail.Text = "Correo Electrónico:";
            // 
            // txtEmail
            // 
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(40, 222);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(420, 25);
            txtEmail.TabIndex = 6;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new Font("Segoe UI", 10F);
            lblUsername.Location = new Point(40, 260);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(64, 19);
            lblUsername.TabIndex = 7;
            lblUsername.Text = "Usuario:";
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.Location = new Point(40, 282);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(420, 25);
            txtUsername.TabIndex = 8;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 10F);
            lblPassword.Location = new Point(40, 320);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(83, 19);
            lblPassword.TabIndex = 9;
            lblPassword.Text = "Contraseña:";
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(40, 342);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.Size = new Size(420, 25);
            txtPassword.TabIndex = 10;
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.Font = new Font("Segoe UI", 10F);
            lblConfirmPassword.Location = new Point(40, 380);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(147, 19);
            lblConfirmPassword.TabIndex = 11;
            lblConfirmPassword.Text = "Confirmar Contraseña:";
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Font = new Font("Segoe UI", 10F);
            txtConfirmPassword.Location = new Point(40, 402);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '●';
            txtConfirmPassword.Size = new Size(420, 25);
            txtConfirmPassword.TabIndex = 12;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Font = new Font("Segoe UI", 9F);
            chkShowPassword.Location = new Point(40, 440);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(130, 19);
            chkShowPassword.TabIndex = 13;
            chkShowPassword.Text = "Mostrar contraseña";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.FromArgb(40, 167, 69);
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(40, 480);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(200, 40);
            btnRegister.TabIndex = 14;
            btnRegister.Text = "Registrar";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Gray;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(260, 480);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(200, 40);
            btnCancel.TabIndex = 15;
            btnCancel.Text = "Cancelar";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblLoginLink
            // 
            lblLoginLink.AutoSize = true;
            lblLoginLink.Font = new Font("Segoe UI", 9F);
            lblLoginLink.Location = new Point(140, 545);
            lblLoginLink.Name = "lblLoginLink";
            lblLoginLink.Size = new Size(126, 15);
            lblLoginLink.TabIndex = 16;
            lblLoginLink.Text = "¿Ya tienes una cuenta?";
            // 
            // linkLogin
            // 
            linkLogin.AutoSize = true;
            linkLogin.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            linkLogin.LinkColor = Color.FromArgb(0, 122, 204);
            linkLogin.Location = new Point(272, 545);
            linkLogin.Name = "linkLogin";
            linkLogin.Size = new Size(86, 15);
            linkLogin.TabIndex = 17;
            linkLogin.TabStop = true;
            linkLogin.Text = "Inicia Sesión";
            linkLogin.LinkClicked += linkLogin_LinkClicked;
            // 
            // registerUser
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(240, 240, 240);
            ClientSize = new Size(800, 650);
            Controls.Add(panelRegister);
            Name = "registerUser";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Registro de Usuario - GermanBDPrueba";
            Load += registerUser_Load;
            panelRegister.ResumeLayout(false);
            panelRegister.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelRegister;
        private Label lblTitle;
        private Label lblName;
        private TextBox txtName;
        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblConfirmPassword;
        private TextBox txtConfirmPassword;
        private CheckBox chkShowPassword;
        private Button btnRegister;
        private Button btnCancel;
        private Label lblLoginLink;
        private LinkLabel linkLogin;
    }
}
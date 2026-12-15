namespace WinFormsApp1
{
    partial class LoginForm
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
            labelLogin = new Label();
            labelPassword = new Label();
            buttonAuth = new Button();
            textBoxLogin = new TextBox();
            textBoxPassword = new TextBox();
            checkBox1 = new CheckBox();
            SuspendLayout();
            // 
            // labelLogin
            // 
            labelLogin.AutoSize = true;
            labelLogin.Font = new Font("Consolas", 15F);
            labelLogin.Location = new Point(44, 77);
            labelLogin.Name = "labelLogin";
            labelLogin.Size = new Size(111, 36);
            labelLogin.TabIndex = 0;
            labelLogin.Text = "Логин:";
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Font = new Font("Consolas", 15F);
            labelPassword.Location = new Point(44, 201);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(127, 36);
            labelPassword.TabIndex = 1;
            labelPassword.Text = "Пароль:";
            // 
            // buttonAuth
            // 
            buttonAuth.AutoEllipsis = true;
            buttonAuth.BackColor = SystemColors.AppWorkspace;
            buttonAuth.Font = new Font("Consolas", 16F, FontStyle.Regular, GraphicsUnit.Point, 0);
            buttonAuth.Location = new Point(279, 341);
            buttonAuth.Name = "buttonAuth";
            buttonAuth.Size = new Size(248, 80);
            buttonAuth.TabIndex = 2;
            buttonAuth.Text = "Вход";
            buttonAuth.UseVisualStyleBackColor = false;
            buttonAuth.Click += buttonAuth_Click;
            // 
            // textBoxLogin
            // 
            textBoxLogin.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxLogin.Location = new Point(170, 77);
            textBoxLogin.Name = "textBoxLogin";
            textBoxLogin.Size = new Size(618, 45);
            textBoxLogin.TabIndex = 3;
            // 
            // textBoxPassword
            // 
            textBoxPassword.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBoxPassword.Location = new Point(170, 195);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.Size = new Size(618, 45);
            textBoxPassword.TabIndex = 4;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Font = new Font("Consolas", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            checkBox1.Location = new Point(44, 266);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(201, 27);
            checkBox1.TabIndex = 5;
            checkBox1.Text = "Показать пароль";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(checkBox1);
            Controls.Add(textBoxPassword);
            Controls.Add(textBoxLogin);
            Controls.Add(buttonAuth);
            Controls.Add(labelPassword);
            Controls.Add(labelLogin);
            Name = "LoginForm";
            Text = "Form2";
            Load += Form2_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelLogin;
        private Label labelPassword;
        private Button buttonAuth;
        private TextBox textBoxLogin;
        private TextBox textBoxPassword;
        private CheckBox checkBox1;
    }
}
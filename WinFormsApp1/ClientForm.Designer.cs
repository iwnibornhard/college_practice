namespace WinFormsApp1
{
    partial class ClientForm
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
            comboClientType = new ComboBox();
            textOrganizationName = new TextBox();
            textSurName = new TextBox();
            textFirstName = new TextBox();
            textPatronymic = new TextBox();
            comboInvestorType = new ComboBox();
            comboStatus = new ComboBox();
            textEmail = new TextBox();
            textPhone = new TextBox();
            buttonSave = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 22);
            label1.Name = "label1";
            label1.Size = new Size(109, 25);
            label1.TabIndex = 0;
            label1.Text = "Тип клиента";
            // 
            // comboClientType
            // 
            comboClientType.FormattingEnabled = true;
            comboClientType.Location = new Point(221, 22);
            comboClientType.Name = "comboClientType";
            comboClientType.Size = new Size(182, 33);
            comboClientType.TabIndex = 1;
            // 
            // textOrganizationName
            // 
            textOrganizationName.Location = new Point(221, 87);
            textOrganizationName.Name = "textOrganizationName";
            textOrganizationName.Size = new Size(150, 31);
            textOrganizationName.TabIndex = 2;
            // 
            // textSurName
            // 
            textSurName.Location = new Point(221, 155);
            textSurName.Name = "textSurName";
            textSurName.Size = new Size(150, 31);
            textSurName.TabIndex = 3;
            // 
            // textFirstName
            // 
            textFirstName.Location = new Point(221, 231);
            textFirstName.Name = "textFirstName";
            textFirstName.Size = new Size(150, 31);
            textFirstName.TabIndex = 4;
            // 
            // textPatronymic
            // 
            textPatronymic.Location = new Point(221, 310);
            textPatronymic.Name = "textPatronymic";
            textPatronymic.Size = new Size(150, 31);
            textPatronymic.TabIndex = 5;
            // 
            // comboInvestorType
            // 
            comboInvestorType.FormattingEnabled = true;
            comboInvestorType.Location = new Point(217, 384);
            comboInvestorType.Name = "comboInvestorType";
            comboInvestorType.Size = new Size(182, 33);
            comboInvestorType.TabIndex = 6;
            // 
            // comboStatus
            // 
            comboStatus.FormattingEnabled = true;
            comboStatus.Location = new Point(217, 452);
            comboStatus.Name = "comboStatus";
            comboStatus.Size = new Size(182, 33);
            comboStatus.TabIndex = 7;
            // 
            // textEmail
            // 
            textEmail.Location = new Point(221, 525);
            textEmail.Name = "textEmail";
            textEmail.Size = new Size(150, 31);
            textEmail.TabIndex = 8;
            // 
            // textPhone
            // 
            textPhone.Location = new Point(217, 585);
            textPhone.Name = "textPhone";
            textPhone.Size = new Size(150, 31);
            textPhone.TabIndex = 9;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(498, 613);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(112, 34);
            buttonSave.TabIndex = 10;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(70, 87);
            label2.Name = "label2";
            label2.Size = new Size(120, 25);
            label2.TabIndex = 11;
            label2.Text = "Организация";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(70, 158);
            label3.Name = "label3";
            label3.Size = new Size(85, 25);
            label3.TabIndex = 12;
            label3.Text = "Фамилия";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(70, 237);
            label4.Name = "label4";
            label4.Size = new Size(47, 25);
            label4.TabIndex = 13;
            label4.Text = "Имя";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(70, 313);
            label5.Name = "label5";
            label5.Size = new Size(88, 25);
            label5.TabIndex = 14;
            label5.Text = "Отчество";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(70, 387);
            label6.Name = "label6";
            label6.Size = new Size(131, 25);
            label6.TabIndex = 15;
            label6.Text = "Тип инвестора";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(70, 452);
            label7.Name = "label7";
            label7.Size = new Size(63, 25);
            label7.TabIndex = 16;
            label7.Text = "Статус";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(70, 531);
            label8.Name = "label8";
            label8.Size = new Size(54, 25);
            label8.TabIndex = 17;
            label8.Text = "Email";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(70, 591);
            label9.Name = "label9";
            label9.Size = new Size(62, 25);
            label9.TabIndex = 18;
            label9.Text = "Phone";
            // 
            // ClientForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(645, 673);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(buttonSave);
            Controls.Add(textPhone);
            Controls.Add(textEmail);
            Controls.Add(comboStatus);
            Controls.Add(comboInvestorType);
            Controls.Add(textPatronymic);
            Controls.Add(textFirstName);
            Controls.Add(textSurName);
            Controls.Add(textOrganizationName);
            Controls.Add(comboClientType);
            Controls.Add(label1);
            Name = "ClientForm";
            Text = "Клиент";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox comboClientType;
        private TextBox textOrganizationName;
        private TextBox textSurName;
        private TextBox textFirstName;
        private TextBox textPatronymic;
        private ComboBox comboInvestorType;
        private ComboBox comboStatus;
        private TextBox textEmail;
        private TextBox textPhone;
        private Button buttonSave;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
    }
}
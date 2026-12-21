namespace WinFormsApp1
{
    partial class FormEmployeecs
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
            textSurName = new TextBox();
            textFirstName = new TextBox();
            textPatronymic = new TextBox();
            textEmail = new TextBox();
            textPhone = new TextBox();
            dateEmployment = new DateTimePicker();
            buttonSave = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            SuspendLayout();
            // 
            // textSurName
            // 
            textSurName.Location = new Point(195, 71);
            textSurName.Name = "textSurName";
            textSurName.Size = new Size(150, 31);
            textSurName.TabIndex = 0;
            // 
            // textFirstName
            // 
            textFirstName.Location = new Point(195, 134);
            textFirstName.Name = "textFirstName";
            textFirstName.Size = new Size(150, 31);
            textFirstName.TabIndex = 1;
            // 
            // textPatronymic
            // 
            textPatronymic.Location = new Point(195, 203);
            textPatronymic.Name = "textPatronymic";
            textPatronymic.Size = new Size(150, 31);
            textPatronymic.TabIndex = 2;
            // 
            // textEmail
            // 
            textEmail.Location = new Point(195, 281);
            textEmail.Name = "textEmail";
            textEmail.Size = new Size(150, 31);
            textEmail.TabIndex = 3;
            // 
            // textPhone
            // 
            textPhone.Location = new Point(195, 344);
            textPhone.Name = "textPhone";
            textPhone.Size = new Size(150, 31);
            textPhone.TabIndex = 4;
            // 
            // dateEmployment
            // 
            dateEmployment.Location = new Point(195, 415);
            dateEmployment.Name = "dateEmployment";
            dateEmployment.Size = new Size(264, 31);
            dateEmployment.TabIndex = 5;
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(233, 474);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(112, 34);
            buttonSave.TabIndex = 6;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(87, 77);
            label1.Name = "label1";
            label1.Size = new Size(85, 25);
            label1.TabIndex = 7;
            label1.Text = "Фамилия";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(87, 140);
            label2.Name = "label2";
            label2.Size = new Size(47, 25);
            label2.TabIndex = 8;
            label2.Text = "Имя";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(87, 206);
            label3.Name = "label3";
            label3.Size = new Size(97, 25);
            label3.TabIndex = 9;
            label3.Text = "Отечество";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(87, 287);
            label4.Name = "label4";
            label4.Size = new Size(54, 25);
            label4.TabIndex = 10;
            label4.Text = "email";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(87, 350);
            label5.Name = "label5";
            label5.Size = new Size(81, 25);
            label5.TabIndex = 11;
            label5.Text = "Телефон";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(87, 415);
            label6.Name = "label6";
            label6.Size = new Size(105, 25);
            label6.TabIndex = 12;
            label6.Text = "Дата найма";
            // 
            // FormEmployeecs
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(470, 539);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(buttonSave);
            Controls.Add(dateEmployment);
            Controls.Add(textPhone);
            Controls.Add(textEmail);
            Controls.Add(textPatronymic);
            Controls.Add(textFirstName);
            Controls.Add(textSurName);
            Name = "FormEmployeecs";
            Text = "FormEmployeecs";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textSurName;
        private TextBox textFirstName;
        private TextBox textPatronymic;
        private TextBox textEmail;
        private TextBox textPhone;
        private DateTimePicker dateEmployment;
        private Button buttonSave;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
    }
}
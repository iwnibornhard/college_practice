namespace WinFormsApp1
{
    partial class QuotationForm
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
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            buttonSave = new Button();
            textVolumeSales = new TextBox();
            textClosingPrice = new TextBox();
            textOpeningPrice = new TextBox();
            textMinPrice = new TextBox();
            textMaxPrice = new TextBox();
            comboSecurity = new ComboBox();
            dateTrading = new DateTimePicker();
            SuspendLayout();
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(68, 317);
            label5.Name = "label5";
            label5.Size = new Size(69, 25);
            label5.TabIndex = 24;
            label5.Text = "Объём";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(68, 254);
            label4.Name = "label4";
            label4.Size = new Size(116, 25);
            label4.TabIndex = 23;
            label4.Text = "Оконч. Цена";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(68, 188);
            label3.Name = "label3";
            label3.Size = new Size(92, 25);
            label3.TabIndex = 22;
            label3.Text = "Нач. цена";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(68, 122);
            label2.Name = "label2";
            label2.Size = new Size(96, 25);
            label2.TabIndex = 21;
            label2.Text = "Мин. цена";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(68, 59);
            label1.Name = "label1";
            label1.Size = new Size(102, 25);
            label1.TabIndex = 20;
            label1.Text = "Макс. цена";
            // 
            // buttonSave
            // 
            buttonSave.Location = new Point(214, 408);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(112, 34);
            buttonSave.TabIndex = 19;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = true;
            buttonSave.Click += buttonSave_Click;
            // 
            // textVolumeSales
            // 
            textVolumeSales.Location = new Point(176, 311);
            textVolumeSales.Name = "textVolumeSales";
            textVolumeSales.Size = new Size(150, 31);
            textVolumeSales.TabIndex = 17;
            // 
            // textClosingPrice
            // 
            textClosingPrice.Location = new Point(176, 248);
            textClosingPrice.Name = "textClosingPrice";
            textClosingPrice.Size = new Size(150, 31);
            textClosingPrice.TabIndex = 16;
            // 
            // textOpeningPrice
            // 
            textOpeningPrice.Location = new Point(176, 185);
            textOpeningPrice.Name = "textOpeningPrice";
            textOpeningPrice.Size = new Size(150, 31);
            textOpeningPrice.TabIndex = 15;
            // 
            // textMinPrice
            // 
            textMinPrice.Location = new Point(176, 116);
            textMinPrice.Name = "textMinPrice";
            textMinPrice.Size = new Size(150, 31);
            textMinPrice.TabIndex = 14;
            // 
            // textMaxPrice
            // 
            textMaxPrice.Location = new Point(176, 53);
            textMaxPrice.Name = "textMaxPrice";
            textMaxPrice.Size = new Size(150, 31);
            textMaxPrice.TabIndex = 13;
            // 
            // comboSecurity
            // 
            comboSecurity.FormattingEnabled = true;
            comboSecurity.Location = new Point(12, 408);
            comboSecurity.Name = "comboSecurity";
            comboSecurity.Size = new Size(182, 33);
            comboSecurity.TabIndex = 25;
            // 
            // dateTrading
            // 
            dateTrading.Location = new Point(68, 361);
            dateTrading.Name = "dateTrading";
            dateTrading.Size = new Size(300, 31);
            dateTrading.TabIndex = 26;
            // 
            // QuotationForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(446, 539);
            Controls.Add(dateTrading);
            Controls.Add(comboSecurity);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(buttonSave);
            Controls.Add(textVolumeSales);
            Controls.Add(textClosingPrice);
            Controls.Add(textOpeningPrice);
            Controls.Add(textMinPrice);
            Controls.Add(textMaxPrice);
            Name = "QuotationForm";
            Text = "QuotationForm";
            Load += QuotationForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button buttonSave;
        private TextBox textVolumeSales;
        private TextBox textClosingPrice;
        private TextBox textOpeningPrice;
        private TextBox textMinPrice;
        private TextBox textMaxPrice;
        private ComboBox comboSecurity;
        private DateTimePicker dateTrading;
    }
}
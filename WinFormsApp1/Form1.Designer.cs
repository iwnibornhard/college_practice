namespace WinFormsApp1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabControl1 = new TabControl();
            tabClients = new TabPage();
            tabEmployees = new TabPage();
            dataGridView1 = new DataGridView();
            tabBrokerageAccounts = new TabPage();
            tabIssuers = new TabPage();
            dataGridView2 = new DataGridView();
            tabControl1.SuspendLayout();
            tabEmployees.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabClients);
            tabControl1.Controls.Add(tabEmployees);
            tabControl1.Controls.Add(tabBrokerageAccounts);
            tabControl1.Controls.Add(tabIssuers);
            tabControl1.Location = new Point(12, 12);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(870, 300);
            tabControl1.TabIndex = 0;
            tabControl1.SelectedIndexChanged += tabControl1_SelectedIndexChanged;
            // 
            // tabClients
            // 
            tabClients.Location = new Point(4, 34);
            tabClients.Name = "tabClients";
            tabClients.Padding = new Padding(3);
            tabClients.Size = new Size(862, 262);
            tabClients.TabIndex = 0;
            tabClients.Text = "Клиенты";
            tabClients.UseVisualStyleBackColor = true;
            // 
            // tabEmployees
            // 
            tabEmployees.Controls.Add(dataGridView1);
            tabEmployees.Location = new Point(4, 34);
            tabEmployees.Name = "tabEmployees";
            tabEmployees.Padding = new Padding(3);
            tabEmployees.Size = new Size(862, 262);
            tabEmployees.TabIndex = 1;
            tabEmployees.Text = "Брокеры";
            tabEmployees.UseVisualStyleBackColor = true;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(99, 118);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(856, 477);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // tabBrokerageAccounts
            // 
            tabBrokerageAccounts.Location = new Point(4, 34);
            tabBrokerageAccounts.Name = "tabBrokerageAccounts";
            tabBrokerageAccounts.Padding = new Padding(3);
            tabBrokerageAccounts.Size = new Size(862, 262);
            tabBrokerageAccounts.TabIndex = 2;
            tabBrokerageAccounts.Text = "Счета";
            tabBrokerageAccounts.UseVisualStyleBackColor = true;
            // 
            // tabIssuers
            // 
            tabIssuers.Location = new Point(4, 34);
            tabIssuers.Name = "tabIssuers";
            tabIssuers.Padding = new Padding(3);
            tabIssuers.Size = new Size(862, 262);
            tabIssuers.TabIndex = 3;
            tabIssuers.Text = "Эмитенты";
            tabIssuers.UseVisualStyleBackColor = true;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(16, 455);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 62;
            dataGridView2.Size = new Size(559, 314);
            dataGridView2.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1357, 837);
            Controls.Add(dataGridView2);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabEmployees.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabClients;
        private TabPage tabEmployees;
        private DataGridView dataGridView1;
        private TabPage tabBrokerageAccounts;
        private TabPage tabIssuers;
        private DataGridView dataGridView2;
    }
}

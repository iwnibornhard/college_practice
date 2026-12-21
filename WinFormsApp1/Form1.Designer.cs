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
            tabSecurities = new TabPage();
            tabTradingPlatforms = new TabPage();
            tabQuotations = new TabPage();
            tabDividend = new TabPage();
            tabOrder = new TabPage();
            tabDeal = new TabPage();
            dataGridView2 = new DataGridView();
            dataGridView3 = new DataGridView();
            button1 = new Button();
            button2 = new Button();
            buttonAdd = new Button();
            buttonUpdate = new Button();
            buttonDelete = new Button();
            tabControl1.SuspendLayout();
            tabEmployees.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabClients);
            tabControl1.Controls.Add(tabEmployees);
            tabControl1.Controls.Add(tabBrokerageAccounts);
            tabControl1.Controls.Add(tabIssuers);
            tabControl1.Controls.Add(tabSecurities);
            tabControl1.Controls.Add(tabTradingPlatforms);
            tabControl1.Controls.Add(tabQuotations);
            tabControl1.Controls.Add(tabDividend);
            tabControl1.Controls.Add(tabOrder);
            tabControl1.Controls.Add(tabDeal);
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
            dataGridView1.CellMouseClick += dataGridView1_CellMouseClick;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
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
            // tabSecurities
            // 
            tabSecurities.Location = new Point(4, 34);
            tabSecurities.Name = "tabSecurities";
            tabSecurities.Padding = new Padding(3);
            tabSecurities.Size = new Size(862, 262);
            tabSecurities.TabIndex = 4;
            tabSecurities.Text = "Ценные бумаги";
            tabSecurities.UseVisualStyleBackColor = true;
            // 
            // tabTradingPlatforms
            // 
            tabTradingPlatforms.Location = new Point(4, 34);
            tabTradingPlatforms.Name = "tabTradingPlatforms";
            tabTradingPlatforms.Padding = new Padding(3);
            tabTradingPlatforms.Size = new Size(862, 262);
            tabTradingPlatforms.TabIndex = 5;
            tabTradingPlatforms.Text = "Торговые площадки";
            tabTradingPlatforms.UseVisualStyleBackColor = true;
            // 
            // tabQuotations
            // 
            tabQuotations.Location = new Point(4, 34);
            tabQuotations.Name = "tabQuotations";
            tabQuotations.Padding = new Padding(3);
            tabQuotations.Size = new Size(862, 262);
            tabQuotations.TabIndex = 6;
            tabQuotations.Text = "Котировки";
            tabQuotations.UseVisualStyleBackColor = true;
            // 
            // tabDividend
            // 
            tabDividend.Location = new Point(4, 34);
            tabDividend.Name = "tabDividend";
            tabDividend.Padding = new Padding(3);
            tabDividend.Size = new Size(862, 262);
            tabDividend.TabIndex = 7;
            tabDividend.Text = "Дивиденды";
            tabDividend.UseVisualStyleBackColor = true;
            // 
            // tabOrder
            // 
            tabOrder.Location = new Point(4, 34);
            tabOrder.Name = "tabOrder";
            tabOrder.Padding = new Padding(3);
            tabOrder.Size = new Size(862, 262);
            tabOrder.TabIndex = 8;
            tabOrder.Text = "Ордеры";
            tabOrder.UseVisualStyleBackColor = true;
            // 
            // tabDeal
            // 
            tabDeal.Location = new Point(4, 34);
            tabDeal.Name = "tabDeal";
            tabDeal.Padding = new Padding(3);
            tabDeal.Size = new Size(862, 262);
            tabDeal.TabIndex = 9;
            tabDeal.Text = "Сделки";
            tabDeal.UseVisualStyleBackColor = true;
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
            // dataGridView3
            // 
            dataGridView3.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView3.Location = new Point(644, 455);
            dataGridView3.Name = "dataGridView3";
            dataGridView3.RowHeadersWidth = 62;
            dataGridView3.Size = new Size(559, 314);
            dataGridView3.TabIndex = 1;
            // 
            // button1
            // 
            button1.BackColor = Color.DarkSeaGreen;
            button1.Location = new Point(16, 362);
            button1.Name = "button1";
            button1.Size = new Size(160, 36);
            button1.TabIndex = 2;
            button1.Text = "Заблокировать ";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.DarkSeaGreen;
            button2.Location = new Point(202, 362);
            button2.Name = "button2";
            button2.Size = new Size(160, 36);
            button2.TabIndex = 3;
            button2.Text = "Заблокировать ";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // buttonAdd
            // 
            buttonAdd.Location = new Point(782, 364);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(122, 34);
            buttonAdd.TabIndex = 4;
            buttonAdd.Text = "Добавить";
            buttonAdd.UseVisualStyleBackColor = true;
            buttonAdd.Click += buttonAdd_Click;
            // 
            // buttonUpdate
            // 
            buttonUpdate.Location = new Point(939, 364);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(122, 34);
            buttonUpdate.TabIndex = 5;
            buttonUpdate.Text = "Изменить";
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // buttonDelete
            // 
            buttonDelete.Location = new Point(1101, 364);
            buttonDelete.Name = "buttonDelete";
            buttonDelete.Size = new Size(122, 34);
            buttonDelete.TabIndex = 6;
            buttonDelete.Text = "Удалить";
            buttonDelete.UseVisualStyleBackColor = true;
            buttonDelete.Click += buttonDelete_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(1357, 837);
            Controls.Add(buttonDelete);
            Controls.Add(buttonUpdate);
            Controls.Add(buttonAdd);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(dataGridView3);
            Controls.Add(dataGridView2);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabEmployees.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView3).EndInit();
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
        private TabPage tabSecurities;
        private TabPage tabTradingPlatforms;
        private TabPage tabQuotations;
        private TabPage tabDividend;
        private DataGridView dataGridView3;
        private TabPage tabOrder;
        private TabPage tabDeal;
        private Button button1;
        private Button button2;
        private Button buttonAdd;
        private Button buttonUpdate;
        private Button buttonDelete;
    }
}

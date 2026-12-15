using Microsoft.EntityFrameworkCore;
using WinFormsApp1.Data;
using WinFormsApp1.Models;
using WinFormsApp1.Services;
using System;
using System.Linq;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private readonly IDbContextFactory<AppDbContext> _factory;

        public Form1(IDbContextFactory<AppDbContext> factory)
        {
            InitializeComponent();
            _factory = factory;
            LoadData();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Клиентское приложение";
            dataGridView1.Dock = DockStyle.Top;
            tabControl1.Dock = DockStyle.Fill;
            dataGridView1.Height = 300;


            Controls.Add(tabControl1);
            Controls.Add(dataGridView1);
        }

        private async void LoadData()
        {

            if (tabControl1.SelectedIndex == 0)
            {
                using (var context = _factory.CreateDbContext())
                {

                    await context.Clients.LoadAsync();
                    dataGridView1.DataSource = context.Clients.Local.ToBindingList();
                    dataGridView1.Columns["BrokerageAccounts"].Visible = false;
                    dataGridView2.Hide();

                }
            }
            if (tabControl1.SelectedIndex == 1)
            {
                using (var context = _factory.CreateDbContext())
                {

                    await context.Employees.LoadAsync();
                    dataGridView1.DataSource = context.Employees.Local.ToBindingList();
                    dataGridView1.Columns["BrokerageAccounts"].Visible = false;
                    dataGridView2.Hide();

                }
            }
            if (tabControl1.SelectedIndex == 2)
            {
                using (var context = _factory.CreateDbContext())
                {

                    await context.BrokerageAccounts.LoadAsync();
                    dataGridView1.DataSource = context.BrokerageAccounts.Local.ToBindingList();
                    dataGridView1.Columns["BrokerageAccountSecurities"].Visible = false;
                    dataGridView1.Columns["IdclientNavigation"].Visible = false;
                    dataGridView1.Columns["IdemployeeNavigation"].Visible = false;
                    dataGridView1.Columns["OrderTables"].Visible = false;
                    dataGridView2.Hide();


                }
            }
            if (tabControl1.SelectedIndex == 3)
            {
                using (var context = _factory.CreateDbContext())
                {

                    await context.Issuers.LoadAsync();
                    dataGridView1.DataSource = context.Issuers.Local.ToBindingList();
                    dataGridView1.Columns["IssuerEconomySectors"].Visible = false;
                    dataGridView1.Columns["Securities"].Visible = false;
                    dataGridView2.Show();

                    /*
                    await context.Securities.LoadAsync();
                    dataGridView2.DataSource = context.Securities.Local.ToBindingList().Where();
                    */
                }
            }
        }

        private async void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (tabControl1.SelectedIndex == 3)
            {
                if (e.RowIndex < 0) return;

                var issuerId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["IDissuer"].Value);
                using (var context = _factory.CreateDbContext())
                {
                    var securities = await context.Securities
                        .AsNoTracking()
                        .Where(s => s.Idissuer == issuerId)
                        .ToListAsync();

                    dataGridView2.DataSource = securities;
                    dataGridView2.Columns["BrokerageAccountSecurities"].Visible = false;
                    dataGridView2.Columns["Dividends"].Visible = false;
                    dataGridView2.Columns["IdissuerNavigation"].Visible = false;
                    dataGridView2.Columns["TradingPlatformSecurities"].Visible = false;




                }
            }
        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

    }
}

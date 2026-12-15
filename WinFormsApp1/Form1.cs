using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp1.Data;
using WinFormsApp1.Models;
using WinFormsApp1.Services;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        private readonly string _userLogin;

        private readonly IDbContextFactory<AppDbContext> _factory;

        public Form1(IDbContextFactory<AppDbContext> factory, string userLogin)
        {
            InitializeComponent();
            _factory = factory;
            _userLogin = userLogin;
            LoadData();
            ConfigureTabs();

        }
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = $"Клиентское приложение. {_userLogin}";
            dataGridView1.Dock = DockStyle.Top;
            tabControl1.Dock = DockStyle.Fill;
            dataGridView1.Height = 300;
            dataGridView1.ReadOnly = true;

            Controls.Add(tabControl1);
            Controls.Add(dataGridView1);
        }

        private async void LoadData()
        {

            if (tabControl1.SelectedTab == tabClients)
            {
                using (var context = _factory.CreateDbContext())
                {

                    await context.Clients.LoadAsync();
                    dataGridView1.DataSource = context.Clients.Local.ToBindingList();
                    dataGridView1.Columns["BrokerageAccounts"].Visible = false;
                    dataGridView2.Show();

                }
            }
            if (tabControl1.SelectedTab == tabEmployees)
            {
                using (var context = _factory.CreateDbContext())
                {

                    await context.Employees.LoadAsync();
                    dataGridView1.DataSource = context.Employees.Local.ToBindingList();
                    dataGridView1.Columns["BrokerageAccounts"].Visible = false;
                    dataGridView2.Show();

                }
            }
            if (tabControl1.SelectedTab == tabBrokerageAccounts)
            {
                using (var context = _factory.CreateDbContext())
                {

                    await context.BrokerageAccounts.LoadAsync();
                    dataGridView1.DataSource = context.BrokerageAccounts.Local.ToBindingList();
                    dataGridView1.Columns["BrokerageAccountSecurities"].Visible = false;
                    dataGridView1.Columns["IdclientNavigation"].Visible = false;
                    dataGridView1.Columns["IdemployeeNavigation"].Visible = false;
                    dataGridView1.Columns["OrderTables"].Visible = false;
                    dataGridView2.Show();
                    

                }
            }
            if (tabControl1.SelectedTab == tabIssuers)
            {
                using (var context = _factory.CreateDbContext())
                {

                    await context.Issuers.LoadAsync();
                    dataGridView1.DataSource = context.Issuers.Local.ToBindingList();
                    dataGridView1.Columns["IssuerEconomySectors"].Visible = false;
                    dataGridView1.Columns["Securities"].Visible = false;
                    dataGridView2.Show();


                    await context.Securities.LoadAsync();
                    dataGridView2.DataSource = context.Securities.Local.ToBindingList();

                }
            }
            if (tabControl1.SelectedTab == tabSecurities)
            {
                using (var context = _factory.CreateDbContext())
                {

                    await context.Securities.LoadAsync();
                    dataGridView1.DataSource = context.Securities.Local.ToBindingList();
                    dataGridView1.Columns["Dividends"].Visible = false;
                    dataGridView1.Columns["IdissuerNavigation"].Visible = false;
                    dataGridView1.Columns["TradingPlatformSecurities"].Visible = false;
                    dataGridView1.Columns["BrokerageAccountSecurities"].Visible = false;

                    dataGridView2.Show();

                }
            }
            if (tabControl1.SelectedTab == tabTradingPlatforms)
            {
                using (var context = _factory.CreateDbContext())
                {

                    await context.TradingPlatforms.LoadAsync();
                    dataGridView1.DataSource = context.TradingPlatforms.Local.ToBindingList();
                    dataGridView1.Columns["TradingPlatformSecurities"].Visible = false;
                }
            }
            if (tabControl1.SelectedTab == tabQuotations)
            {
                using (var context = _factory.CreateDbContext())
                {

                    await context.Quotations.LoadAsync();
                    dataGridView1.DataSource = context.Quotations.Local.ToBindingList();
                    dataGridView1.Columns["IdtradingPlatformSecuritiesNavigation"].Visible = false;
                }
            }
            if (tabControl1.SelectedTab == tabDividend)
            {
                using (var context = _factory.CreateDbContext())
                {
                    await context.Dividends.LoadAsync();
                    dataGridView1.DataSource = context.Dividends.Local.ToBindingList();
                    dataGridView1.Columns["IdsecuritiesNavigation"].Visible = false;

                }
            }
        }

        private async void dataGridView1_CellMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {

            if (tabControl1.SelectedTab == tabIssuers)
            {
                if (e.RowIndex < 0) return;

                var selectedIssuer = (Issuer)dataGridView1.Rows[e.RowIndex].DataBoundItem;
                var issuerId = selectedIssuer.Idissuer;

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
        private void ConfigureTabs()
        {
            // Remove all role-specific tabs first
            tabControl1.TabPages.Remove(tabClients);
            tabControl1.TabPages.Remove(tabBrokerageAccounts);
            tabControl1.TabPages.Remove(tabEmployees);
            tabControl1.TabPages.Remove(tabQuotations);
            tabControl1.TabPages.Remove(tabSecurities);
            tabControl1.TabPages.Remove(tabIssuers);
            tabControl1.TabPages.Remove(tabDividend);
            tabControl1.TabPages.Remove(tabTradingPlatforms);

            //зашел под логином администратора - имеет доступ к:
            /* - брокерским счетам
             * - клиентам
             * - брокерам
             * - ценным бумагам на счетах
             * - котировки
             * - дивиденды
             * - биржам
             * - ценным бумагам
             */
            if (_userLogin == "AdminLogin")
            {
                tabControl1.TabPages.Add(tabClients);
                tabControl1.TabPages.Add(tabBrokerageAccounts);
                tabControl1.TabPages.Add(tabEmployees);
                tabControl1.TabPages.Add(tabQuotations);
                tabControl1.TabPages.Add(tabDividend);
                tabControl1.TabPages.Add(tabTradingPlatforms);
                tabControl1.TabPages.Add(tabIssuers);
                tabControl1.TabPages.Add(tabSecurities);


            }
            //зашел под логином брокера - имеет доступ к:
            /* - брокерские счёта
             * - клиент
             * - ценным бумагам на счетах
             * - ордерам
             * - сделкам
             * - ценным бумагам
             * - дивидендам
             */
            else if (_userLogin == "BrokerLogin")
            {
                tabControl1.TabPages.Add(tabClients);
                tabControl1.TabPages.Add(tabBrokerageAccounts);
                tabControl1.TabPages.Add(tabDividend);
                tabControl1.TabPages.Add(tabTradingPlatforms);
                tabControl1.TabPages.Add(tabIssuers);
                tabControl1.TabPages.Add(tabSecurities);

            }
            //зашел под логином аналитика - имеет доступ к:
            /* - ценным бумагам
             * - эконом. секторам
             * - эмитентам
             * - котировкам
             * - дивидендам
             * - биржам
             */
            else if (_userLogin == "AnalystLogin")
            {
                tabControl1.TabPages.Add(tabQuotations);
                tabControl1.TabPages.Add(tabDividend);
                tabControl1.TabPages.Add(tabTradingPlatforms);
                tabControl1.TabPages.Add(tabIssuers);
                tabControl1.TabPages.Add(tabSecurities);

            }
        }
        private async void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {

            if (tabControl1.SelectedTab == tabIssuers)
            {
                if (dataGridView1.CurrentRow?.DataBoundItem is not Issuer issuer)
                    return;
                var selectedIssuer = (Issuer)dataGridView1.CurrentRow.DataBoundItem;
                if (selectedIssuer == null) return;

                var issuerId = selectedIssuer.Idissuer;

                using (var context = _factory.CreateDbContext())
                {
                    var securities = await context.Securities
                        .AsNoTracking()
                        .Where(s => s.Idissuer == issuerId)
                        .ToListAsync();

                    dataGridView2.DataSource = securities;
                }
            }

            if (tabControl1.SelectedTab == tabClients)
            {
                if (dataGridView1.CurrentRow?.DataBoundItem is not Client client)
                    return;
                var selectedClient = (Client)dataGridView1.CurrentRow.DataBoundItem;
                if (selectedClient == null) return;

                var clientId = selectedClient.Idclient;

                using (var context = _factory.CreateDbContext())
                {
                    var accounts = await context.BrokerageAccounts
                        .AsNoTracking()
                        .Where(ba => ba.Idclient == clientId)
                        .ToListAsync();

                    dataGridView2.DataSource = accounts;
                }
            }

            if (tabControl1.SelectedTab == tabEmployees)
            {
                if (dataGridView1.CurrentRow?.DataBoundItem is not Employee employee)
                    return;
                var selectedEmployee = (Employee)dataGridView1.CurrentRow.DataBoundItem;
                if (selectedEmployee == null) return;

                var employeeId = selectedEmployee.Idemployee;

                using (var context = _factory.CreateDbContext())
                {
                    var accounts = await context.BrokerageAccounts
                        .AsNoTracking()
                        .Where(ba => ba.Idemployee == employeeId)
                        .ToListAsync();

                    dataGridView2.DataSource = accounts;
                }
            }

            if (tabControl1.SelectedTab == tabBrokerageAccounts)
            {
                if (dataGridView1.CurrentRow?.DataBoundItem is not BrokerageAccount account)
                    return;
                var selectedAccount = (BrokerageAccount)dataGridView1.CurrentRow.DataBoundItem;
                if (selectedAccount == null) return;

                var employeeId = selectedAccount.Idemployee;

                using (var context = _factory.CreateDbContext())
                {
                    var accounts = await context.Employees
                        .AsNoTracking()
                        .Where(e => e.Idemployee == employeeId)
                        .ToListAsync();

                    dataGridView2.DataSource = accounts;
                }
            }
        }
    }
}

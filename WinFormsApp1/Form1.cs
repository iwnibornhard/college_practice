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
                    dataGridView3.Hide();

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
                    dataGridView3.Hide();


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
                    dataGridView3.Show();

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
                    dataGridView3.Show();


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
                    dataGridView3.Show();

                }
            }
            if (tabControl1.SelectedTab == tabTradingPlatforms)
            {
                using (var context = _factory.CreateDbContext())
                {

                    await context.TradingPlatforms.LoadAsync();
                    dataGridView1.DataSource = context.TradingPlatforms.Local.ToBindingList();
                    dataGridView1.Columns["TradingPlatformSecurities"].Visible = false;
                    dataGridView2.Hide();
                    dataGridView3.Hide();
                }
            }
            if (tabControl1.SelectedTab == tabQuotations)
            {
                using (var context = _factory.CreateDbContext())
                {

                    await context.Quotations.LoadAsync();
                    dataGridView1.DataSource = context.Quotations.Local.ToBindingList();
                    dataGridView1.Columns["IdtradingPlatformSecuritiesNavigation"].Visible = false;
                    dataGridView2.Show();
                    dataGridView3.Show();
                }
            }
            if (tabControl1.SelectedTab == tabDividend)
            {
                using (var context = _factory.CreateDbContext())
                {
                    await context.Dividends.LoadAsync();
                    dataGridView1.DataSource = context.Dividends.Local.ToBindingList();
                    dataGridView1.Columns["IdsecuritiesNavigation"].Visible = false;
                    dataGridView2.Show();
                    dataGridView3.Hide();

                }
            }
            if (tabControl1.SelectedTab == tabOrder)
            {
                using (var context = _factory.CreateDbContext())
                {
                    await context.OrderTables.LoadAsync();
                    dataGridView1.DataSource = context.OrderTables.Local.ToBindingList();
                    dataGridView1.Columns["Deals"].Visible = false;
                    dataGridView1.Columns["IdbrokerageAccountNavigation"].Visible = false;
                    dataGridView1.Columns["IdtradingPlatformSecuritiesNavigation"].Visible = false;

                    dataGridView2.Show();
                    dataGridView3.Show();

                }
            }
            if (tabControl1.SelectedTab == tabDeal)
            {
                using (var context = _factory.CreateDbContext())
                {
                    await context.Deals.LoadAsync();
                    dataGridView1.DataSource = context.Deals.Local.ToBindingList();
                    dataGridView1.Columns["IdorderNavigation"].Visible = false;

                    dataGridView2.Hide();
                    dataGridView3.Hide();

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
            tabControl1.TabPages.Remove(tabOrder);
            tabControl1.TabPages.Remove(tabDeal);
            button1.Hide();
            button2.Hide();
            buttonAdd.Hide();
            buttonUpdate.Hide();
            buttonDelete.Hide();

            //зашел под логином администратора - имеет доступ к:
            /* - брокерским счетам
             * - клиентам
             * - брокерам
             * - ценным бумагам на счетах
             * - котировки
             * - дивиденды
             * - биржам
             * - ценным бумагам
             * 
             * Может редактировать клиентов, брокеров, счета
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
             * 
             * Может редактировать брокерские счета, ордеры, сделки.
             */
            else if (_userLogin == "BrokerLogin")
            {
                tabControl1.TabPages.Add(tabClients);
                tabControl1.TabPages.Add(tabBrokerageAccounts);
                tabControl1.TabPages.Add(tabDividend);
                tabControl1.TabPages.Add(tabTradingPlatforms);
                tabControl1.TabPages.Add(tabIssuers);
                tabControl1.TabPages.Add(tabSecurities);
                tabControl1.TabPages.Add(tabOrder);
                tabControl1.TabPages.Add(tabDeal);

            }
            //зашел под логином аналитика - имеет доступ к:
            /* - ценным бумагам
             * - эконом. секторам
             * - эмитентам
             * - котировкам
             * - дивидендам
             * - биржам
             * 
             * Может редактировать эмитенты, ценные бумаги, биржи, котировки, дивиденды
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
                button1.Hide();
                button2.Hide();
                buttonAdd.Hide();
                buttonUpdate.Hide();
                buttonDelete.Hide();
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
                    dataGridView2.Columns["Dividends"].Visible = false;
                    dataGridView2.Columns["IdissuerNavigation"].Visible = false;
                    dataGridView2.Columns["TradingPlatformSecurities"].Visible = false;
                    dataGridView2.Columns["BrokerageAccountSecurities"].Visible = false;
                }
            }

            if (tabControl1.SelectedTab == tabClients)
            {
                button1.Hide();
                button2.Hide();
                buttonAdd.Hide();
                buttonUpdate.Hide();
                buttonDelete.Hide();
                if (dataGridView1.CurrentRow?.DataBoundItem is not Client client)
                    return;
                var selectedClient = (Client)dataGridView1.CurrentRow.DataBoundItem;
                if (selectedClient == null) return;

                if (_userLogin == "AdminLogin")
                {
                    button1.Show();
                    buttonAdd.Show();
                    buttonUpdate.Show();
                    buttonDelete.Show();
                    if (selectedClient.Status == "Заблокирован")
                    {
                        button1.Text = "Разблокировать";
                        button1.BackColor = Color.DarkSeaGreen;
                    }
                    else
                    {
                        button1.Text = "Заблокировать";
                        button1.BackColor = Color.IndianRed;
                    }
                }
                var clientId = selectedClient.Idclient;

                using (var context = _factory.CreateDbContext())
                {
                    var accounts = await context.BrokerageAccounts
                        .AsNoTracking()
                        .Where(ba => ba.Idclient == clientId)
                        .ToListAsync();

                    dataGridView2.DataSource = accounts;
                    dataGridView2.Columns["BrokerageAccountSecurities"].Visible = false;
                    dataGridView2.Columns["IdclientNavigation"].Visible = false;
                    dataGridView2.Columns["IdemployeeNavigation"].Visible = false;
                    dataGridView2.Columns["OrderTables"].Visible = false;
                }
            }

            if (tabControl1.SelectedTab == tabEmployees)
            {
                button1.Hide();
                button2.Hide();
                buttonAdd.Hide();
                buttonUpdate.Hide();
                buttonDelete.Hide();
                if (dataGridView1.CurrentRow?.DataBoundItem is not Employee employee)
                    return;
                var selectedEmployee = (Employee)dataGridView1.CurrentRow.DataBoundItem;
                if (selectedEmployee == null) return;

                if (_userLogin == "AdminLogin")
                {
                    buttonAdd.Show();
                    buttonUpdate.Show();
                    buttonDelete.Show();
                }

                var employeeId = selectedEmployee.Idemployee;

                using (var context = _factory.CreateDbContext())
                {
                    var accounts = await context.BrokerageAccounts
                        .AsNoTracking()
                        .Where(ba => ba.Idemployee == employeeId)
                        .ToListAsync();

                    dataGridView2.DataSource = accounts;
                    dataGridView2.DataSource = accounts;
                    dataGridView2.Columns["BrokerageAccountSecurities"].Visible = false;
                    dataGridView2.Columns["IdclientNavigation"].Visible = false;
                    dataGridView2.Columns["IdemployeeNavigation"].Visible = false;
                    dataGridView2.Columns["OrderTables"].Visible = false;
                }
            }

            if (tabControl1.SelectedTab == tabBrokerageAccounts)
            {
                button1.Hide();
                button2.Hide();
                buttonAdd.Hide();
                buttonUpdate.Hide();
                buttonDelete.Hide();
                if (dataGridView1.CurrentRow?.DataBoundItem is not BrokerageAccount account)
                    return;
                var selectedAccount = (BrokerageAccount)dataGridView1.CurrentRow.DataBoundItem;
                if (selectedAccount == null) return;
                if (_userLogin == "AdminLogin" || _userLogin == "BrokerLogin")
                {
                    button1.Show();
                    if (selectedAccount.Status == "Неактивен" || selectedAccount.Status == "Заблокирован")
                    {
                        button1.Text = "Активировать";
                        button1.BackColor = Color.DarkSeaGreen;
                    }
                    else if (selectedAccount.Status == "Активен")
                    {
                        button1.Text = "Деактивировать";
                        button1.BackColor = Color.IndianRed;
                    }
                    button2.Show();
                    button2.Text = "Заблокировать";
                    button2.BackColor = Color.IndianRed;

                }
                var employeeId = selectedAccount.Idemployee;
                var clientId = selectedAccount.Idclient;

                using (var context = _factory.CreateDbContext())
                {
                    var employees = await context.Employees
                        .AsNoTracking()
                        .Where(e => e.Idemployee == employeeId)
                        .ToListAsync();
                    var clients = await context.Clients
                        .AsNoTracking()
                        .Where(c => c.Idclient == clientId)
                        .ToListAsync();

                    dataGridView2.DataSource = employees;
                    dataGridView3.DataSource = clients;
                    dataGridView2.Columns["BrokerageAccounts"].Visible = false;
                    dataGridView3.Columns["BrokerageAccounts"].Visible = false;

                }
            }

            if (tabControl1.SelectedTab == tabIssuers)
            {
                button1.Hide();
                button2.Hide();
                buttonAdd.Hide();
                buttonUpdate.Hide();
                buttonDelete.Hide();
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
                    dataGridView2.Columns["Dividends"].Visible = false;
                    dataGridView2.Columns["IdissuerNavigation"].Visible = false;
                    dataGridView2.Columns["TradingPlatformSecurities"].Visible = false;
                    dataGridView2.Columns["BrokerageAccountSecurities"].Visible = false;

                    var name = selectedIssuer.Name;
                    var sectors = await context.VwIssuerEconomySectorTies
                        .AsNoTracking()
                        .Where(IES => IES.Эмитент == name)
                        .ToListAsync();
                    dataGridView3.DataSource = sectors;
                }
            }

            if (tabControl1.SelectedTab == tabQuotations)
            {
                button1.Hide();
                button2.Hide();
                buttonAdd.Hide();
                buttonUpdate.Hide();
                buttonDelete.Hide();
                if (dataGridView1.CurrentRow?.DataBoundItem is not Quotation quotation)
                    return;
                var selectedQuotation = (Quotation)dataGridView1.CurrentRow.DataBoundItem;
                if (selectedQuotation == null) return;

                if (_userLogin == "AnalystLogin")
                {
                    buttonAdd.Show();
                    buttonUpdate.Show();
                    buttonDelete.Show();
                }

                var tpsId = selectedQuotation.IdtradingPlatformSecurities;

                using (var context = _factory.CreateDbContext())
                {
                    int securityId = await context.TradingPlatformSecurities
                        .AsNoTracking()
                        .Where(tps => tps.IdtradingPlatformSecurities == tpsId)
                        .Select(tps => tps.Idsecurities)
                        .FirstAsync();

                    int tpID = await context.TradingPlatformSecurities
                        .AsNoTracking()
                        .Where(tps => tps.IdtradingPlatformSecurities == tpsId)
                        .Select(tps => tps.IdtradingPlatform)
                        .FirstAsync();
                    var tradingPlatforms = await context.TradingPlatforms
                        .AsNoTracking()
                        .Where(tp => tp.IdtradingPlatform == tpID)
                        .ToListAsync();
                    var security = await context.Securities
                        .AsNoTracking()
                        .Where(s => s.Idsecurities == securityId)
                        .ToListAsync();
                    dataGridView2.DataSource = tradingPlatforms;
                    dataGridView3.DataSource = security;
                    dataGridView3.Columns["Dividends"].Visible = false;
                    dataGridView3.Columns["IdissuerNavigation"].Visible = false;
                    dataGridView3.Columns["TradingPlatformSecurities"].Visible = false;
                    dataGridView3.Columns["BrokerageAccountSecurities"].Visible = false;
                }
            }

            if (tabControl1.SelectedTab == tabSecurities)
            {
                button1.Hide();
                button2.Hide();
                buttonAdd.Hide();
                buttonUpdate.Hide();
                buttonDelete.Hide();
                if (dataGridView1.CurrentRow?.DataBoundItem is not Security security)
                    return;
                var selectedSecurity = (Security)dataGridView1.CurrentRow.DataBoundItem;
                if (selectedSecurity == null) return;

                var securityId = selectedSecurity.Idsecurities;
                var issuerId = selectedSecurity.Idissuer;


                using (var context = _factory.CreateDbContext())
                {
                    var TPsecurities = await context.TradingPlatformSecurities
                        .AsNoTracking()
                        .Where(tps => tps.Idsecurities == securityId)
                        .ToListAsync();
                    dataGridView2.DataSource = TPsecurities;
                    dataGridView2.Columns["IdsecuritiesNavigation"].Visible = false;
                    dataGridView2.Columns["IdtradingPlatformNavigation"].Visible = false;
                    dataGridView2.Columns["OrderTables"].Visible = false;
                    dataGridView2.Columns["Quotations"].Visible = false;

                    var issuers = await context.Issuers
                        .AsNoTracking()
                        .Where(i => i.Idissuer == issuerId)
                        .ToListAsync();
                    dataGridView3.DataSource = issuers;
                    dataGridView3.Columns["IssuerEconomySectors"].Visible = false;
                    dataGridView3.Columns["Securities"].Visible = false;
                }
            }
            if (tabControl1.SelectedTab == tabDividend)
            {
                button1.Hide();
                button2.Hide();
                buttonAdd.Hide();
                buttonUpdate.Hide();
                buttonDelete.Hide();
                if (dataGridView1.CurrentRow?.DataBoundItem is not Dividend dividend)
                    return;
                var selectedDividend = (Dividend)dataGridView1.CurrentRow.DataBoundItem;
                if (selectedDividend == null) return;


                var securityId = selectedDividend.Idsecurities;


                using (var context = _factory.CreateDbContext())
                {
                    var securities = await context.Securities
                        .AsNoTracking()
                        .Where(s => s.Idsecurities == securityId)
                        .ToListAsync();
                    dataGridView2.DataSource = securities;
                    dataGridView2.Columns["Dividends"].Visible = false;
                    dataGridView2.Columns["IdissuerNavigation"].Visible = false;
                    dataGridView2.Columns["TradingPlatformSecurities"].Visible = false;
                    dataGridView2.Columns["BrokerageAccountSecurities"].Visible = false;

                }
            }
            if (tabControl1.SelectedTab == tabOrder)
            {
                button1.Hide();
                button2.Hide();
                buttonAdd.Hide();
                buttonUpdate.Hide();
                buttonDelete.Hide();
                if (dataGridView1.CurrentRow?.DataBoundItem is not OrderTable order)
                    return;
                var selectedOrder = (OrderTable)dataGridView1.CurrentRow.DataBoundItem;
                if (selectedOrder == null) return;

                if (_userLogin == "BrokerLogin")
                {
                    buttonAdd.Show();
                    buttonDelete.Show();
                }

                var orderId = selectedOrder.Idorder;
                var brokerageId = selectedOrder.IdbrokerageAccount;
                var tpsId = selectedOrder.IdtradingPlatformSecurities;

                using (var context = _factory.CreateDbContext())
                {
                    var deals = await context.Deals
                        .AsNoTracking()
                        .Where(d => d.Idorder == orderId)
                        .ToListAsync();
                    dataGridView2.DataSource = deals;
                    dataGridView2.Columns["IdorderNavigation"].Visible = false;

                    var brokerAccNum = await context.BrokerageAccounts
                        .AsNoTracking()
                        .Where(ba => ba.IdbrokerageAccount == brokerageId)
                        .Select(ba => ba.AccountNumber)
                        .FirstAsync();
                    var securityId = await context.TradingPlatformSecurities
                        .AsNoTracking()
                        .Where(tps => tps.IdtradingPlatformSecurities == tpsId)
                        .Select(tps => tps.Idsecurities)
                        .FirstAsync();
                    var isin = await context.Securities
                        .AsNoTracking()
                        .Where(s => s.Idsecurities == securityId)
                        .Select(s => s.Isin)
                        .FirstAsync();
                    var BAS = await context.VwSecuritiesToAccounts
                        .AsNoTracking()
                        .Where(sta => sta.НомерСчета == brokerAccNum && sta.Исин == isin)
                        .ToListAsync();
                    dataGridView3.DataSource = BAS;

                }
            }
            if (tabControl1.SelectedTab == tabDeal)
            {
                button1.Hide();
                button2.Hide();
                buttonAdd.Hide();
                buttonUpdate.Hide();
                buttonDelete.Hide();
                if (_userLogin == "BrokerLogin")
                {
                    buttonAdd.Show();
                    buttonDelete.Show();
                }
                if (dataGridView1.CurrentRow?.DataBoundItem is not Deal deal)
                    return;
                var selectedDeal = (Deal)dataGridView1.CurrentRow.DataBoundItem;
                if (selectedDeal == null) return;


            }
        }




        private async void button1_Click(object sender, EventArgs e)
        {
            if (button1.Text == "Заблокировать")
            {
                if (dataGridView1.CurrentRow?.DataBoundItem is not Client client)
                    return;
                var selectedClient = (Client)dataGridView1.CurrentRow.DataBoundItem;
                if (selectedClient == null) return;
                using (var context = _factory.CreateDbContext())
                {
                    var clientChange = await context.Clients.FindAsync(selectedClient.Idclient);
                    clientChange.Status = "Заблокирован";
                    await context.SaveChangesAsync();
                }
            }
            else if (button1.Text == "Разблокировать")
            {
                if (dataGridView1.CurrentRow?.DataBoundItem is not Client client)
                    return;
                var selectedClient = (Client)dataGridView1.CurrentRow.DataBoundItem;
                if (selectedClient == null) return;
                using (var context = _factory.CreateDbContext())
                {
                    var clientChange = await context.Clients.FindAsync(selectedClient.Idclient);
                    clientChange.Status = "Неактивен";
                    await context.SaveChangesAsync();
                }
            }
            else if (button1.Text == "Активировать")
            {
                if (dataGridView1.CurrentRow?.DataBoundItem is not BrokerageAccount account)
                    return;
                var selectedAccount = (BrokerageAccount)dataGridView1.CurrentRow.DataBoundItem;
                if (selectedAccount == null) return;
                using (var context = _factory.CreateDbContext())
                {
                    var accChange = await context.BrokerageAccounts.FindAsync(selectedAccount.IdbrokerageAccount);
                    accChange.Status = "Активен";
                    await context.SaveChangesAsync();
                    dataGridView1.DataSource = await context.Employees
                       .AsNoTracking()
                       .ToListAsync();
                }
            }
            else if (button1.Text == "Деактивировать")
            {
                if (dataGridView1.CurrentRow?.DataBoundItem is not BrokerageAccount account)
                    return;
                var selectedAccount = (BrokerageAccount)dataGridView1.CurrentRow.DataBoundItem;
                if (selectedAccount == null) return;
                using (var context = _factory.CreateDbContext())
                {
                    var accChange = await context.BrokerageAccounts.FindAsync(selectedAccount.IdbrokerageAccount);
                    accChange.Status = "Неактивен";
                    await context.SaveChangesAsync();
                    dataGridView1.DataSource = await context.Employees
                       .AsNoTracking()
                       .ToListAsync();
                }

            }
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            if (button2.Text == "Заблокировать")
            {
                if (dataGridView1.CurrentRow?.DataBoundItem is not BrokerageAccount account)
                    return;
                var selectedAccount = (BrokerageAccount)dataGridView1.CurrentRow.DataBoundItem;
                if (selectedAccount == null) return;
                using (var context = _factory.CreateDbContext())
                {
                    var accChange = await context.BrokerageAccounts.FindAsync(selectedAccount.IdbrokerageAccount);
                    accChange.Status = "Заблокирован";
                    await context.SaveChangesAsync();
                    dataGridView1.DataSource = await context.Employees
                       .AsNoTracking()
                       .ToListAsync();
                }
            }
        }

        private async void buttonAdd_Click(object sender, EventArgs e)
        {
            if (_userLogin == "AdminLogin" && tabControl1.SelectedTab == tabClients)
            {
                using (var form = new ClientForm(_factory))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                        using (var context = _factory.CreateDbContext())
                        {
                            dataGridView1.DataSource = await context.Clients
                                .AsNoTracking()
                                .ToListAsync();
                        }
                    ;
                }
            }
            if (tabControl1.SelectedTab == tabEmployees)
            {
                using (var form = new FormEmployeecs(_factory))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                        using (var context = _factory.CreateDbContext())
                        {
                            dataGridView1.DataSource = await context.Employees
                                .AsNoTracking()
                                .ToListAsync();
                        }
                    ;
                }
            }
            if (tabControl1.SelectedTab == tabQuotations)
            {
                using (var form = new QuotationForm(_factory))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                        using (var context = _factory.CreateDbContext())
                        {
                            dataGridView1.DataSource = await context.Quotations
                                .AsNoTracking()
                                .ToListAsync();
                        }
                }
            }
            if (tabControl1.SelectedTab == tabOrder)
            {
                using (var form = new OrderForm(_factory))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                        using (var context = _factory.CreateDbContext())
                        {
                            dataGridView1.DataSource = await context.OrderTables
                                .AsNoTracking()
                                .ToListAsync();
                        }
                }
            }
            if (tabControl1.SelectedTab == tabDeal)
            {
                using (var form = new DealForm(_factory))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                        using (var context = _factory.CreateDbContext())
                        {
                            dataGridView1.DataSource = await context.Deals
                                .AsNoTracking()
                                .ToListAsync();
                        }
                }
            }
        }

        private async void buttonUpdate_Click(object sender, EventArgs e)
        {
            if (_userLogin == "AdminLogin" && tabControl1.SelectedTab == tabClients)
            {
                if (dataGridView1.CurrentRow?.DataBoundItem is not Client client)
                    return;

                using (var form = new ClientForm(_factory, client))

                {
                    if (form.ShowDialog() == DialogResult.OK)

                        using (var context = _factory.CreateDbContext())
                        {
                            dataGridView1.DataSource = await context.Clients
                                .AsNoTracking()
                                .ToListAsync();
                        }
                }
            }


            if (_userLogin == "AdminLogin" && tabControl1.SelectedTab == tabEmployees)
            {
                if (dataGridView1.CurrentRow?.DataBoundItem is not Employee employee)
                    return;

                using (var form = new FormEmployeecs(_factory, employee))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                        using (var context = _factory.CreateDbContext())
                        {
                            dataGridView1.DataSource = await context.Employees
                                .AsNoTracking()
                                .ToListAsync();
                        }
                }
            }
            if (_userLogin == "AnalystLogin" && tabControl1.SelectedTab == tabQuotations)
            {
                if (dataGridView1.CurrentRow?.DataBoundItem is not Quotation quotation)
                    return;

                using (var form = new QuotationForm(_factory, quotation))
                {
                    if (form.ShowDialog() == DialogResult.OK)
                    using (var context = _factory.CreateDbContext())
                    {
                        dataGridView1.DataSource = await context.Quotations
                            .AsNoTracking()
                            .ToListAsync();
                    }
                }
            }


        }

        private async void buttonDelete_Click(object sender, EventArgs e)
        {
            if (_userLogin == "AdminLogin" && tabControl1.SelectedTab == tabClients)
            {
                if (dataGridView1.CurrentRow?.DataBoundItem is not Client client)
                    return;

                var result = MessageBox.Show(
                    $"Вы действительно хотите удалить клиента {client.Idclient}?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return;

                using (var context = _factory.CreateDbContext())
                {
                    context.Clients.Remove(client);
                    await context.SaveChangesAsync();

                    dataGridView1.DataSource = await context.Clients
                        .AsNoTracking()
                        .ToListAsync();
                }
            }
            else if (_userLogin == "AdminLogin" && tabControl1.SelectedTab == tabEmployees)
            {
                if (dataGridView1.CurrentRow?.DataBoundItem is not Employee employee)
                    return;

                var result = MessageBox.Show(
                    $"Удалить сотрудника {employee.SurName} {employee.FirstName}?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return;

                using (var context = _factory.CreateDbContext())
                {
                    context.Employees.Remove(employee);
                    await context.SaveChangesAsync();

                    dataGridView1.DataSource = await context.Employees
                        .AsNoTracking()
                        .ToListAsync();
                   
                }
            }
            else if (_userLogin == "AnalystLogin" && tabControl1.SelectedTab == tabQuotations)
            {
                if (dataGridView1.CurrentRow?.DataBoundItem is not Quotation quotation)
                    return;

                var result = MessageBox.Show(
                    $"Удалить котировку №{quotation.Idquotation}?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return;

                using (var context = _factory.CreateDbContext())
                {
                    context.Quotations.Remove(quotation);
                    await context.SaveChangesAsync();
                    dataGridView1.DataSource = await context.Quotations
                       .AsNoTracking()
                       .ToListAsync();
                }
            }
            else if (_userLogin == "BrokerLogin" && tabControl1.SelectedTab == tabOrder)
            {
                if (dataGridView1.CurrentRow?.DataBoundItem is not OrderTable order)
                    return;

                var result = MessageBox.Show(
                    $"Удалить ордер №{order.Idorder}?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return;

                using (var context = _factory.CreateDbContext())
                {
                    context.OrderTables.Remove(order);
                    await context.SaveChangesAsync();
                    dataGridView1.DataSource = await context.OrderTables
                       .AsNoTracking()
                       .ToListAsync();
                }
            }
            else if (_userLogin == "BrokerLogin" && tabControl1.SelectedTab == tabDeal)
            {
                if (dataGridView1.CurrentRow?.DataBoundItem is not Deal deal)
                    return;

                var result = MessageBox.Show(
                    $"Удалить сделку №{deal.Iddeal}?",
                    "Подтверждение удаления",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                    return;

                using (var context = _factory.CreateDbContext())
                {
                    context.Deals.Remove(deal);
                    await context.SaveChangesAsync();
                    dataGridView1.DataSource = await context.OrderTables
                       .AsNoTracking()
                       .ToListAsync();
                }
            }
        }
    }
}

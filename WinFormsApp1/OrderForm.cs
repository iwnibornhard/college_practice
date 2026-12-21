using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1.Data;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class OrderForm : Form
    {
        private readonly IDbContextFactory<AppDbContext> _factory;

        private ComboBox comboAccount;
        private ComboBox comboSecurity;
        private ComboBox comboOperation;
        private ComboBox comboOrderType;

        private TextBox textCost;
        private TextBox textReservedFunds;

        private NumericUpDown numericAmount;

        private Button buttonSave;
        private Button buttonCancel;

        public OrderForm(IDbContextFactory<AppDbContext> factory)
        {
            InitializeComponent();

            _factory = factory;

            InitializeControls();

            Load += OrderForm_Load;
        }

        private void InitializeControls()
        {
            Text = "Создание заявки";
            Width = 420;
            Height = 470;
            StartPosition = FormStartPosition.CenterParent;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15),
                ColumnCount = 2,
                RowCount = 9,
                AutoSize = false
            };

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));

            comboAccount = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            comboSecurity = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            comboOperation = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };
            comboOrderType = new ComboBox { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList };

            textCost = new TextBox { Dock = DockStyle.Fill };
            textReservedFunds = new TextBox { Dock = DockStyle.Fill };

            numericAmount = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Minimum = 1,
                Maximum = 100000000,
                Value = 1
            };

            buttonSave = new Button { Text = "Создать заявку", Dock = DockStyle.Fill };
            buttonCancel = new Button { Text = "Отмена", Dock = DockStyle.Fill };

            AddRow(layout, "Брокерский счёт:", comboAccount);
            AddRow(layout, "Инструмент:", comboSecurity);
            AddRow(layout, "Операция:", comboOperation);
            AddRow(layout, "Тип заявки:", comboOrderType);
            AddRow(layout, "Цена:", textCost);
            AddRow(layout, "Количество:", numericAmount);
            AddRow(layout, "Резерв средств:", textReservedFunds);

            layout.Controls.Add(buttonSave, 0, 7);
            layout.Controls.Add(buttonCancel, 1, 7);

            Controls.Add(layout);

            comboOperation.Items.AddRange(new object[]
            {
                "Покупка",
                "Продажа"
            });

            comboOrderType.Items.AddRange(new object[]
            {
                "Лимитный",
                "Рыночный"
            });

            comboOperation.SelectedIndex = 0;
            comboOrderType.SelectedIndex = 0;

            comboOrderType.SelectedIndexChanged += OrderType_Changed;
            comboOperation.SelectedIndexChanged += OrderType_Changed;

            buttonSave.Click += buttonSave_Click;
            buttonCancel.Click += (s, e) => Close();
        }

        private void AddRow(TableLayoutPanel layout, string label, Control control)
        {
            int row = layout.Controls.Count / 2;

            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

            layout.Controls.Add(new Label
            {
                Text = label,
                Dock = DockStyle.Fill,
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            }, 0, row);

            layout.Controls.Add(control, 1, row);
        }

        private async void OrderForm_Load(object sender, EventArgs e)
        {
            using (var context = _factory.CreateDbContext())
            {
                comboAccount.DataSource = await context.BrokerageAccounts
                    .AsNoTracking()
                    .Select(a => new
                    {
                        a.IdbrokerageAccount,
                        a.AccountNumber
                    })
                    .ToListAsync();

                comboAccount.DisplayMember = "AccountNumber";
                comboAccount.ValueMember = "IdbrokerageAccount";

                comboSecurity.DataSource = await context.TradingPlatformSecurities
                    .AsNoTracking()
                    .Select(s => new
                    {
                        s.IdtradingPlatformSecurities,
                        Display = s.Ticker
                    })
                    .ToListAsync();

                comboSecurity.DisplayMember = "Display";
                comboSecurity.ValueMember = "IdtradingPlatformSecurities";
            }
        }

        private void OrderType_Changed(object sender, EventArgs e)
        {
            bool isMarket = comboOrderType.SelectedItem?.ToString() == "Рыночный";
            bool isBuy = comboOperation.SelectedItem?.ToString() == "Покупка";

            textCost.Enabled = !isMarket;
            textReservedFunds.Enabled = isMarket && isBuy;

            if (isMarket)
                textCost.Clear();

            if (!isMarket || !isBuy)
                textReservedFunds.Clear();
        }

        private async void buttonSave_Click(object sender, EventArgs e)
        {
            if (comboAccount.SelectedValue == null ||
                comboSecurity.SelectedValue == null)
            {
                MessageBox.Show("Выберите счёт и инструмент.");
                return;
            }

            string operation = comboOperation.SelectedItem.ToString();
            string orderType = comboOrderType.SelectedItem.ToString();

            decimal? cost = null;
            decimal? reservedFunds = null;

            if (orderType == "Лимитный")
            {
                if (!decimal.TryParse(textCost.Text, out decimal parsedCost) ||
                    parsedCost <= 0)
                {
                    MessageBox.Show("Введите корректную цену.");
                    return;
                }

                cost = parsedCost;
            }

            if (orderType == "Рыночный" && operation == "Покупка")
            {
                if (!decimal.TryParse(textReservedFunds.Text, out decimal parsedFunds) ||
                    parsedFunds <= 0)
                {
                    MessageBox.Show("Введите корректную сумму резерва.");
                    return;
                }

                reservedFunds = parsedFunds;
            }

            using (var context = _factory.CreateDbContext())
            {
                var order = new OrderTable
                {
                    IdbrokerageAccount = (int)comboAccount.SelectedValue,
                    IdtradingPlatformSecurities = (int)comboSecurity.SelectedValue,

                    OperationType = operation,
                    OrderType = orderType,

                    Cost = cost,
                    ReservedFunds = reservedFunds,

                    Amount = (int)numericAmount.Value,

                    IssueDateTime = DateTime.Now,
                    Status = "Активен"
                };

                context.OrderTables.Add(order);

                try
                {
                    await context.SaveChangesAsync();

                    MessageBox.Show("Заявка успешно создана.");

                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.InnerException?.Message ?? ex.Message,
                        "Ошибка создания заявки");
                }
            }
        }
    }
}
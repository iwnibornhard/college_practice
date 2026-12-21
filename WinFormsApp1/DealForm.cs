using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using WinFormsApp1.Data;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class DealForm : Form
    {
        private readonly IDbContextFactory<AppDbContext> _factory;

        private ComboBox comboOrder;
        private TextBox textRemaining;
        private TextBox textCost;
        private TextBox textFees;

        private NumericUpDown numericAmount;

        private Button buttonSave;
        private Button buttonCancel;

        public DealForm(IDbContextFactory<AppDbContext> factory)
        {
            InitializeComponent();

            _factory = factory;

            InitializeControls();

            Load += DealForm_Load;
        }

        private void InitializeControls()
        {
            Text = "Регистрация сделки";
            Width = 420;
            Height = 350;
            StartPosition = FormStartPosition.CenterParent;

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(15),
                ColumnCount = 2
            };

            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60));

            comboOrder = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            textRemaining = new TextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true
            };

            textCost = new TextBox { Dock = DockStyle.Fill };
            textFees = new TextBox { Dock = DockStyle.Fill };

            numericAmount = new NumericUpDown
            {
                Dock = DockStyle.Fill,
                Minimum = 1,
                Maximum = 100000000,
                Value = 1
            };

            buttonSave = new Button { Text = "Создать сделку", Dock = DockStyle.Fill };
            buttonCancel = new Button { Text = "Отмена", Dock = DockStyle.Fill };

            AddRow(layout, "Заявка:", comboOrder);
            AddRow(layout, "Остаток:", textRemaining);
            AddRow(layout, "Цена исполнения:", textCost);
            AddRow(layout, "Количество:", numericAmount);
            AddRow(layout, "Комиссия:", textFees);

            layout.Controls.Add(buttonSave, 0, 5);
            layout.Controls.Add(buttonCancel, 1, 5);

            Controls.Add(layout);

            comboOrder.SelectedIndexChanged += comboOrder_SelectedIndexChanged;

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

        private async void DealForm_Load(object sender, EventArgs e)
        {
            using (var context = _factory.CreateDbContext())
            {
                var orders = await context.OrderTables
                    .AsNoTracking()
                    .Where(o => o.Status == "Активен" ||
                                o.Status == "Частично исполнен")
                    .Select(o => new
                    {
                        o.Idorder,
                        o.Amount,

                        Executed = o.Deals.Sum(d => (int?)d.Amount) ?? 0,

                        Display = "Заявка №" + o.Idorder +
                                  " | " + o.OperationType +
                                  " | " + o.OrderType
                    })
                    .ToListAsync();

                var availableOrders = orders
                    .Where(o => o.Executed < o.Amount)
                    .Select(o => new OrderOption
                    {
                        Id = o.Idorder,
                        Remaining = o.Amount - o.Executed,
                        Display = o.Display + " | Остаток: " +
                                  (o.Amount - o.Executed)
                    })
                    .ToList();

                comboOrder.DataSource = availableOrders;
                comboOrder.DisplayMember = "Display";
                comboOrder.ValueMember = "Id";
            }
        }

        private void comboOrder_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboOrder.SelectedItem is not OrderOption order)
                return;

            textRemaining.Text = order.Remaining.ToString();

            numericAmount.Maximum = order.Remaining;
            numericAmount.Value = 1;
        }

        private async void buttonSave_Click(object sender, EventArgs e)
        {
            if (comboOrder.SelectedValue == null)
            {
                MessageBox.Show("Выберите заявку.");
                return;
            }

            if (!decimal.TryParse(textCost.Text, out decimal cost) ||
                cost <= 0)
            {
                MessageBox.Show("Введите корректную цену исполнения.");
                return;
            }

            if (!decimal.TryParse(textFees.Text, out decimal fees) ||
                fees < 0)
            {
                MessageBox.Show("Введите корректную комиссию.");
                return;
            }

            int orderId = (int)comboOrder.SelectedValue;
            int amount = (int)numericAmount.Value;

            using (var context = _factory.CreateDbContext())
            {
                var order = await context.OrderTables
                    .Include(o => o.Deals)
                    .FirstOrDefaultAsync(o => o.Idorder == orderId);

                if (order == null ||
                    (order.Status != "Активен" &&
                     order.Status != "Частично исполнен"))
                {
                    MessageBox.Show("Заявка больше недоступна.");
                    return;
                }

                int executed = order.Deals.Sum(d => d.Amount);
                int remaining = order.Amount - executed;

                if (amount > remaining || remaining <= 0)
                {
                    MessageBox.Show("Количество превышает остаток заявки.");
                    return;
                }

                var deal = new Deal
                {
                    Idorder = orderId,
                    CostPerSecurity = cost,
                    Amount = amount,
                    Fees = fees,
                    ComplitionDate = DateTime.Now
                };

                context.Deals.Add(deal);

                try
                {
                    await context.SaveChangesAsync();

                    MessageBox.Show("Сделка успешно зарегистрирована.");

                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.InnerException?.Message ?? ex.Message,
                        "Ошибка регистрации сделки");
                }
            }
        }

        private class OrderOption
        {
            public int Id { get; set; }
            public int Remaining { get; set; }
            public string Display { get; set; }
        }
    }
}
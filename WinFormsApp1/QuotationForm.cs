using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using WinFormsApp1.Data;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class QuotationForm : Form
    {
        private readonly IDbContextFactory<AppDbContext> _factory;
        private readonly int? _quotationId;

        public QuotationForm(
            IDbContextFactory<AppDbContext> factory,
            Quotation? quotation = null)
        {
            InitializeComponent();

            _factory = factory;
            _quotationId = quotation?.Idquotation;

            LoadSecurities(quotation);
        }

        private async void LoadSecurities(Quotation? quotation)
        {
            using (var context = _factory.CreateDbContext())
            {
                var securities = await context.TradingPlatformSecurities
                    .AsNoTracking()
                    .ToListAsync();

                comboSecurity.DataSource = securities;
                comboSecurity.DisplayMember = "IdtradingPlatformSecurities";
                comboSecurity.ValueMember = "IdtradingPlatformSecurities";

                if (quotation != null)
                    comboSecurity.SelectedValue = quotation.IdtradingPlatformSecurities;
            }

            if (quotation != null)
            {
                dateTrading.Value = quotation.TradingDate.ToDateTime(TimeOnly.MinValue);
                textMaxPrice.Text = quotation.MaxPrice.ToString();
                textMinPrice.Text = quotation.MinPrice.ToString();
                textOpeningPrice.Text = quotation.OpeningPrice.ToString();
                textClosingPrice.Text = quotation.ClosingPrice.ToString();
                textVolumeSales.Text = quotation.VolumeSales.ToString();
            }
            else
            {
                dateTrading.Value = DateTime.Today;
            }
        }

        private async void buttonSave_Click(object sender, EventArgs e)
        {
            if (comboSecurity.SelectedValue == null ||
                !decimal.TryParse(textMaxPrice.Text, out decimal maxPrice) ||
                !decimal.TryParse(textMinPrice.Text, out decimal minPrice) ||
                !decimal.TryParse(textOpeningPrice.Text, out decimal openingPrice) ||
                !decimal.TryParse(textClosingPrice.Text, out decimal closingPrice) ||
                !long.TryParse(textVolumeSales.Text, out long volumeSales))
            {
                MessageBox.Show("Проверьте правильность введённых данных.");
                return;
            }

            if (minPrice > maxPrice || volumeSales < 0 ||
                minPrice < 0 || openingPrice < 0 || closingPrice < 0)
            {
                MessageBox.Show("Проверьте значения цен и объёма продаж.");
                return;
            }

            using (var context = _factory.CreateDbContext())
            {
                Quotation quotation;

                if (_quotationId.HasValue)
                {
                    quotation = await context.Quotations
                        .FirstAsync(q => q.Idquotation == _quotationId.Value);
                }
                else
                {
                    quotation = new Quotation();
                    context.Quotations.Add(quotation);
                }

                quotation.IdtradingPlatformSecurities =
                    (int)comboSecurity.SelectedValue;

                quotation.TradingDate =
                    DateOnly.FromDateTime(dateTrading.Value);

                quotation.MaxPrice = maxPrice;
                quotation.MinPrice = minPrice;
                quotation.OpeningPrice = openingPrice;
                quotation.ClosingPrice = closingPrice;
                quotation.VolumeSales = volumeSales;

                await context.SaveChangesAsync();
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void QuotationForm_Load(object sender, EventArgs e)
        {

        }


    }
}
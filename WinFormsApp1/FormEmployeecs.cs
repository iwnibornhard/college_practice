using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using WinFormsApp1.Data;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class FormEmployeecs : Form
    {
        private readonly IDbContextFactory<AppDbContext> _factory;
        private readonly int? _employeeId;

        public FormEmployeecs(IDbContextFactory<AppDbContext> factory, Employee? employee = null)
        {
            InitializeComponent();

            _factory = factory;
            _employeeId = employee?.Idemployee;

            if (employee != null)
            {
                textSurName.Text = employee.SurName;
                textFirstName.Text = employee.FirstName;
                textPatronymic.Text = employee.Patronymic;
                textEmail.Text = employee.Email;
                textPhone.Text = employee.Phone;
                dateEmployment.Value = employee.EmployementDate.ToDateTime(TimeOnly.MinValue);
            }
            else
            {
                dateEmployment.Value = DateTime.Today;
            }
        }

        private async void buttonSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textSurName.Text) ||
                string.IsNullOrWhiteSpace(textFirstName.Text) ||
                string.IsNullOrWhiteSpace(textEmail.Text) ||
                string.IsNullOrWhiteSpace(textPhone.Text))
            {
                MessageBox.Show("Заполните все обязательные поля.");
                return;
            }

            using (var context = _factory.CreateDbContext())
            {
                Employee employee;

                if (_employeeId.HasValue)
                {
                    employee = await context.Employees
                        .FirstAsync(e => e.Idemployee == _employeeId.Value);
                }
                else
                {
                    employee = new Employee();
                    context.Employees.Add(employee);
                }

                employee.SurName = textSurName.Text;
                employee.FirstName = textFirstName.Text;
                employee.Patronymic = string.IsNullOrWhiteSpace(textPatronymic.Text)
                    ? null
                    : textPatronymic.Text;
                employee.Email = textEmail.Text;
                employee.Phone = textPhone.Text;
                employee.EmployementDate = DateOnly.FromDateTime(dateEmployment.Value);

                await context.SaveChangesAsync();
            }

            DialogResult = DialogResult.OK;
            Close();
        }

    }
}
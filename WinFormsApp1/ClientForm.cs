using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using WinFormsApp1.Data;
using WinFormsApp1.Models;

namespace WinFormsApp1
{
    public partial class ClientForm : Form
    {
        private readonly IDbContextFactory<AppDbContext> _factory;
        private readonly int? _clientId;

        public ClientForm(IDbContextFactory<AppDbContext> factory, Client? client = null)
        {
            InitializeComponent();

            _factory = factory;
            _clientId = client?.Idclient;

            comboClientType.Items.AddRange(new[] { "Физическое лицо", "Юридическое лицо" });
            comboInvestorType.Items.AddRange(new[] { "Квалифицированный", "Неквалифицированный" });
            comboStatus.Items.AddRange(new[] { "Активен", "Заблокирован" });

            if (client != null)
            {
                comboClientType.Text = client.ClientType;
                textOrganizationName.Text = client.OrganizationName;
                textSurName.Text = client.SurName;
                textFirstName.Text = client.FirstName;
                textPatronymic.Text = client.Patronymic;
                comboInvestorType.Text = client.InvestorType;
                textEmail.Text = client.Email;
                textPhone.Text = client.Phone;
                comboStatus.Text = client.Status;
            }
            else
            {
                comboStatus.Text = "Активен";
                comboClientType.SelectedIndex = 0;
                comboInvestorType.SelectedIndex = 1;
            }

            UpdateClientTypeFields();
        }

        private void UpdateClientTypeFields()
        {
            bool isOrganization = comboClientType.Text == "Юридическое лицо";

            textOrganizationName.Visible = isOrganization;

            textSurName.Visible = !isOrganization;
            textFirstName.Visible = !isOrganization;
            textPatronymic.Visible = !isOrganization;
        }
        private void comboClientType_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateClientTypeFields();
        }
        private async void buttonSave_Click(object sender, EventArgs e)
        {
            using (var context = await _factory.CreateDbContextAsync())
            {
                Client client;

                if (_clientId.HasValue)
                {
                    client = await context.Clients
                        .FirstAsync(c => c.Idclient == _clientId.Value);
                }
                else
                {
                    client = new Client
                    {
                        RegistrationDate = DateOnly.FromDateTime(DateTime.Today)
                    };

                    context.Clients.Add(client);
                }

                client.ClientType = comboClientType.Text;
                client.OrganizationName = comboClientType.Text == "Юридическое лицо"
                    ? textOrganizationName.Text
                    : null;

                client.SurName = comboClientType.Text == "Физическое лицо"
                    ? textSurName.Text
                    : null;

                client.FirstName = comboClientType.Text == "Физическое лицо"
                    ? textFirstName.Text
                    : null;

                client.Patronymic = comboClientType.Text == "Физическое лицо"
                    ? textPatronymic.Text
                    : null;

                client.InvestorType = comboInvestorType.Text;
                client.Email = textEmail.Text;
                client.Phone = textPhone.Text;
                client.Status = comboStatus.Text;

                await context.SaveChangesAsync();
            }

            DialogResult = DialogResult.OK;
            Close();
        }

    }
}



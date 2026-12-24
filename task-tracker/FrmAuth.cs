using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using task_tracker.AccessApiService;
using task_tracker.Entities;

namespace task_tracker
{
    public partial class 
        FrmAuth : Form
    {
        private readonly AccessApiService.AccessApiService _api;
        private readonly HttpClient _httpClient;
        public FrmAuth()
        {
            InitializeComponent();
            _httpClient = new HttpClient();
            _api = new AccessApiService.AccessApiService(_httpClient);
        }

        private async void LOGIN_Click(object sender, EventArgs e)
        {
            try
            {
                var user = new LoginRequest 
                {
                    Email = txtEmail.Text,
                    Password = txtSenha.Text
                };

                var result = await _api.Auth(user);

                if (result.Id != 0)
                {
                    MessageBox.Show("Success login");
                } 
                else
                {
                    MessageBox.Show("Invalid email or password");
                }
            } 
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while trying to login");
            }
        }
    }
}

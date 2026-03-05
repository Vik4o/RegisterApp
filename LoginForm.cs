using RegisterSystem.Repository;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RegisterSystem.Models;


namespace RegisterSystem
{
    public partial class LoginForm : Form
    {

        
        public LoginForm()
        {
            InitializeComponent();
        }
        private void btnRegister_Click(object sender, EventArgs e)
        {
            UserRepository repo = new UserRepository();

            string username = txtUsername.Text;
            string password = txtPassword.Text;

            User user = repo.Login(username, password);

            if (RegisterEventHelpers.CheckAllFieldsLogin(
                    txtUsername.Text,
                    txtPassword.Text))
            {
                MessageBox.Show(
                    "All fields must have a value!",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            if (user == null)
            {
                MessageBox.Show(
                    "Wrong password or user!",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                    );
                return;
            }


            MessageBox.Show(
                "Succses!",
                "Welcome " + user.Username,
                MessageBoxButtons.OK,
                    MessageBoxIcon.Exclamation
            );

        }

     
    }
}

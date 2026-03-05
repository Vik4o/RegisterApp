using Microsoft.EntityFrameworkCore;
using RegisterSystem.Models;
using RegisterSystem.Repository;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace RegisterSystem
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (RegisterEventHelpers.CheckAllFieldsRegister(
                    txtUsername.Text, 
                    txtPassword.Text, 
                    txtConfirmPassword.Text))
            {
                MessageBox.Show(
                    "All fields must have a value!",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            if (txtPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show(
                    "Passwords must match!",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            if (txtPassword.TextLength < 8 ||
                txtConfirmPassword.TextLength < 8)
            {
                MessageBox.Show(
                    "Password must have at least 8 chars",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

                UserRepository repo = new UserRepository();

                User user = new User();
                user.Username = txtUsername.Text;
                user.Password = txtPassword.Text;

                repo.Add(user);

                MessageBox.Show(
                    "Registration successful!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

            LoginForm loginForm = new LoginForm();
            loginForm.FormClosed += (sender, e) => this.Close();
            loginForm.Show();
            this.Hide();

        }

        private void chbShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chbShowPassword.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
                txtConfirmPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
                txtConfirmPassword.UseSystemPasswordChar = true;
            }
        }


    }
}

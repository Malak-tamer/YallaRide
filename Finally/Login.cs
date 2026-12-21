using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace Finally
{
    public partial class Login : Form
    {
       

        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            //mouse move 
            lblDiscount .Text = "🎉 Discount Code Available: SAVE25";
            txtPass.UseSystemPasswordChar = true;
            pictrBoxHidePass.Visible = true;
            pictrBoxShowPass.Visible = false;
            btnLogin.MouseEnter += (s, args) =>
            {
                btnLogin.BackColor = Color.LightGray;
            };
            btnLogin.MouseLeave += (s, args) =>
            {
                btnLogin.BackColor = Color.WhiteSmoke;
            };
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter email and password!");
                return;
            }

            if (SessionManager .Login(email, password))
            {
                HomePage home = new HomePage(); 
                home.Show();
                this.Hide();
        }
            else
            {
                MessageBox.Show("Invalid email or password!");
            }
        }
      
          private void lblClear_Click(object sender, EventArgs e)
        {
            txtEmail.Clear();
            txtPass.Clear();
        }

        private void lblClose(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblSignIn_Click(object sender, EventArgs e)
        {
            Register main = new Register();
            main.Show();
            this.Hide();
        }

        private void pictrBoxHidePass_Click(object sender, EventArgs e)
        {
            //txtPass.UseSystemPasswordChar = !txtPass.UseSystemPasswordChar;
            txtPass.UseSystemPasswordChar = false;

            pictrBoxHidePass.Visible = false;
            pictrBoxShowPass.Visible = true;
        }

        private void pictrBoxShowPass_Click(object sender, EventArgs e)
        {
       
            txtPass.UseSystemPasswordChar = true;

            pictrBoxHidePass.Visible = true;
            pictrBoxShowPass.Visible = false;
        }

        private void label9_Click(object sender, EventArgs e)
        {

        }
    }
}

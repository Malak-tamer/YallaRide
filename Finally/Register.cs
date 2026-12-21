using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace Finally
{

    public partial class Register : Form
    {
        
        // UserRecord  u = new UserRecord ();
     // SessionManager user = new SessionManager();
        public Register()
        {
            InitializeComponent();
        }

   
        private void btnCreateAcc_Click(object sender, EventArgs e)
        {
            btnCreateAcc.MouseEnter += (s, args) =>
            {
                btnCreateAcc.BackColor = Color.LightGray;
            };
            btnCreateAcc.MouseLeave += (s, args) =>
            {
                btnCreateAcc.BackColor = Color.WhiteSmoke;
            };


            string first = txtFirstName.Text.Trim();
            string last = txtLastName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string pass = txtPass.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrWhiteSpace(first) ||
                string.IsNullOrWhiteSpace(last) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(pass))
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            if (!email.Contains("@"))
            {
                MessageBox.Show("Invalid email!");
                return;
            }

           // SessionManager checkUser = new SessionManager();
            if (SessionManager.UserExists(email))
            {
                MessageBox.Show("Email already exists!");
                return;
            }

           // SessionManager newUser = new SessionManager();
            SessionManager.FirstName = first;
            SessionManager.LastName = last;
            SessionManager.Email = email;
            SessionManager.Password = pass;
            SessionManager.Phone = phone;

            if (SessionManager.Register())
            {
                MessageBox.Show("Account created successfully!");

                Login login = new Login();
                login.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Error creating account!");
            }
        }

        private void Register_Load(object sender, EventArgs e)
        {
            txtPass.UseSystemPasswordChar = true;
            pictBoxHidepass.Visible = true;
            pictrBoxShowPass.Visible = false;
        }

       
        private void pictBoxHidepass_Click(object sender, EventArgs e)
        {
            //txtPass.UseSystemPasswordChar = !txtPass.UseSystemPasswordChar;
            txtPass.UseSystemPasswordChar = false;

            pictBoxHidepass.Visible = false;
            pictrBoxShowPass.Visible = true;
        }
        private void pictrBoxShowPass_Click(object sender, EventArgs e)
        {
            txtPass.UseSystemPasswordChar = true;

            pictBoxHidepass.Visible = true;
            pictrBoxShowPass.Visible = false;
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void lblLogin_Click(object sender, EventArgs e)
        {
            Login main = new Login();
            main.Show();
            this.Hide();
        }        
    }
}

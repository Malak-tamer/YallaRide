using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;

namespace Finally
{
    public partial class Option : Form
    {
        public Option()
        {
            InitializeComponent();
        }

        private void btnCreatAcc_Click(object sender, EventArgs e)
        {
           
            Register main = new Register();
            main.Show();
            this.Hide();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            Login main = new Login();
            main.Show();
            this.Hide();
        }

        private void Option_Load(object sender, EventArgs e)
        {
            btnCreatAcc.MouseEnter += (s, args) =>
            {
                btnCreatAcc.BackColor = Color.LightGray;
            };

            btnCreatAcc.MouseLeave += (s, args) =>
            {
                btnCreatAcc.BackColor = Color.WhiteSmoke;
            };

            btnLogin.MouseEnter += (s, args) =>
            {
                btnLogin.BackColor = Color.LightGray;
            };

            btnLogin.MouseLeave += (s, args) =>
            {
                btnLogin.BackColor = Color.WhiteSmoke;
            };

        }
     
    }
    
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Finally
{
    public partial class HomePage : Form
    {
        
        public HomePage(  )
        {
            InitializeComponent();
           
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
          
            string date = dateTimePicker1.Value.ToString("dd/MM/yyyy");
            string time = dateTimePicker1.Value.ToString("hh:mm tt");
            SessionManager.Date = date;
            SessionManager.Time = time;
            
        }

        private void pictBoxbooking_Click(object sender, EventArgs e)
        {
            TripsForm main = new TripsForm();
            main.Show();
            this.Hide();
        }

        private void pictBoxpassengers_Click(object sender, EventArgs e)
        {
            UserInfo main = new UserInfo(SessionManager.Email);
            main.Show();
            this.Hide();
        }

        private void pictBoxTrips_Click(object sender, EventArgs e)
        {
            TripsForm main = new TripsForm();
            main.Show();
            this.Hide();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }
    }
}

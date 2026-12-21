using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Finally
{
    public partial class BusSelection : Form
    {
    // SessionManager 
        public Trip selectedTrip;
       
        
        public BusSelection()
        {
            InitializeComponent();
        }  

        private void btnSelectedStandard_Click(object sender, EventArgs e)
        {
            SessionManager.Bus = "Standard";
            SessionManager.Save();

            StandardBuss main = new StandardBuss();
            main.Show();
            this.Hide();

        }
        private void btnSelectedVip_Click(object sender, EventArgs e)
        {
            SessionManager.Bus = "VIP";
            SessionManager.Save();  // 
                                    //user.Bus = button1.Text;
            VipBus main = new VipBus();
            main.Show();
            this.Hide();
        }
        private void lblTripsCount_Click(object sender, EventArgs e)
        {
           TripsForm main = new TripsForm();
            main.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}

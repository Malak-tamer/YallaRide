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
    public partial class Logo : Form
    {
        int counter = 0;
        public Logo()
        {
            InitializeComponent();
        }
        //timer Setting
        int targetHight = 200;
        int speed = 9;
        private void Logo_Load(object sender, EventArgs e)
        {
            timer1.Interval = 400;
            timer1.Start();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            counter++;

            if (counter == 2)
            {
                pictBoxLogo.Visible = true;
            }
            if (counter == 6)
            {
                pictBoxLogo.Visible = false;
            }
            if (counter == 8)
            {
                timer1.Stop();
                Option O1 = new Option();
                O1.Show();
                this.Hide();
            }

        }
    }
}

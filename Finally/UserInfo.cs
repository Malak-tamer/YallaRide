using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Finally
{
    public partial class UserInfo : Form
    {
        private string RticketID;

        public UserInfo(string email)
        {
            InitializeComponent();
            bool found = SessionManager.LoadUserFromDatabase(email);

            if (!found)
            {
                MessageBox.Show("User information not found!");
            }
        }

        private void UserInfo_Load(object sender, EventArgs e)
        {
            lblName1.Text = SessionManager.FirstName;
            lblName2.Text = SessionManager.LastName;
            lblEmail.Text = SessionManager.Email;
            lblPhone.Text = SessionManager.Phone;
            lblFrom.Text = SessionManager.From;
            lblTo.Text = SessionManager.To;
            lblBus.Text = SessionManager.Bus;
            lbllocation.Text = "Cairo, Egypt";
            lbl1.Text = SessionManager.From;
            lbl2.Text = SessionManager.To;
            lbldata.Text = SessionManager.Date;
            lblseatNum.Text = SessionManager.Seats;

            Random rnd = new Random();
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            string randomPart = "";

            for (int i = 0; i < 5; i++)
            {
                randomPart += chars[rnd.Next(chars.Length)];
            }

            RticketID = "TKT-" + DateTime.Now.Year + "-" + randomPart;

            lblRTicket.Text = RticketID;
        }

        private void openFileDialog1_FileOk(object sender, CancelEventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();

            if (open.ShowDialog() == DialogResult.OK)
            {
                string text = File.ReadAllText(open.FileName);
            }
        }

        private void picBoxrecentBooking_Click(object sender, EventArgs e)
        {
            TripsForm main = new TripsForm();
            main.Show();
            this.Hide();
        }

        private void btnDownloadTicket_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(SessionManager.Email))
            {
                MessageBox.Show("No booking found!");
                return;
            }

            try
            {
                string ticket = $@"
                                   BUS TICKET
                                   ════════════════════════════
                                   PASSENGER: {SessionManager.FirstName} {SessionManager.LastName} 
                                   EMAIL: {SessionManager.Email}
                                   PHONE: {SessionManager.Phone}
                                    ────────────────────────────
                                    FROM: {SessionManager.From}
                                    TO: {SessionManager.To}
                                    DATE: {SessionManager.Date}
                                    TIME: {SessionManager.Time}
                                    BUS: {SessionManager.Bus}
                                    ────────────────────────────
                                    SEATS: {SessionManager.Seats}
                                    ────────────────────────────
                                   PAYMENT: {SessionManager.PaymentMethod}
                                   Fee : 50 EGP
                                   TOTAL: {SessionManager.Price+50} EGP
                                    ════════════════════════════
                                    BOOKING DATE: {DateTime.Now} 
                                    TICKET ID: {RticketID}
                                    BUS TICKET
                                    ════════════════════════════
                                   PASSENGER: {SessionManager.FirstName} {SessionManager.LastName}";

                SaveFileDialog save = new SaveFileDialog();

                save.Filter = "Text Files (*.txt)|*.txt";
                save.Title = "Save Ticket";
                save.FileName = "Ticket_" + DateTime.Now.ToString();

                if (save.ShowDialog() == DialogResult.OK)
                {
                    File.WriteAllText(save.FileName, ticket);
                    MessageBox.Show("Ticket saved successfully!");
                    System.Diagnostics.Process.Start(save.FileName);
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Register main = new Register();
            main.Show();
            this.Hide();
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void picBoxHome_Click(object sender, EventArgs e)
        {

            HomePage main = new HomePage();
            main.Show();
            this.Hide();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblRTicket_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }
    }
}

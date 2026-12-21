using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Configuration;
namespace Finally
{
    public partial class VipBus : Form
    {
        string connString = ConfigurationManager.ConnectionStrings["YallaRideDB"].ConnectionString;
        //string connString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True";
        private const bool V = false;
        List<Button> selectedSeatsList = new List<Button>();
        int seatPrice = 300;
        public VipBus()
        {
            InitializeComponent();
        }
        /*
        private void VipBus_Load(object sender, EventArgs e)
        {
            List<string> seats = new List<string>();

            foreach (Button btn in selectedSeatsList)
            {
                seats.Add(btn.Text);
            }

            string allSeats = string.Join(", ", seats);

            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "SELECT SeatName FROM BookedSeats WHERE SeatName LIKE '%_VIP'";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
               
                while (reader.Read())
                {
                    string fullSeatName = reader["SeatName"].ToString();
                    string originalBtnName = fullSeatName.Replace("_VIP", "");
                    Control[] foundControls = this.Controls.Find(originalBtnName, true);
                    if (foundControls.Length > 0 && foundControls[0] is Button)
                    {
                        Button bookedBtn = (Button)foundControls[0];
                        bookedBtn.BackColor = Color.DarkRed;
                        bookedBtn.Enabled = false;
                    }
                }
            }
        }

     
        */

        private void VipBus_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = @"
            SELECT S.Seat_Number
            FROM Seats S
            INNER JOIN Trip_Uses_Bus TUB
                ON S.Bus_ID = TUB.Bus_ID
            INNER JOIN Booking_Seat BS
                ON S.Seat_ID = BS.Seat_ID
                AND BS.Trip_ID = TUB.Trip_ID
            WHERE TUB.Trip_ID = @TripID";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@TripID", SessionManager.CurrentTripID);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int seatNumber = Convert.ToInt32(reader["Seat_Number"]);

                            string seatName = SeatNumberToName(seatNumber);

                            Control[] foundControls =
                                this.Controls.Find("btn" + seatName, true);

                            if (foundControls.Length > 0 &&
                                foundControls[0] is Button)
                            {
                                Button bookedBtn = (Button)foundControls[0];

                                bookedBtn.BackColor = Color.DarkRed;
                                bookedBtn.Enabled = false;
                            }
                        }
                    }
                }
            }
        }


        private string SeatNumberToName(int seatNumber)
        {
            if (seatNumber >= 1 && seatNumber <= 9)
                return "A" + seatNumber;

            if (seatNumber >= 10 && seatNumber <= 18)
                return "B" + (seatNumber - 9);

            if (seatNumber >= 19 && seatNumber <= 27)
                return "C" + (seatNumber - 18);

            if (seatNumber >= 28 && seatNumber <= 36)
                return "F" + (seatNumber - 27);

            return "";
        }

        private void btnA1_Click(object sender, EventArgs e)
        {
            if (btnA1.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnA1.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnA1);
            }
            else
            {
                btnA1.BackColor = Color.FromArgb(201, 172, 133);
                selectedSeatsList.Remove(btnA1);
            }
            UpdateGroupBox();
            
        }
        /*
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (selectedSeatsList.Count == 0)
            {
                MessageBox.Show("Please select at least one VIP seat first!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
           
            List<string> seatNames = new List<string>();
            foreach (Button btn in selectedSeatsList)
            {
                seatNames.Add(btn.Text);
            }
            SessionManager.Seats = string.Join(", ", seatNames);
            SessionManager.Price = selectedSeatsList.Count * seatPrice;
            SessionManager.Bus = "VIP";

            SessionManager.Save();


            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                foreach (Button btn in selectedSeatsList)
                {
                    btn.BackColor = Color.DarkRed; 
                    btn.Enabled = false;
                    string vipSeatName = btn.Name + "_VIP";

                    string query = "INSERT INTO BookedSeats (SeatName) VALUES (@SeatName)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@SeatName", vipSeatName);
                        cmd.ExecuteNonQuery();
                    }
                }
            }

            selectedSeatsList.Clear();
            lblSeat2.Text = "None";
            lblPrice2.Text = "0 EGP";
            LoadForm main = new LoadForm();
            main.Show();
            this.Hide();

        }
        */

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (selectedSeatsList.Count == 0)
            {
                MessageBox.Show("Please select at least one VIP seat first!",
                    "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            List<string> seatNames = new List<string>();

            SessionManager.SelectedSeatNumbers.Clear();

            foreach (Button btn in selectedSeatsList)
            {
                seatNames.Add(btn.Text);

                int seatNumber = SeatNameToNumber(btn.Text);
                SessionManager.SelectedSeatNumbers.Add(seatNumber);
            }

            SessionManager.Seats = string.Join(", ", seatNames);
            SessionManager.Price = selectedSeatsList.Count * seatPrice;
            SessionManager.Bus = "VIP";

            SessionManager.Save();

            LoadForm main = new LoadForm();
            main.Show();
            this.Hide();

            selectedSeatsList.Clear();
            lblSeat2.Text = "None";
            lblPrice2.Text = "0 EGP";
        }


        private int SeatNameToNumber(string seatName)
        {
            char row = seatName[0];
            int number = int.Parse(seatName.Substring(1));

            switch (row)
            {
                case 'A': return number;
                case 'B': return number + 9;
                case 'C': return number + 18;
                case 'F': return number + 27;
                default: throw new Exception("Invalid seat name!");
            }
        }

        private void btnA2_Click(object sender, EventArgs e)
        {
            if (btnA2.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnA2.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnA2);
            }
            else
            {
                btnA2.BackColor = Color.FromArgb(201, 172, 133);
                selectedSeatsList.Remove(btnA2);
            }
            UpdateGroupBox();
            
        }

        private void btnA3_Click(object sender, EventArgs e)
        {
            if (btnA3.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnA3.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnA3);
            }
            else
            {
                btnA3.BackColor = Color.FromArgb(201, 172, 133);
                selectedSeatsList.Remove(btnA3);
            }
            UpdateGroupBox();
          
        }

        private void btnA4_Click(object sender, EventArgs e)
        {
            if (btnA4.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnA4.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnA4);
            }
            else
            {
                btnA4.BackColor = Color.FromArgb(201, 172, 133);
                selectedSeatsList.Remove(btnA4);
            }
            UpdateGroupBox();
          
        }

        private void btnA5_Click(object sender, EventArgs e)
        {
            if (btnA5.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnA5.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnA5);
            }
            else
            {
                btnA5.BackColor = Color.FromArgb(201, 172, 133);
                selectedSeatsList.Remove(btnA5);
            }
            UpdateGroupBox();
           
        }

        private void btnA6_Click(object sender, EventArgs e)
        {
            if (btnA6.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnA6.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnA6);
            }
            else
            {
                btnA6.BackColor = Color.FromArgb(201, 172, 133);
                selectedSeatsList.Remove(btnA6);
            }
            UpdateGroupBox();
         
        }

        private void btnA7_Click(object sender, EventArgs e)
        {

            if (btnA7.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnA7.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnA7);
            }
            else
            {
                btnA7.BackColor = Color.FromArgb(201, 172, 133);
                selectedSeatsList.Remove(btnA7);
            }
            UpdateGroupBox();
        }

        private void btnA8_Click(object sender, EventArgs e)
        {
            if (btnA8.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnA8.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnA8);
            }
            else
            {
                btnA8.BackColor = Color.FromArgb(201, 172, 133);
                selectedSeatsList.Remove(btnA8);
            }
            UpdateGroupBox();
        }

        private void btnA9_Click(object sender, EventArgs e)
        {
            if (btnA9.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnA9.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnA9);
            }
            else
            {
                btnA9.BackColor = Color.FromArgb(201, 172, 133);
                selectedSeatsList.Remove(btnA9);
            }
            UpdateGroupBox();
        }

        private void btnB1_Click(object sender, EventArgs e)
        {
            if (btnB1.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnB1.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnB1);
            }
            else
            {
                btnB1.BackColor = Color.FromArgb(201, 172, 133);
                selectedSeatsList.Remove(btnB1);
            }
            UpdateGroupBox();
        }

        private void btnB2_Click(object sender, EventArgs e)
        {

            if (btnB2.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnB2.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnB2);
            }
            else
            {
                btnB2.BackColor = Color.FromArgb(201, 172, 133);
                selectedSeatsList.Remove(btnB2);
            }
            UpdateGroupBox();
        }


        /*
        private void UpdateGroupBox()
        {
            if (selectedSeatsList.Count > 0)
            {
                List<string> seatNames = new List<string>();
                foreach (Button btn in selectedSeatsList)
                {
                    seatNames.Add(btn.Text);
                }
                lblSeat2.Text = string.Join(", ", seatNames);
                lblPrice2.Text = (selectedSeatsList.Count * seatPrice).ToString() + " EGP";
            }
            else
            {
                lblSeat2.Text = "None";
                lblPrice2.Text = "0 EGP";
            }
        }
        */

        private void UpdateGroupBox()
        {
            if (selectedSeatsList.Count > 0)
            {
                List<string> seatNames = new List<string>();

                foreach (Button btn in selectedSeatsList)
                {
                    seatNames.Add(btn.Text);
                }

                int total = selectedSeatsList.Count * seatPrice;

                SessionManager.Price = total;
                lblSeat2.Text = string.Join(", ", seatNames);
                lblPrice2.Text = total.ToString() + " EGP";
            }
            else
            {
                SessionManager.Price = 0;
                lblSeat2.Text = "None";
                lblPrice2.Text = "0 EGP";
            }
        }


        private void btn2back_Click(object sender, EventArgs e)
        {
            BusSelection main = new BusSelection();
            main.Show();
            this.Hide();
        }
    }
}

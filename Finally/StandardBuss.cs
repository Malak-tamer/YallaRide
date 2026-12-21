using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient; 
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
namespace Finally
{
    public partial class StandardBuss : Form
    {

        // SessionManager user = new SessionManager();
        public static double TotalPrice;
        public StandardBuss()
        {
            InitializeComponent();
        }
        string connString = ConfigurationManager.ConnectionStrings["YallaRideDB"].ConnectionString;
        //string connString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True";

        List<Button> selectedSeatsList = new List<Button>();

        int seatPrice = 150;
        /*
        private void StandardBuss_Load(object sender, EventArgs e)
        {
            List<string> seats = new List<string>();

            foreach (Button btn in selectedSeatsList)
            {
                seats.Add(btn.Text);
            }

            string allSeats = string.Join(", ", seats);

            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "SELECT SeatName FROM BookedSeats";
                SqlCommand cmd = new SqlCommand(query, conn);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();


                while (reader.Read())
                {
                    string seatName = reader["SeatName"].ToString();
                    Control[] foundControls = this.Controls.Find(seatName, true);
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

        private void StandardBuss_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                // Get the bus assigned to the selected trip
                string busQuery = @"
            SELECT B.Bus_ID
            FROM Trip_Uses_Bus TB
            JOIN Buses B ON TB.Bus_ID = B.Bus_ID
            WHERE TB.Trip_ID = @TripID
              AND B.Bus_Type = @BusType";

                int busId;

                using (SqlCommand cmd = new SqlCommand(busQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@TripID", SessionManager.CurrentTripID);
                    cmd.Parameters.AddWithValue("@BusType", SessionManager.Bus);

                    object result = cmd.ExecuteScalar();

                    if (result == null)
                    {
                        MessageBox.Show("No bus found for this trip!");
                        return;
                    }

                    busId = Convert.ToInt32(result);
                }

                // Get seats and their booking status
                string seatQuery = @"
            SELECT S.Seat_Number, S.Price,
                   BS.Booking_ID
            FROM Seats S
            LEFT JOIN Booking_Seat BS
                ON S.Seat_ID = BS.Seat_ID
                AND BS.Trip_ID = @TripID
            WHERE S.Bus_ID = @BusID";

                using (SqlCommand cmd = new SqlCommand(seatQuery, conn))
                {
                    cmd.Parameters.AddWithValue("@TripID", SessionManager.CurrentTripID);
                    cmd.Parameters.AddWithValue("@BusID", busId);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int seatNumber = Convert.ToInt32(reader["Seat_Number"]);
                            seatPrice = Convert.ToInt32(reader["Price"]);

                            if (reader["Booking_ID"] != DBNull.Value)
                            {
                                string seatName = SeatNumberToName(seatNumber);
                                Control[] controls = this.Controls.Find(
                                    "btn" + seatName + "seat", true);

                                if (controls.Length > 0 && controls[0] is Button)
                                {
                                    Button bookedButton = (Button)controls[0];
                                    bookedButton.BackColor = Color.DarkRed;
                                    bookedButton.Enabled = false;
                                }
                            }
                        }
                    }
                }
            }
        }

        // Convert database seat number to button label
        private string SeatNumberToName(int number)
        {
            if (number >= 1 && number <= 9)
                return "A" + number;

            if (number >= 10 && number <= 18)
                return "B" + (number - 9);

            if (number >= 19 && number <= 27)
                return "C" + (number - 18);

            if (number >= 28 && number <= 36)
                return "F" + (number - 27);

            return "";
        }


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

                StandardBuss.TotalPrice = total;
                SessionManager.Price = total;

                lblSeat.Text = string.Join(", ", seatNames);
                lblPrice.Text = total.ToString() + " EGP";
            }
            else
            {
                StandardBuss.TotalPrice = 0;
                SessionManager.Price = 0;

                lblSeat.Text = "None";
                lblPrice.Text = "0 EGP";
            }
        }
        private void btn2back_Click(object sender, EventArgs e)
        {
            BusSelection main = new BusSelection();
            main.Show();
            this.Hide();
        }


        private void btnB1seat_Click_1(object sender, EventArgs e)
        {
            if (btnB1seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnB1seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnB1seat);
            }
            else
            {
                btnB1seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnB1seat);
            }
            UpdateGroupBox();

        }

        private void btnB2seat_Click_1(object sender, EventArgs e)
        {
            if (btnB2seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnB2seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnB2seat);
            }
            else
            {
                btnB2seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnB2seat);
            }
            UpdateGroupBox();
        }

        private void btnB3seat_Click_1(object sender, EventArgs e)
        {
            if (btnB3seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnB3seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnB3seat);
            }
            else
            {
                btnB3seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnB3seat);
            }
            UpdateGroupBox();
        }

        private void btnB4seat_Click_1(object sender, EventArgs e)
        {
            if (btnB4seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnB4seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnB4seat);
            }
            else
            {
                btnB4seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnB4seat);
            }
            UpdateGroupBox();

        }

        private void btnB5seat_Click_1(object sender, EventArgs e)
        {
            if (btnB5seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnB5seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnB5seat);
            }
            else
            {
                btnB5seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnB5seat);
            }
            UpdateGroupBox();

        }

        private void btnB6seat_Click_1(object sender, EventArgs e)
        {
            if (btnB6seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnB6seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnB6seat);
            }
            else
            {
                btnB6seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnB6seat);
            }
            UpdateGroupBox();
        }

        private void btnB7seat_Click_1(object sender, EventArgs e)
        {
            if (btnB7seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnB7seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnB7seat);
            }
            else
            {
                btnB7seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnB7seat);
            }
            UpdateGroupBox();
        }

        private void btnB8seat_Click_1(object sender, EventArgs e)
        {
            if (btnB8seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnB8seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnB8seat);
            }
            else
            {
                btnB8seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnB8seat);
            }
            UpdateGroupBox();
        }

        private void btnB9seat_Click_1(object sender, EventArgs e)
        {
            if (btnB9seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnB9seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnB9seat);
            }
            else
            {
                btnB9seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnB9seat);
            }
            UpdateGroupBox();
        }

        private void btnC1seat_Click_1(object sender, EventArgs e)
        {
            if (btnC1seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnC1seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnC1seat);
            }
            else
            {
                btnC1seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnC1seat);
            }
            UpdateGroupBox();
        }

        private void btnC2seat_Click_1(object sender, EventArgs e)
        {
            if (btnC2seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnC2seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnC2seat);
            }
            else
            {
                btnC2seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnC2seat);
            }
            UpdateGroupBox();
        }

        private void btnC3seat_Click(object sender, EventArgs e)
        {
            if (btnC3seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnC3seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnC3seat);
            }
            else
            {
                btnC3seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnC3seat);
            }
            UpdateGroupBox();
        }

        private void btnC4seat_Click(object sender, EventArgs e)
        {
            if (btnC4seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnC4seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnC4seat);
            }
            else
            {
                btnC4seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnC4seat);
            }
            UpdateGroupBox();
        }

        private void btnC5seat_Click_1(object sender, EventArgs e)
        {
            if (btnC5seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnC5seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnC5seat);
            }
            else
            {
                btnC5seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnC5seat);
            }
            UpdateGroupBox();
        }

        private void btnC6seat_Click_1(object sender, EventArgs e)
        {
            if (btnC6seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnC6seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnC6seat);
            }
            else
            {
                btnC6seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnC6seat);
            }
            UpdateGroupBox();
        }

        private void btnC7seat_Click_1(object sender, EventArgs e)
        {
            if (btnC7seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnC7seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnC7seat);
            }
            else
            {
                btnC7seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnC7seat);
            }
            UpdateGroupBox();

        }

        private void btnC8seat_Click_1(object sender, EventArgs e)
        {
            if (btnC8seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnC8seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnC8seat);
            }
            else
            {
                btnC8seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnC8seat);
            }
            UpdateGroupBox();
        }

        private void btnC9seat_Click_1(object sender, EventArgs e)
        {
            if (btnC9seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnC9seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnC9seat);
            }
            else
            {
                btnC9seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnC9seat);
            }
            UpdateGroupBox();
        }

        private void btnF1seat_Click(object sender, EventArgs e)
        {
            if (btnF1seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnF1seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnF1seat);
            }
            else
            {
                btnF1seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnF1seat);
            }
            UpdateGroupBox();
        }

        private void btnF3seat_Click_1(object sender, EventArgs e)
        {
            if (btnF3seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnF3seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnF3seat);
            }
            else
            {
                btnF3seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnF3seat);
            }
            UpdateGroupBox();
        }

        private void btnF4seat_Click_1(object sender, EventArgs e)
        {
            if (btnF4seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnF4seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnF4seat);
            }
            else
            {
                btnF4seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnF4seat);
            }
            UpdateGroupBox();
        }

        private void btnF5seat_Click_1(object sender, EventArgs e)
        {
            if (btnF5seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnF5seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnF5seat);
            }
            else
            {
                btnF5seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnF5seat);
            }
            UpdateGroupBox();
        }

        private void btnF6seat_Click_1(object sender, EventArgs e)
        {
            if (btnF6seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnF6seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnF6seat);
            }
            else
            {
                btnF6seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnF6seat);
            }
            UpdateGroupBox();
        }

        private void btnF7seat_Click_1(object sender, EventArgs e)
        {
            if (btnF7seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnF7seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnF7seat);
            }
            else
            {
                btnF7seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnF7seat);
            }
            UpdateGroupBox();
        }

        private void btnF8seat_Click_1(object sender, EventArgs e)
        {
            if (btnF8seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnF8seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnF8seat);
            }
            else
            {
                btnF8seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnF8seat);
            }
            UpdateGroupBox();
        }

        private void btnF9seat_Click_1(object sender, EventArgs e)
        {
            if (btnF9seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnF9seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnF9seat);
            }
            else
            {
                btnF9seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnF9seat);
            }
            UpdateGroupBox();
        }


        private void btnF2seat_Click_1(object sender, EventArgs e)
        {
            if (btnF2seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnF2seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnF2seat);
            }
            else
            {
                btnF2seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnF2seat);
            }
            UpdateGroupBox();
        }

        private void btnA9seat_Click_1(object sender, EventArgs e)
        {
            if (btnA9seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnA9seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnA9seat);
            }
            else
            {
                btnA9seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnA9seat);
            }
            UpdateGroupBox();
        }

        private void btnA8seat_Click_1(object sender, EventArgs e)
        {

            if (btnA8seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnA8seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnA8seat);
            }
            else
            {
                btnA8seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnA8seat);
            }
            UpdateGroupBox();
        }

        private void btnA7seat_Click_1(object sender, EventArgs e)
        {
            if (btnA7seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnA7seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnA7seat);
            }
            else
            {
                btnA7seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnA7seat);
            }
            UpdateGroupBox();
        }

        private void btnA6seat_Click_1(object sender, EventArgs e)
        {
            if (btnA6seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnA6seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnA6seat);
            }
            else
            {
                btnA6seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnA6seat);
            }
            UpdateGroupBox();
        }

        private void btnA5seat_Click_1(object sender, EventArgs e)
        {
            if (btnA5seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnA5seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnA5seat);
            }
            else
            {
                btnA5seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnA5seat);
            }
            UpdateGroupBox();
        }

        private void btnA4seat_Click_1(object sender, EventArgs e)
        {
            if (btnA4seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnA4seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnA4seat);
            }
            else
            {
                btnA4seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnA4seat);
            }
            UpdateGroupBox();
        }

        private void btnA3seat_Click_1(object sender, EventArgs e)
        {
            if (btnA3seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnA3seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnA3seat);
            }
            else
            {
                btnA3seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnA3seat);
            }
            UpdateGroupBox();
        }

        private void btnA2seat_Click_1(object sender, EventArgs e)
        {

            if (btnA2seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnA2seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnA2seat);
            }
            else
            {
                btnA2seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnA2seat);
            }
            UpdateGroupBox();
        }

        private void btnA1seat_Click_1(object sender, EventArgs e)
        {

            if (btnA1seat.BackColor != Color.FromArgb(248, 240, 148))
            {
                btnA1seat.BackColor = Color.FromArgb(248, 240, 148);
                selectedSeatsList.Add(btnA1seat);
            }
            else
            {
                btnA1seat.BackColor = Color.FromArgb(64, 64, 64);
                selectedSeatsList.Remove(btnA1seat);
            }
            UpdateGroupBox();
        }

       

private void btnConfirm_Click_1(object sender, EventArgs e)
        {
            if (selectedSeatsList.Count == 0)
            {
                MessageBox.Show("Please select at least one seat first!",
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

            SessionManager.Save();

            LoadForm main = new LoadForm();
            main.Show();
            this.Hide();

            selectedSeatsList.Clear();
            lblSeat.Text = "None";
            lblPrice.Text = "0 EGP";
        }




        private int SeatNameToNumber(string seatName)
        {
            char row = seatName[0];
            int number = int.Parse(seatName.Substring(1));

            switch (row)
            {
                case 'A':
                    return number;

                case 'B':
                    return number + 9;

                case 'C':
                    return number + 18;

                case 'F':
                    return number + 27;

                default:
                    throw new Exception("Invalid seat name!");
            }
        }

        private void lblSelsectedSeat_Click(object sender, EventArgs e)
        {

        }

        private void groupBoxDetalis_Enter(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void btnA1seat_Click(object sender, EventArgs e)
        {

        }
    }
  }

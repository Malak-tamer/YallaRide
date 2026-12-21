using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Configuration;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;
namespace Finally
{
    public partial class TripsForm : Form
    {
        public TripsForm()
        {
            InitializeComponent();
        }

        List<Trip> trips = new List<Trip>();
        Trip selectedTrip = null;
        string con = ConfigurationManager
    .ConnectionStrings["YallaRideDB"].ConnectionString;
        //string con = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True";

        /* private void TripsForm_Load(object sender, EventArgs e)
         {
             SqlConnection cn = new SqlConnection(con);
             string query = "SELECT * FROM Trips";
             SqlCommand cmd = new SqlCommand(query, cn);
             cn.Open();
             SqlDataReader reader = cmd.ExecuteReader();

             while (reader.Read())
             {
                 Trip t = new Trip();
                 t.Trip_ID = Convert.ToInt32(reader["Id"]);

                 t.from = reader["fromCity"].ToString().Trim();
                 t.to = reader["TOCity"].ToString().Trim();
                 t.Duration = reader["Duration"].ToString().Trim();
                 t.price=reader["price"].ToString().Trim();
                 t.TripTime= reader["TripTime"].ToString().Trim();
                 t.AvailiableSeats = Convert.ToInt32(reader["AvaiilableSeats "]);
                 trips.Add(t);

             }
             reader.Close();
             cn.Close();
             foreach (Trip t in trips)
             {
                 if (!comboBox1.Items.Contains(t.from))
                     comboBox1.Items.Add(t.from);

                 if (!comboBox2.Items.Contains(t.to))
                     comboBox2.Items.Add(t.to);
             }}
        */
        private void TripsForm_Load(object sender, EventArgs e)
        {
            trips.Clear();
            comboBox1.Items.Clear();
            comboBox2.Items.Clear();

            using (SqlConnection cn = new SqlConnection(con))
            {
                string query = @"
            SELECT
                t.Trip_ID,
                t.Travel_Date,
                t.Origin,
                t.Destination,
                t.Departure_Time,
                t.Duration,
                t.Price,
                COUNT(DISTINCT s.Seat_ID) -
                COUNT(DISTINCT bs.Seat_ID) AS AvailableSeats
            FROM Trips t
            LEFT JOIN Trip_Uses_Bus tub
                ON t.Trip_ID = tub.Trip_ID
            LEFT JOIN Seats s
                ON tub.Bus_ID = s.Bus_ID
            LEFT JOIN Booking_Seat bs
                ON bs.Trip_ID = t.Trip_ID
                AND bs.Seat_ID = s.Seat_ID
            GROUP BY
                t.Trip_ID,
                t.Travel_Date,
                t.Origin,
                t.Destination,
                t.Departure_Time,
                t.Duration,
                t.Price";

                SqlCommand cmd = new SqlCommand(query, cn);
                cn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Trip t = new Trip();

                        t.Trip_ID = Convert.ToInt32(reader["Trip_ID"]);
                        t.TravelDate = Convert.ToDateTime(reader["Travel_Date"])
                                              .ToString("dd/MM/yyyy");

                        t.from = reader["Origin"].ToString();
                        t.to = reader["Destination"].ToString();

                        int durationMinutes = Convert.ToInt32(reader["Duration"]);

                        t.Duration = durationMinutes >= 60
                            ? (durationMinutes / 60) + " Hours " +
                              (durationMinutes % 60) + " Min"
                            : durationMinutes + " Min";

                        t.price = reader["Price"].ToString();

                        t.TripTime = TimeSpan.Parse(
                            reader["Departure_Time"].ToString()
                        ).ToString(@"hh\:mm");

                        t.AvailiableSeats =
                            Convert.ToInt32(reader["AvailableSeats"]);

                        trips.Add(t);
                    }
                }
            }

            foreach (Trip t in trips)
            {
                if (!comboBox1.Items.Contains(t.from))
                    comboBox1.Items.Add(t.from);

                if (!comboBox2.Items.Contains(t.to))
                    comboBox2.Items.Add(t.to);
            }
        }
        /*
        void AddTripCard(Trip trip, int position)
        {
            Panel card = new Panel();
            card.Size = new Size(panel3.Width - 35, 110);
            card.Location = new Point(5, position);
            card.BackColor = Color.WhiteSmoke;
            card.BorderStyle = BorderStyle.FixedSingle;

            Label lblRoute = new Label();
            lblRoute.Text = trip.from + "  →  " + trip.to;
            lblRoute.Location = new Point(10, 15);
            lblRoute.AutoSize = true; 
            lblRoute.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblRoute.ForeColor = Color.FromArgb(27, 42, 107);

            Label lblDuration = new Label();
            lblDuration.Text = "Duration: " + trip.Duration;
            lblDuration.Location = new Point(10, 70);
            lblDuration.AutoSize = true; 
            lblDuration.Font = new Font("Segoe UI", 8);
            lblDuration.ForeColor = Color.Gray;

            Label lblDateTime = new Label();
            lblDateTime.Text = trip.TravelDate + " | " + trip.TripTime;
            lblDateTime.Location = new Point(250, 20);
            lblDateTime.AutoSize = true;

            Label lblPrice = new Label();
            lblPrice.Text = "Price: " + trip.price + " EGP";
            lblPrice.Location = new Point(250, 70);
            lblPrice.AutoSize = true;

            Label lblSeats = new Label();
            lblSeats.Text = "Seats : " + trip.AvailiableSeats;
            lblSeats.Location = new Point(700, 15);
            lblSeats.AutoSize = true;
            lblSeats.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblSeats.ForeColor = Color.DarkGreen;

            card.Controls.Add(lblRoute);
            card.Controls.Add(lblDuration);
            card.Controls.Add(lblSeats);

            card.Controls.Add(lblSeats);
            card.Controls.Add(lblDateTime);
            card.Controls.Add(lblPrice);

            panel3.Controls.Add(card);
            card.MouseEnter += (s, e) => card.BackColor = Color.FromArgb(230, 235, 255);
            card.MouseLeave += (s, e) => card.BackColor = Color.WhiteSmoke;
            card.Cursor = Cursors.Hand;

            /* card.Click += (s, e) =>
             {
                 selectedTrip = trip;
                 BusSelection frm = new BusSelection();
                 SessionManager.From = trip.from;
                 SessionManager.To = trip.to;
                 SessionManager.CurrentTripID = trip.Trip_ID;
                 frm.selectedTrip = selectedTrip;
                 frm.Show();
                 this.Hide();
             };

             panel3.Controls.Add(card);
             card.Controls.Add(lblRoute);
             card.Controls.Add(lblDuration);
             panel3.Controls.Add(card);
             card.Margin = new Padding(10);
            */
        /* Action openTrip = () =>
         {
             selectedTrip = trip;

             SessionManager.From = trip.from;
             SessionManager.To = trip.to;
             SessionManager.CurrentTripID = trip.Trip_ID;

             BusSelection frm = new BusSelection();
             frm.selectedTrip = selectedTrip;
             frm.Show();
             this.Hide();
         };

         card.Click += (s, e) => openTrip();
         lblRoute.Click += (s, e) => openTrip();
         lblDuration.Click += (s, e) => openTrip();
         lblSeats.Click += (s, e) => openTrip();

         card.Controls.Add(lblRoute);
         card.Controls.Add(lblDuration);
         card.Controls.Add(lblSeats);

         panel3.Controls.Add(card);
         card.Margin = new Padding(10);
     } 
     */

        void AddTripCard(Trip trip, int position)
        {
            Panel card = new Panel();
            card.Size = new Size(panel3.Width - 35, 110);
            card.Location = new Point(5, position);
            card.BackColor = Color.WhiteSmoke;
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Cursor = Cursors.Hand;

            Label lblRoute = new Label();
            lblRoute.Text = trip.from + "  →  " + trip.to;
            lblRoute.Location = new Point(10, 15);
            lblRoute.AutoSize = true;
            lblRoute.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblRoute.ForeColor = Color.FromArgb(27, 42, 107);

            Label lblDuration = new Label();
            lblDuration.Text = "Duration: " + trip.Duration;
            lblDuration.Location = new Point(10, 70);
            lblDuration.AutoSize = true;
            lblDuration.Font = new Font("Segoe UI", 8);
            lblDuration.ForeColor = Color.Gray;

            Label lblDateTime = new Label();
            lblDateTime.Text = trip.TravelDate + " | " + trip.TripTime;
            lblDateTime.Location = new Point(250, 20);
            lblDateTime.AutoSize = true;

            Label lblPrice = new Label();
            lblPrice.Text = "Price: " + trip.price + " EGP";
            lblPrice.Location = new Point(250, 70);
            lblPrice.AutoSize = true;

            Label lblSeats = new Label();
            lblSeats.Text = "Seats: " + trip.AvailiableSeats;
            lblSeats.Location = new Point(700, 15);
            lblSeats.AutoSize = true;
            lblSeats.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            lblSeats.ForeColor = Color.DarkGreen;

            card.Controls.Add(lblRoute);
            card.Controls.Add(lblDuration);
            card.Controls.Add(lblDateTime);
            card.Controls.Add(lblPrice);
            card.Controls.Add(lblSeats);

            Action openTrip = () =>
            {
                selectedTrip = trip;

                SessionManager.From = trip.from;
                SessionManager.To = trip.to;
                SessionManager.CurrentTripID = trip.Trip_ID;

                BusSelection frm = new BusSelection();
                frm.selectedTrip = selectedTrip;
                frm.Show();
                this.Hide();
            };

            card.Click += (s, e) => openTrip();

            lblRoute.Click += (s, e) => openTrip();
            lblDuration.Click += (s, e) => openTrip();
            lblDateTime.Click += (s, e) => openTrip();
            lblPrice.Click += (s, e) => openTrip();
            lblSeats.Click += (s, e) => openTrip();

            card.MouseEnter += (s, e) =>
                card.BackColor = Color.FromArgb(230, 235, 255);

            card.MouseLeave += (s, e) =>
                card.BackColor = Color.WhiteSmoke;

            panel3.Controls.Add(card);
            card.Margin = new Padding(10);
        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null || comboBox2.SelectedItem == null)
            {
                MessageBox.Show("Please select From and To");
                return;
            }

            panel3.Controls.Clear();
            int position = 5;
            string from = comboBox1.SelectedItem.ToString();
            string to = comboBox2.SelectedItem.ToString();

            int count = 0;
            for (int i = 0; i < trips.Count; i++)
            {
                if (trips[i].from.Trim().ToLower() == from.Trim().ToLower() &&
                    trips[i].to.Trim().ToLower() == to.Trim().ToLower())
                {
                    AddTripCard(trips[i], position);
                    count++;
                    position += 120;
                }
            }
            lblTripsCount.Text = "Available Trips : " + count;
            panel3.PerformLayout();
            if (panel3.Controls.Count == 0)
            {
                MessageBox.Show("No trips found.");
            }
        }

        private void lblBack_Click(object sender, EventArgs e)
        {
            HomePage main = new HomePage();
            main.Show();
            this.Hide();
        }
        private void picBoxHome_Click(object sender, EventArgs e)
        {
            HomePage main = new HomePage();
            main.Show();
            this.Hide();
        }
    }
}

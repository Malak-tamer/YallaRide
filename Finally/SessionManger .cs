using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Finally
{
    public  static class SessionManager
    {
        static string filePath = "Data.txt";

        public static string FirstName { get; set; } = "";
        public static string LastName { get; set; } = "";
        public static string Email { get; set; } = "";
        public static string Password { get; set; } = "";
        public static string Phone { get; set; } = "";
        public static int CurrentTripID { get; set; }
        public static  string From { get; set; } = "";
        public static string To { get; set; } = "";
        public static string Date { get; set; } = "";
        public static string Time { get; set; } = "";
        public static string Bus { get; set; } = "";
        public static string Seats { get; set; } = "";
        public static List<int> SelectedSeatNumbers { get; set; } = new List<int>();
        public static string PaymentMethod { get; set; } = "";
        public static int Price { get; set; } = 0;

        public static int CurrentUserID { get; set; }
        // ─────────────────────────
        // Save User
        // ─────────────────────────
        public static void Save()
        {
            List<string> lines;

            if (File.Exists(filePath))
            {
                lines = new List<string>(File.ReadAllLines(filePath));
            }
            else
            {
                lines = new List<string>();
            }

            for (int i = lines.Count - 1; i >= 0; i--)
            {
                if (lines[i].Split('|').Length > 2 &&
                    lines[i].Split('|')[2] == Email)
                {
                    lines.RemoveAt(i);
                }
            }
            string line =
                $"{FirstName}|{LastName}|{Email}|{Password}|{Phone}|{From}|{To}|{Date}|{Time}|{Bus}|{Seats}|{PaymentMethod}|{Price}";

            lines.Add(line);

            File.WriteAllLines(filePath, lines);
        }
        private static string connString =
        ConfigurationManager.ConnectionStrings["YallaRideDB"].ConnectionString;
        // ─────────────────────────
        // Login
        // ─────────────────────────
        /*
        public static bool Login(string email, string password)
        {
            if (!File.Exists(filePath))
                return false;

            foreach (string line in File.ReadAllLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] data = line.Split('|');

                if (data.Length < 13)
                    continue;

                if (data[2] == email && data[3] == password)
                {
                    LoadData(data);
                    return true;
                }
            }

            return false;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = @"
            SELECT U.User_ID, U.First_Name, U.Last_Name,
                   U.Email, U.Password, U.Username, P.Phone
            FROM dbo.Users U
            LEFT JOIN dbo.User_phone P
                ON U.User_ID = P.User_ID
            WHERE U.Email = @Email AND U.Password = @Password";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = password;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            FirstName = reader["First_Name"].ToString();
                            LastName = reader["Last_Name"].ToString();
                            Email = reader["Email"].ToString();
                            Password = reader["Password"].ToString();
                            Phone = reader["Phone"] == DBNull.Value
                                ? ""
                                : reader["Phone"].ToString();

                            return true;
                        }
                    }
                }
            }

            return false;
        }
        */
        public static bool Login(string email, string password)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = @"
            SELECT U.User_ID, U.First_Name, U.Last_Name,
                   U.Email, U.Password, P.Phone
            FROM dbo.Users U
            LEFT JOIN dbo.User_phone P
                ON U.User_ID = P.User_ID
            WHERE U.Email = @Email
            AND U.Password = @Password";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;
                    cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = password;

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            FirstName = reader["First_Name"].ToString();
                            LastName = reader["Last_Name"].ToString();
                            Email = reader["Email"].ToString();
                            Password = reader["Password"].ToString();
                            CurrentUserID = Convert.ToInt32(reader["User_ID"]);
                            Phone = reader["Phone"] == DBNull.Value
                                ? ""
                                : reader["Phone"].ToString();

                            return true;
                        }
                    }
                }
            }

            return false;
        }
        // ─────────────────────────
        // Check User Exists
        // ─────────────────────────
        /*
         public static bool UserExists(string email)
        {
            if (!File.Exists(filePath))
                return false;

            foreach (string line in File.ReadAllLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] data = line.Split('|');

                if (data.Length > 2 && data[2] == email)
                    return true;
            }

            return false;
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "SELECT COUNT(*) FROM dbo.Users WHERE Email = @Email";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;

                    conn.Open();

                    int count = (int)cmd.ExecuteScalar();

                    return count > 0;
                }
            } 
            }
        */
        public static bool UserExists(string email)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                string query = "SELECT COUNT(*) FROM dbo.Users WHERE Email = @Email";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;

                    conn.Open();
                    return (int)cmd.ExecuteScalar() > 0;
                }
            }
        }
        // ─────────────────────────
        // Register
        // ─────────────────────────
        /*
        public static bool Register()
        {
            if (UserExists(Email))
                return false;

            Save();
            return true;

            if (UserExists(Email))
                return false;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string query = @"
                    INSERT INTO dbo.Users
                    (First_Name, Last_Name, Email, Password, Username)
                    OUTPUT INSERTED.User_ID
                    VALUES
                    (@FirstName, @LastName, @Email, @Password, @Username)";

                        int userId;

                        using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
                        {
                            cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = FirstName;
                            cmd.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = LastName;
                            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = Email;
                            cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = Password;
                            cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = Email;

                            userId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        string phoneQuery = @"
                    INSERT INTO dbo.User_phone (User_ID, Phone)
                    VALUES (@UserID, @Phone)";

                        using (SqlCommand cmd = new SqlCommand(phoneQuery, conn, transaction))
                        {
                            cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                            cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value =
                                string.IsNullOrWhiteSpace(Phone) ? "" : Phone;

                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        MessageBox.Show("Registration Error: " + ex.Message);
                        return false;
                    }
                }
            }
            }
        */
        public static bool Register()
        {
            if (UserExists(Email))
                return false;

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        string query = @"
                    INSERT INTO dbo.Users
                    (First_Name, Last_Name, Email, Password, Username)
                    OUTPUT INSERTED.User_ID
                    VALUES
                    (@FirstName, @LastName, @Email, @Password, @Username)";

                        int userId;

                        using (SqlCommand cmd = new SqlCommand(query, conn, transaction))
                        {
                            cmd.Parameters.Add("@FirstName", SqlDbType.NVarChar, 50).Value = FirstName;
                            cmd.Parameters.Add("@LastName", SqlDbType.NVarChar, 50).Value = LastName;
                            cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = Email;
                            cmd.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = Password;
                            cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = Email;

                            userId = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        string phoneQuery = @"
                    INSERT INTO dbo.User_phone (User_ID, Phone)
                    VALUES (@UserID, @Phone)";

                        using (SqlCommand cmd = new SqlCommand(phoneQuery, conn, transaction))
                        {
                            cmd.Parameters.Add("@UserID", SqlDbType.Int).Value = userId;
                            cmd.Parameters.Add("@Phone", SqlDbType.NVarChar, 20).Value = Phone;

                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();
                        CurrentUserID = userId;
                        // Save in the old Data.txt file too
                        Save();

                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Registration Error: " + ex.Message);
                        return false;
                    }
                }
            }
        }
        // ─────────────────────────
        // Load User By Email
        // ─────────────────────────
        public static bool LoadByEmail(string email)
        {
            if (!File.Exists(filePath))
                return false;

            foreach (string line in File.ReadAllLines(filePath))
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                string[] data = line.Split('|');

                if (data.Length > 2 && data[2] == email)
                {
                    LoadData(data);
                    return true;
                }
            }

            return false;
        }
        public static bool LoadUserFromDatabase(string email)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    string query = @"
    SELECT U.User_ID, U.First_Name, U.Last_Name,
           U.Email, U.Password, P.Phone
    FROM dbo.Users U
    LEFT JOIN dbo.User_phone P
        ON U.User_ID = P.User_ID
    WHERE U.Email = @Email";
                    ;

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 100).Value = email;

                        conn.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                FirstName = reader["First_Name"].ToString();
                                LastName = reader["Last_Name"].ToString();
                                Email = reader["Email"].ToString();
                                Password = reader["Password"].ToString();
                                CurrentUserID = Convert.ToInt32(reader["User_ID"]);
                                Phone = reader["Phone"] == DBNull.Value
                                    ? ""
                                    : reader["Phone"].ToString();

                                return true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }

            return false;
        }

        // ─────────────────────────
        // Delete User
        // ─────────────────────────
        public static   void Delete(string email)
        {
            if (!File.Exists(filePath))
                return;

            List<string> lines = new List<string>(File.ReadAllLines(filePath));

            for (int i = lines.Count - 1; i >= 0; i--)
            {
                string[] parts = lines[i].Split('|');

                if (parts.Length > 2 && parts[2] == email)
                {
                    lines.RemoveAt(i);
                }
            }
            File.WriteAllLines(filePath, lines);
        }

        // ─────────────────────────
        // Load Data Helper
        // ─────────────────────────
        private static void LoadData(string[] data)
        {
            FirstName = data[0];
            LastName = data[1];
            Email = data[2];
            Password = data[3];
            Phone = data[4];
            From = data[5];
            To = data[6];
            Date = data[7];
            Time = data[8];
            Bus = data[9];
            Seats = data[10];
            PaymentMethod = data[11];
            Price = Convert.ToInt32(data[12]);
        }

        public static bool CompleteBooking(double finalPrice)
        {
            if (CurrentUserID <= 0 ||
                CurrentTripID <= 0 ||
                SelectedSeatNumbers.Count == 0)
            {
                MessageBox.Show("Missing booking information!");
                return false;
            }

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();

                using (SqlTransaction transaction = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Create Booking
                        string bookingQuery = @"
                    INSERT INTO Bookings (User_ID, Booking_Date)
                    OUTPUT INSERTED.Booking_ID
                    VALUES (@UserID, GETDATE())";

                        int bookingID;

                        using (SqlCommand cmd =
                            new SqlCommand(bookingQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@UserID", CurrentUserID);
                            bookingID = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 2. Link Booking with Trip
                        string tripQuery = @"
                    INSERT INTO Booking_Trip (Booking_ID, Trip_ID)
                    VALUES (@BookingID, @TripID)";

                        using (SqlCommand cmd =
                            new SqlCommand(tripQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@BookingID", bookingID);
                            cmd.Parameters.AddWithValue("@TripID", CurrentTripID);
                            cmd.ExecuteNonQuery();
                        }

                        // 3. Get Bus ID
                        string busQuery = @"
                    SELECT Bus_ID
                    FROM Trip_Uses_Bus
                    WHERE Trip_ID = @TripID";

                        int busID;

                        using (SqlCommand cmd =
                            new SqlCommand(busQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@TripID", CurrentTripID);
                            busID = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 4. Save selected seats
                        foreach (int seatNumber in SelectedSeatNumbers)
                        {
                            string seatQuery = @"
                        INSERT INTO Booking_Seat
                        (Booking_ID, Trip_ID, Seat_ID)
                        SELECT @BookingID, @TripID, Seat_ID
                        FROM Seats
                        WHERE Bus_ID = @BusID
                        AND Seat_Number = @SeatNumber
                        AND NOT EXISTS
                        (
                            SELECT 1
                            FROM Booking_Seat
                            WHERE Trip_ID = @TripID
                            AND Seat_ID = Seats.Seat_ID
                        )";

                            using (SqlCommand cmd =
                                new SqlCommand(seatQuery, conn, transaction))
                            {
                                cmd.Parameters.AddWithValue("@BookingID", bookingID);
                                cmd.Parameters.AddWithValue("@TripID", CurrentTripID);
                                cmd.Parameters.AddWithValue("@BusID", busID);
                                cmd.Parameters.AddWithValue("@SeatNumber", seatNumber);

                                int inserted = cmd.ExecuteNonQuery();

                                if (inserted == 0)
                                    throw new Exception(
                                        "A selected seat is unavailable. Please select another seat.");
                            }
                        }

                        // 5. Save Payment
                        string paymentQuery = @"
                    INSERT INTO Payment
                    (Booking_ID, Price, Status, Payment_Date, Method)
                    OUTPUT INSERTED.Payment_ID
                    VALUES
                    (@BookingID, @Price, @Status, GETDATE(), @Method)";

                        int paymentID;

                        using (SqlCommand cmd =
                            new SqlCommand(paymentQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@BookingID", bookingID);
                            cmd.Parameters.Add("@Price", SqlDbType.Decimal).Value = finalPrice;
                            cmd.Parameters["@Price"].Precision = 10;
                            cmd.Parameters["@Price"].Scale = 2;
                            cmd.Parameters.AddWithValue("@Status", "Paid");
                            cmd.Parameters.AddWithValue("@Method", PaymentMethod);

                            paymentID = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 6. Create Ticket
                        string ticketNumber = Guid.NewGuid().ToString("N").Substring(0, 15);

                        string ticketQuery = @"
                    INSERT INTO Ticket
                    (Payment_ID, User_ID, Ticket_Number, Issue_Date, QR_Code, Fees)
                    VALUES
                    (@PaymentID, @UserID, @TicketNumber,
                     GETDATE(), @QRCode, @Fees)";

                        using (SqlCommand cmd =
                            new SqlCommand(ticketQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue("@PaymentID", paymentID);
                            cmd.Parameters.AddWithValue("@UserID", CurrentUserID);
                            cmd.Parameters.AddWithValue("@TicketNumber", ticketNumber);
                            cmd.Parameters.AddWithValue("@QRCode", ticketNumber);
                            cmd.Parameters.AddWithValue("@Fees", 50);

                            cmd.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        MessageBox.Show("Booking Error: " + ex.Message);
                        return false;
                    }
                }
            }
        }


    }
}


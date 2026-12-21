using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Finally
{
    public partial class Payment : Form
    {
        private double finalPrice;
        public Payment()
        {
            InitializeComponent();
        }

        private void Payment_Load(object sender, EventArgs e)
        {
            int Fee = 50;
            double total = SessionManager.Price;
            beforetxt.Text = total + " EGP";
            double totalbefore = total + Fee;
            Visaradio.Checked = true;
            instaradio.Checked = false;
            cash.Checked = false;
            fawryradio.Checked = false;

            visa1txt.Text = "1234 5678 9101 1234";
            visa1txt.ForeColor = Color.Gray;
            visa2txt.Text = "MM/YY ";
            visa2txt.ForeColor = Color.Gray;
            visa3txt.Text = "XXX";
            visa3txt.ForeColor = Color.Gray;
            panel1.Visible = true;
            panel2.Visible = false;
            panel3.Visible = false;
            panel4.Visible = false;
            insta1txt.Text = "AXXX AXXXX ";
            insta1txt.ForeColor = Color.Gray;
            insta2txt.Text = "01XXXXXXXXX";
            insta2txt.ForeColor = Color.Gray;
            insta3txt.Text = "xxx xxx";
            insta3txt.ForeColor = Color.Gray;
            cash1txt.Text = "AXXX AXXX";
            cash1txt.ForeColor = Color.Gray;
            cash2txt.Text = "XXX XXX";
            cash2txt.ForeColor = Color.Gray;
            fawrytxt.Text = "01XXXXXXXXX";
            fawrytxt.ForeColor = Color.Gray;
            fawry2txt.Text = "XXX";
            fawry2txt.ForeColor = Color.Gray;


        }

        /*
         private void discountbottun_Click(object sender, EventArgs e)
         {
             int Fee = 50;
             double total = SessionManager.Price;
             beforetxt.Text = total + " EGP";
             double totalbefore = total + Fee;
             double finalprice = totalbefore;
             string code = discountbtn.Text.Trim();
             if (code == "SAVE25")
             {

                 finalprice = finalprice - (finalprice * 0.10);
                 disstate.Text = "Discount Applied 🎉";
             }
             else
             {
                 disstate.Text = "Invalid Code ❌";
             }
             aftertxt.Text = finalprice.ToString() + "EGP";

         }
        */

        private void discountbottun_Click(object sender, EventArgs e)
        {
            int Fee = 50;
            double total = SessionManager.Price;
            double totalbefore = total + Fee;

            beforetxt.Text = total + " EGP";

            finalPrice = totalbefore;

            string code = discountbtn.Text.Trim();

            if (code == "SAVE25")
            {
                finalPrice = totalbefore - (totalbefore * 0.10);
                disstate.Text = "Discount Applied 🎉";
            }
            else
            {
                disstate.Text = "Invalid Code ❌";
            }

            aftertxt.Text = finalPrice.ToString("0.00") + " EGP";
        }


        private void visa1txt_TextChanged(object sender, EventArgs e)
        {
            if (visa1txt.Text == "1234 5678 9101 1234")
            {
                visa1txt.Text = "";
                visa1txt.ForeColor = Color.Black;
            }
        }

        private void visa2txt_TextChanged(object sender, EventArgs e)
        {
            if (visa2txt.Text == "MM/YY")
            {
                visa2txt.Text = "";
                visa2txt.ForeColor = Color.Black;
            }
        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            if (visa3txt.Text == "xxx")
            {
                visa3txt.Text = "";
                visa3txt.ForeColor = Color.Black;
            }
        }

        private void Visaradio_CheckedChanged(object sender, EventArgs e)
        {
            SessionManager.PaymentMethod = "Visa";
            SessionManager.Save();


            panel1.Visible = true;
            panel2.Visible = false;
            panel3.Visible = false;
            panel4.Visible = false;
        }

        private void instaradio_CheckedChanged(object sender, EventArgs e)
        {
            SessionManager.PaymentMethod = "Instapay";
            SessionManager.Save();
            panel1.Visible = false;
            panel2.Visible = true;
            panel3.Visible = false;
            panel4.Visible = false;
        }

        private void cash_CheckedChanged(object sender, EventArgs e)
        {
            SessionManager.PaymentMethod = "Cash";
            SessionManager.Save();
            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = true;
            panel4.Visible = false;
        }

        private void fawryradio_CheckedChanged(object sender, EventArgs e)
        {
            SessionManager.PaymentMethod = "Fawry";
            SessionManager.Save();
            panel1.Visible = false;
            panel2.Visible = false;
            panel3.Visible = false;
            panel4.Visible = true;
        }
        /*
        private void visabtn_Click(object sender, EventArgs e)
        {
            if (visa1txt.Text.Length < 16)
            {
                MessageBox.Show("Invalid card number!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (visa3txt.Text.Length < 3)
            {
                MessageBox.Show("Invalid CVV!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Payment Successful 🎉", "Success",
       MessageBoxButtons.OK, MessageBoxIcon.Information);


        }
        */


        private void visabtn_Click(object sender, EventArgs e)
        {
            if (visa1txt.Text.Length < 16)
            {
                MessageBox.Show("Invalid card number!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (visa3txt.Text.Length < 3)
            {
                MessageBox.Show("Invalid CVV!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SessionManager.PaymentMethod = "Visa";
            if (finalPrice == 0)
                finalPrice = SessionManager.Price + 50;

            if (!SessionManager.CompleteBooking(finalPrice))
                return;

            MessageBox.Show("Payment Successful 🎉", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            Congratulation main = new Congratulation();
            main.Show();
            this.Hide();
        }

        private void insta1txt_TextChanged(object sender, EventArgs e)
        {
            if (insta1txt.Text == "AXXX AXXX")
            {
                insta1txt.Text = "";
                insta1txt.ForeColor = Color.Black;
            }
        }

        private void insta2txt_TextChanged(object sender, EventArgs e)
        {
            if (insta2txt.Text == "01XXXXXXXXX")
            {
                insta2txt.Text = "";
                insta2txt.ForeColor = Color.Black;
            }
        }

        private void insta3txt_TextChanged(object sender, EventArgs e)
        {
            if (insta3txt.Text == "XXX XXX")
            {
                insta3txt.Text = "";
                insta3txt.ForeColor = Color.Black;
            }
        }
        /*
        private void instabtn_Click(object sender, EventArgs e)
        {
            if (insta2txt.Text.Length < 11)
            {
                MessageBox.Show("Invalid Account number!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (insta3txt.Text.Length < 6)
            {
                MessageBox.Show("Invalid PIN!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Payment Successful 🎉", "Success",
       MessageBoxButtons.OK, MessageBoxIcon.Information);


        }
       */


        private void instabtn_Click(object sender, EventArgs e)
        {
            // Validate Instapay account
            if (insta1txt.Text.Trim() == "" ||
                insta1txt.Text == "Enter Account")
            {
                MessageBox.Show("Please enter your Instapay account!");
                return;
            }

            if (insta2txt.Text.Trim() == "" ||
                insta2txt.Text == "PIN")
            {
                MessageBox.Show("Please enter your PIN!");
                return;
            }

            SessionManager.PaymentMethod = "Instapay"; 
            if (finalPrice == 0)
                finalPrice = SessionManager.Price + 50;

            if (!SessionManager.CompleteBooking(finalPrice))
                return;

            MessageBox.Show("Payment Successful 🎉", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            Congratulation main = new Congratulation();
            main.Show();
            this.Hide();
        }

        private void cash1txt_TextChanged(object sender, EventArgs e)
        {
            if (cash1txt.Text == "AXXX AXXX")
            {
                cash1txt.Text = "";
                cash1txt.ForeColor = Color.Black;
            }
        }

        private void cash2txt_TextChanged(object sender, EventArgs e)
        {
            if (cash2txt.Text == "XXX XXX")
            {
                cash2txt.Text = "";
                cash2txt.ForeColor = Color.Black;
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (fawry2txt.Text == "XXX XXX")
            {
                fawry2txt.Text = "";
                fawry2txt.ForeColor = Color.Black;
            }
        }

     
        private void fawrytxt_TextChanged(object sender, EventArgs e)
        {
            if (fawrytxt.Text == "01XXXXXXXXX")
            {
                fawrytxt.Text = "";
                fawrytxt.ForeColor = Color.Black;
            }
        }
      
        private void confirmationpagebtn_Click(object sender, EventArgs e)
        {
            Congratulation main = new Congratulation();
            main.Show();
            this.Hide();

        }
        /*
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (fawrytxt.Text.Length < 11)
            {
                MessageBox.Show("Invalid Mobile number!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (fawry2txt.Text.Length < 6)
            {
                MessageBox.Show("Invalid PIN!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            MessageBox.Show("Payment Successful 🎉", "Success",
       MessageBoxButtons.OK, MessageBoxIcon.Information);

            string walletType = "";

            if (vodafoneradio.Checked)
                walletType = "Vodafone Cash";

            else if (etisalatradio.Checked)
                walletType = "Orange Money";

            else if (orangeradio.Checked)
                walletType = "Etisalat Cash";

            else if (weradio.Checked)
                walletType = "WE Pay";

            else
            {
                MessageBox.Show("Please select wallet type");
                return;
            }
        }
        */

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (fawrytxt.Text.Trim() == "")
            {
                MessageBox.Show("Please enter your phone number!");
                return;
            }

            if (fawry2txt.Text.Trim() == "")
            {
                MessageBox.Show("Please enter your PIN!");
                return;
            }

            // Check selected wallet
            if (!vodafoneradio.Checked &&
                !etisalatradio.Checked &&
                !orangeradio.Checked &&
                !weradio.Checked)
            {
                MessageBox.Show("Please select your wallet!");
                return;
            }

            if (vodafoneradio.Checked)
                SessionManager.PaymentMethod = "Vodafone Cash";
            else if (etisalatradio.Checked)
                SessionManager.PaymentMethod = "Etisalat Cash";
            else if (orangeradio.Checked)
                SessionManager.PaymentMethod = "Orange Money";
            else if (weradio.Checked)
                SessionManager.PaymentMethod = "WE Pay";
            if (finalPrice == 0)
                finalPrice = SessionManager.Price + 50;
            if (!SessionManager.CompleteBooking(finalPrice))
                return;

            MessageBox.Show("Payment Successful 🎉", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            Congratulation main = new Congratulation();
            main.Show();
            this.Hide(); }

        /*
        private void btnConfirm2_Click(object sender, EventArgs e)
        {
            if (cash1txt.Text.Trim() == "")
            {
                MessageBox.Show("Please enter Passenger Name");
                return;
            }
            if (cash2txt.Text.Length < 6)
            {
                MessageBox.Show("Invalid PIN!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string paymentType = "";
            if (cash1radio.Checked)
            {
                paymentType = "Get Change";
            }

            else if (cash2radio.Checked)
            {
                paymentType = "Exact Amount";
            }
            MessageBox.Show("Payment Successful 🎉", "Success",
       MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        */

        private void btnConfirm2_Click(object sender, EventArgs e)
        {
            if (cash1txt.Text.Trim() == "" ||
                cash1txt.Text == "AXXX AXXX")
            {
                MessageBox.Show("Please enter Passenger Name");
                return;
            }

            if (cash2txt.Text.Trim() == "" ||
                cash2txt.Text == "XXX XXX" ||
                cash2txt.Text.Length < 6)
            {
                MessageBox.Show("Invalid PIN!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!cash1radio.Checked && !cash2radio.Checked)
            {
                MessageBox.Show("Please select a cash payment option!");
                return;
            }

            SessionManager.PaymentMethod = "Cash";
            if (finalPrice == 0)
                finalPrice = SessionManager.Price + 50;

            if (!SessionManager.CompleteBooking(finalPrice))
                return;

            MessageBox.Show("Payment Successful 🎉", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            Congratulation main = new Congratulation();
            main.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void paymentgroupbox_Enter(object sender, EventArgs e)
        {

        }
    } 
}


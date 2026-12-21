namespace Finally
{
    partial class Congratulation
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pictBoxCongrat = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictBoxCongrat)).BeginInit();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // pictBoxCongrat
            // 
            this.pictBoxCongrat.Image = global::Finally.Properties.Resources.ekkant_checkmark_22516;
            this.pictBoxCongrat.Location = new System.Drawing.Point(220, 135);
            this.pictBoxCongrat.Name = "pictBoxCongrat";
            this.pictBoxCongrat.Size = new System.Drawing.Size(394, 246);
            this.pictBoxCongrat.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictBoxCongrat.TabIndex = 0;
            this.pictBoxCongrat.TabStop = false;
            // 
            // Congratulation
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(216)))), ((int)(((byte)(226)))), ((int)(((byte)(233)))));
            this.ClientSize = new System.Drawing.Size(864, 482);
            this.Controls.Add(this.pictBoxCongrat);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Congratulation";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Congratulation";
            this.Load += new System.EventHandler(this.Congratulation_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictBoxCongrat)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox pictBoxCongrat;
        private System.Windows.Forms.Timer timer1;
    }
}
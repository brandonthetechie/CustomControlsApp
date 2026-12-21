namespace CustomControlsApp
{
    partial class Form1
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
            this.scrollCalendar2 = new CustomControlsApp.ScrollCalendar();
            this.scrollCalendar1 = new CustomControlsApp.ScrollCalendar();
            this.SuspendLayout();
            // 
            // scrollCalendar2
            // 
            this.scrollCalendar2.Location = new System.Drawing.Point(95, 235);
            this.scrollCalendar2.Max1 = 23;
            this.scrollCalendar2.Max2 = 59;
            this.scrollCalendar2.Max3 = 59;
            this.scrollCalendar2.Min1 = 0;
            this.scrollCalendar2.Min2 = 0;
            this.scrollCalendar2.Min3 = 0;
            this.scrollCalendar2.Name = "scrollCalendar2";
            this.scrollCalendar2.Size = new System.Drawing.Size(364, 199);
            this.scrollCalendar2.TabIndex = 1;
            this.scrollCalendar2.Value1 = 12;
            this.scrollCalendar2.Value2 = 30;
            this.scrollCalendar2.Value3 = 45;
            // 
            // scrollCalendar1
            // 
            this.scrollCalendar1.Location = new System.Drawing.Point(95, 38);
            this.scrollCalendar1.Max1 = 23;
            this.scrollCalendar1.Max2 = 59;
            this.scrollCalendar1.Max3 = 59;
            this.scrollCalendar1.Min1 = 0;
            this.scrollCalendar1.Min2 = 0;
            this.scrollCalendar1.Min3 = 0;
            this.scrollCalendar1.Name = "scrollCalendar1";
            this.scrollCalendar1.Size = new System.Drawing.Size(364, 238);
            this.scrollCalendar1.TabIndex = 0;
            this.scrollCalendar1.Value1 = 12;
            this.scrollCalendar1.Value2 = 30;
            this.scrollCalendar1.Value3 = 45;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(558, 490);
            this.Controls.Add(this.scrollCalendar2);
            this.Controls.Add(this.scrollCalendar1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private ScrollCalendar scrollCalendar1;
        private ScrollCalendar scrollCalendar2;
    }
}


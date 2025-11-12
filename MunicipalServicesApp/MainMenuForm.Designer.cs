using System;
using System.Drawing;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    partial class MainMenuForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblHeader;
        private Button btnReportIssues;
        private Button btnLocalEvents;
        private Button btnServiceStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblHeader = new Label();
            this.btnReportIssues = new Button();
            this.btnLocalEvents = new Button();
            this.btnServiceStatus = new Button();
            this.SuspendLayout();

            // === Main Form ===
            this.BackColor = Color.FromArgb(25, 25, 30); // Dark background
            this.ClientSize = new Size(520, 350);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Municipal Services - Main Menu";

            // === Header Label ===
            this.lblHeader.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            this.lblHeader.ForeColor = Color.Cyan;
            this.lblHeader.Location = new Point(60, 30);
            this.lblHeader.Size = new Size(400, 50);
            this.lblHeader.Text = "Municipal Services Portal";
            this.lblHeader.TextAlign = ContentAlignment.MiddleCenter;

            // === Report Issues Button ===
            this.btnReportIssues.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnReportIssues.Text = "📢 Report an Issue";
            this.btnReportIssues.Size = new Size(320, 55);
            this.btnReportIssues.Location = new Point(100, 100);
            this.btnReportIssues.BackColor = Color.MediumPurple;
            this.btnReportIssues.ForeColor = Color.White;
            this.btnReportIssues.FlatStyle = FlatStyle.Flat;
            this.btnReportIssues.FlatAppearance.BorderSize = 0;
            this.btnReportIssues.Click += new EventHandler(this.btnReportIssues_Click);
            this.btnReportIssues.MouseEnter += (s, e) => btnReportIssues.BackColor = Color.FromArgb(150, 100, 255);
            this.btnReportIssues.MouseLeave += (s, e) => btnReportIssues.BackColor = Color.MediumPurple;

            // === Local Events Button ===
            this.btnLocalEvents.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnLocalEvents.Text = "📅 Local Events & Announcements";
            this.btnLocalEvents.Size = new Size(320, 55);
            this.btnLocalEvents.Location = new Point(100, 170);
            this.btnLocalEvents.BackColor = Color.CadetBlue;
            this.btnLocalEvents.ForeColor = Color.White;
            this.btnLocalEvents.FlatStyle = FlatStyle.Flat;
            this.btnLocalEvents.FlatAppearance.BorderSize = 0;
            this.btnLocalEvents.Click += new EventHandler(this.btnLocalEvents_Click);
            this.btnLocalEvents.MouseEnter += (s, e) => btnLocalEvents.BackColor = Color.FromArgb(100, 255, 255);
            this.btnLocalEvents.MouseLeave += (s, e) => btnLocalEvents.BackColor = Color.CadetBlue;

            // === Service Status Button ===
            this.btnServiceStatus.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            this.btnServiceStatus.Text = "🔧 Service Status";
            this.btnServiceStatus.Size = new Size(320, 55);
            this.btnServiceStatus.Location = new Point(100, 240);
            this.btnServiceStatus.BackColor = Color.MediumVioletRed;
            this.btnServiceStatus.ForeColor = Color.White;
            this.btnServiceStatus.FlatStyle = FlatStyle.Flat;
            this.btnServiceStatus.FlatAppearance.BorderSize = 0;
            this.btnServiceStatus.Click += new EventHandler(this.btnServiceStatus_Click);
            this.btnServiceStatus.MouseEnter += (s, e) => btnServiceStatus.BackColor = Color.FromArgb(255, 120, 200);
            this.btnServiceStatus.MouseLeave += (s, e) => btnServiceStatus.BackColor = Color.MediumVioletRed;

            // === Add Controls ===
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.btnReportIssues);
            this.Controls.Add(this.btnLocalEvents);
            this.Controls.Add(this.btnServiceStatus);

            this.ResumeLayout(false);
        }
    }
}

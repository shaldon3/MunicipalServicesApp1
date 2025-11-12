using System.Drawing;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    partial class LocalEventsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.ListView lvEvents;
        private System.Windows.Forms.ListView lvFeatured;
        private System.Windows.Forms.ListView lvRecommendations;
        private System.Windows.Forms.Label lblFeatured;
        private System.Windows.Forms.Label lblRecommendations;
        private System.Windows.Forms.ColumnHeader colDate;
        private System.Windows.Forms.ColumnHeader colTitle;
        private System.Windows.Forms.ColumnHeader colCategory;
        private System.Windows.Forms.ColumnHeader colLocation;
        private System.Windows.Forms.Button btnBack;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.lblCount = new System.Windows.Forms.Label();
            this.lvEvents = new System.Windows.Forms.ListView();
            this.colDate = new System.Windows.Forms.ColumnHeader();
            this.colTitle = new System.Windows.Forms.ColumnHeader();
            this.colCategory = new System.Windows.Forms.ColumnHeader();
            this.colLocation = new System.Windows.Forms.ColumnHeader();
            this.lvFeatured = new System.Windows.Forms.ListView();
            this.lvRecommendations = new System.Windows.Forms.ListView();
            this.lblFeatured = new System.Windows.Forms.Label();
            this.lblRecommendations = new System.Windows.Forms.Label();
            this.btnBack = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // === Form ===
            this.ClientSize = new System.Drawing.Size(880, 540);
            this.BackColor = System.Drawing.Color.FromArgb(25, 25, 30); // Dark futuristic background
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.MaximizeBox = false;
            this.Text = "Local Events and Announcements";

            // === Title Label ===
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.Cyan;
            this.lblTitle.Location = new System.Drawing.Point(20, 10);
            this.lblTitle.Text = "Local Events and Announcements";

            // === ComboBox ===
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Location = new System.Drawing.Point(25, 50);
            this.cmbCategory.Size = new System.Drawing.Size(180, 23);
            this.cmbCategory.BackColor = Color.FromArgb(40, 40, 50);
            this.cmbCategory.ForeColor = Color.Cyan;
            this.cmbCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;

            // === Keyword TextBox ===
            this.txtKeyword.Location = new System.Drawing.Point(220, 50);
            this.txtKeyword.Size = new System.Drawing.Size(200, 23);
            this.txtKeyword.Text = "Enter keyword...";
            this.txtKeyword.ForeColor = System.Drawing.Color.Gray;
            this.txtKeyword.BackColor = Color.FromArgb(40, 40, 50);
            this.txtKeyword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtKeyword.GotFocus += (s, e) =>
            {
                if (txtKeyword.Text == "Enter keyword...")
                {
                    txtKeyword.Text = "";
                    txtKeyword.ForeColor = Color.White;
                }
            };
            this.txtKeyword.LostFocus += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtKeyword.Text))
                {
                    txtKeyword.Text = "Enter keyword...";
                    txtKeyword.ForeColor = Color.Gray;
                }
            };

            // === Search Button ===
            this.btnSearch.Location = new System.Drawing.Point(430, 48);
            this.btnSearch.Size = new System.Drawing.Size(80, 25);
            this.btnSearch.Text = "Search";
            this.btnSearch.BackColor = Color.MediumPurple;
            this.btnSearch.FlatStyle = FlatStyle.Flat;
            this.btnSearch.ForeColor = Color.White;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            // === Clear Button ===
            this.btnClear.Location = new System.Drawing.Point(520, 48);
            this.btnClear.Size = new System.Drawing.Size(80, 25);
            this.btnClear.Text = "Clear";
            this.btnClear.BackColor = Color.OrangeRed;
            this.btnClear.FlatStyle = FlatStyle.Flat;
            this.btnClear.ForeColor = Color.White;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // === Date Pickers ===
            this.dtpStart.Format = DateTimePickerFormat.Short;
            this.dtpStart.Location = new System.Drawing.Point(610, 50);
            this.dtpStart.Size = new System.Drawing.Size(120, 23);
            this.dtpStart.ShowCheckBox = true;
            this.dtpStart.CalendarForeColor = Color.Cyan;
            this.dtpStart.CalendarMonthBackground = Color.FromArgb(40, 40, 50);
            this.dtpStart.CalendarTitleBackColor = Color.FromArgb(35, 35, 45);

            this.dtpEnd.Format = DateTimePickerFormat.Short;
            this.dtpEnd.Location = new System.Drawing.Point(740, 50);
            this.dtpEnd.Size = new System.Drawing.Size(120, 23);
            this.dtpEnd.ShowCheckBox = true;
            this.dtpEnd.CalendarForeColor = Color.Cyan;
            this.dtpEnd.CalendarMonthBackground = Color.FromArgb(40, 40, 50);
            this.dtpEnd.CalendarTitleBackColor = Color.FromArgb(35, 35, 45);

            // === Events ListView ===
            this.lvEvents.Columns.AddRange(new ColumnHeader[] { colDate, colTitle, colCategory, colLocation });
            this.lvEvents.FullRowSelect = true;
            this.lvEvents.GridLines = true;
            this.lvEvents.Location = new System.Drawing.Point(25, 90);
            this.lvEvents.Size = new System.Drawing.Size(835, 220);
            this.lvEvents.View = View.Details;
            this.lvEvents.BackColor = Color.FromArgb(35, 35, 45);
            this.lvEvents.ForeColor = Color.Cyan;

            this.colDate.Text = "Date"; this.colDate.Width = 120;
            this.colTitle.Text = "Title"; this.colTitle.Width = 250;
            this.colCategory.Text = "Category"; this.colCategory.Width = 150;
            this.colLocation.Text = "Location"; this.colLocation.Width = 200;

            // === Event count label ===
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(25, 320);
            this.lblCount.ForeColor = Color.LightCyan;
            this.lblCount.Text = "Events found: 0";

            // === Featured List ===
            this.lblFeatured.AutoSize = true;
            this.lblFeatured.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblFeatured.ForeColor = Color.Cyan;
            this.lblFeatured.Location = new System.Drawing.Point(25, 350);
            this.lblFeatured.Text = "Featured Events:";

            this.lvFeatured.Location = new System.Drawing.Point(25, 375);
            this.lvFeatured.Size = new System.Drawing.Size(400, 120);
            this.lvFeatured.View = View.Details;
            this.lvFeatured.BackColor = Color.FromArgb(35, 35, 45);
            this.lvFeatured.ForeColor = Color.Cyan;
            this.lvFeatured.Columns.Add("Date", 100);
            this.lvFeatured.Columns.Add("Title", 250);
            this.lvFeatured.Columns.Add("Category", 120);

            // === Recommended List ===
            this.lblRecommendations.AutoSize = true;
            this.lblRecommendations.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRecommendations.ForeColor = Color.Cyan;
            this.lblRecommendations.Location = new System.Drawing.Point(460, 350);
            this.lblRecommendations.Text = "Recommended for You:";

            this.lvRecommendations.Location = new System.Drawing.Point(460, 375);
            this.lvRecommendations.Size = new System.Drawing.Size(400, 120);
            this.lvRecommendations.View = View.Details;
            this.lvRecommendations.BackColor = Color.FromArgb(35, 35, 45);
            this.lvRecommendations.ForeColor = Color.Cyan;
            this.lvRecommendations.Columns.Add("Date", 100);
            this.lvRecommendations.Columns.Add("Title", 250);
            this.lvRecommendations.Columns.Add("Category", 120);

            // === Back Button ===
            this.btnBack.Location = new System.Drawing.Point(740, 500);
            this.btnBack.Size = new System.Drawing.Size(120, 30);
            this.btnBack.Text = "← Back To Main Menu";
            this.btnBack.BackColor = Color.OrangeRed;
            this.btnBack.FlatStyle = FlatStyle.Flat;
            this.btnBack.ForeColor = Color.White;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // === Add controls ===
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.cmbCategory);
            this.Controls.Add(this.txtKeyword);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.dtpStart);
            this.Controls.Add(this.dtpEnd);
            this.Controls.Add(this.lvEvents);
            this.Controls.Add(this.lblCount);
            this.Controls.Add(this.lblFeatured);
            this.Controls.Add(this.lvFeatured);
            this.Controls.Add(this.lblRecommendations);
            this.Controls.Add(this.lvRecommendations);
            this.Controls.Add(this.btnBack);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void btnBack_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }
    }
}

namespace MunicipalServicesApp
{
    partial class ServiceStatusForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ListView lvRequests;
        private System.Windows.Forms.ColumnHeader colId;
        private System.Windows.Forms.ColumnHeader colDesc;
        private System.Windows.Forms.ColumnHeader colStatus;
        private System.Windows.Forms.TextBox txtSearchId;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnShowConnections;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblCount;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lvRequests = new System.Windows.Forms.ListView();
            this.colId = new System.Windows.Forms.ColumnHeader();
            this.colDesc = new System.Windows.Forms.ColumnHeader();
            this.colStatus = new System.Windows.Forms.ColumnHeader();
            this.txtSearchId = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnShowConnections = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblCount = new System.Windows.Forms.Label();
            this.SuspendLayout();

            // === Form ===
            this.ClientSize = new System.Drawing.Size(700, 520);
            this.BackColor = System.Drawing.Color.FromArgb(25, 25, 30);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            this.Text = "Service Request Status";

            // === ListView ===
            this.lvRequests.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
                this.colId, this.colDesc, this.colStatus});
            this.lvRequests.FullRowSelect = true;
            this.lvRequests.GridLines = true;
            this.lvRequests.Location = new System.Drawing.Point(30, 100);
            this.lvRequests.Size = new System.Drawing.Size(640, 300);
            this.lvRequests.View = System.Windows.Forms.View.Details;
            this.lvRequests.Font = new System.Drawing.Font("Consolas", 10, System.Drawing.FontStyle.Bold);
            this.lvRequests.BackColor = System.Drawing.Color.FromArgb(40, 40, 50);
            this.lvRequests.ForeColor = System.Drawing.Color.Cyan;
            this.lvRequests.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lvRequests.HideSelection = false;

            this.colId.Text = "Request ID";
            this.colId.Width = 120;
            this.colDesc.Text = "Description";
            this.colDesc.Width = 350;
            this.colStatus.Text = "Status";
            this.colStatus.Width = 130;

            // === Search Section ===
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            this.lblSearch.ForeColor = System.Drawing.Color.LightCyan;
            this.lblSearch.Location = new System.Drawing.Point(30, 30);
            this.lblSearch.Text = "Search Request ID:";

            this.txtSearchId.Location = new System.Drawing.Point(180, 27);
            this.txtSearchId.Size = new System.Drawing.Size(200, 25);
            this.txtSearchId.Font = new System.Drawing.Font("Segoe UI", 10);
            this.txtSearchId.BackColor = System.Drawing.Color.FromArgb(30, 30, 40);
            this.txtSearchId.ForeColor = System.Drawing.Color.White;
            this.txtSearchId.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // === Buttons ===
            this.btnSearch.Location = new System.Drawing.Point(400, 25);
            this.btnSearch.Size = new System.Drawing.Size(100, 28);
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold);
            this.btnSearch.Text = "Search";
            this.btnSearch.BackColor = System.Drawing.Color.MediumPurple;
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.FlatAppearance.BorderSize = 0;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);

            this.btnShowConnections.Location = new System.Drawing.Point(30, 420);
            this.btnShowConnections.Size = new System.Drawing.Size(280, 40);
            this.btnShowConnections.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            this.btnShowConnections.Text = "Show Request Dependencies";
            this.btnShowConnections.BackColor = System.Drawing.Color.DarkCyan;
            this.btnShowConnections.ForeColor = System.Drawing.Color.White;
            this.btnShowConnections.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnShowConnections.FlatAppearance.BorderSize = 0;
            this.btnShowConnections.Click += new System.EventHandler(this.btnShowConnections_Click);

            this.btnBack.Location = new System.Drawing.Point(370, 420);
            this.btnBack.Size = new System.Drawing.Size(280, 40);
            this.btnBack.Font = new System.Drawing.Font("Segoe UI", 10, System.Drawing.FontStyle.Bold);
            this.btnBack.Text = "← Back to Main Menu";
            this.btnBack.BackColor = System.Drawing.Color.OrangeRed;
            this.btnBack.ForeColor = System.Drawing.Color.White;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            // === Label: Count ===
            this.lblCount.AutoSize = true;
            this.lblCount.Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Italic);
            this.lblCount.ForeColor = System.Drawing.Color.LightCyan;
            this.lblCount.Location = new System.Drawing.Point(30, 70);
            this.lblCount.Text = "Total Requests: 0";

            // === Add Controls ===
            this.Controls.Add(this.lvRequests);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.txtSearchId);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.btnShowConnections);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.lblCount);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion
    }
}



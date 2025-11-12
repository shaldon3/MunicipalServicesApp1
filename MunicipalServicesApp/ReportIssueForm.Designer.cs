using System.Drawing;
using System.Windows.Forms;

namespace MunicipalServicesApp
{
    partial class ReportIssueForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.ComboBox cmbCategory;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.RichTextBox rtbDescription;
        private System.Windows.Forms.Button btnAttach;
        private System.Windows.Forms.ListBox lstAttachments;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblEngagement;
        private System.Windows.Forms.ProgressBar progressEngagement;
        private System.Windows.Forms.GroupBox grpIssueDetails;
        private System.Windows.Forms.GroupBox grpAttachments;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.lblLocation = new System.Windows.Forms.Label();
            this.txtLocation = new System.Windows.Forms.TextBox();
            this.lblCategory = new System.Windows.Forms.Label();
            this.cmbCategory = new System.Windows.Forms.ComboBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.rtbDescription = new System.Windows.Forms.RichTextBox();
            this.btnAttach = new System.Windows.Forms.Button();
            this.lstAttachments = new System.Windows.Forms.ListBox();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblEngagement = new System.Windows.Forms.Label();
            this.progressEngagement = new System.Windows.Forms.ProgressBar();
            this.grpIssueDetails = new System.Windows.Forms.GroupBox();
            this.grpAttachments = new System.Windows.Forms.GroupBox();
            this.grpIssueDetails.SuspendLayout();
            this.grpAttachments.SuspendLayout();
            this.SuspendLayout();

            // === Form ===
            this.ClientSize = new System.Drawing.Size(600, 520);
            this.BackColor = System.Drawing.Color.FromArgb(25, 25, 30); // Dark futuristic background
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.MaximizeBox = false;
            this.Text = "📢 Report Municipal Issue";

            // === Group: Issue Details ===
            this.grpIssueDetails.Text = "Issue Details";
            this.grpIssueDetails.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpIssueDetails.ForeColor = System.Drawing.Color.Cyan;
            this.grpIssueDetails.Location = new System.Drawing.Point(20, 20);
            this.grpIssueDetails.Size = new System.Drawing.Size(560, 230);
            this.grpIssueDetails.BackColor = Color.FromArgb(35, 35, 45);

            // lblLocation
            this.lblLocation.AutoSize = true;
            this.lblLocation.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblLocation.ForeColor = Color.LightCyan;
            this.lblLocation.Location = new System.Drawing.Point(20, 35);
            this.lblLocation.Text = "Location:";

            // txtLocation
            this.txtLocation.Location = new System.Drawing.Point(120, 32);
            this.txtLocation.Size = new System.Drawing.Size(400, 23);
            this.txtLocation.BackColor = Color.FromArgb(40, 40, 50);
            this.txtLocation.ForeColor = Color.White;
            this.txtLocation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // lblCategory
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCategory.ForeColor = Color.LightCyan;
            this.lblCategory.Location = new System.Drawing.Point(20, 75);
            this.lblCategory.Text = "Category:";

            // cmbCategory
            this.cmbCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCategory.Location = new System.Drawing.Point(120, 72);
            this.cmbCategory.Size = new System.Drawing.Size(220, 23);
            this.cmbCategory.BackColor = Color.FromArgb(40, 40, 50);
            this.cmbCategory.ForeColor = Color.Cyan;
            this.cmbCategory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;

            // lblDescription
            this.lblDescription.AutoSize = true;
            this.lblDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDescription.ForeColor = Color.LightCyan;
            this.lblDescription.Location = new System.Drawing.Point(20, 115);
            this.lblDescription.Text = "Description:";

            // rtbDescription
            this.rtbDescription.Location = new System.Drawing.Point(120, 112);
            this.rtbDescription.Size = new System.Drawing.Size(400, 90);
            this.rtbDescription.BackColor = Color.FromArgb(40, 40, 50);
            this.rtbDescription.ForeColor = Color.White;
            this.rtbDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.rtbDescription.Font = new System.Drawing.Font("Consolas", 10);

            // Add controls to IssueDetails group
            this.grpIssueDetails.Controls.Add(this.lblLocation);
            this.grpIssueDetails.Controls.Add(this.txtLocation);
            this.grpIssueDetails.Controls.Add(this.lblCategory);
            this.grpIssueDetails.Controls.Add(this.cmbCategory);
            this.grpIssueDetails.Controls.Add(this.lblDescription);
            this.grpIssueDetails.Controls.Add(this.rtbDescription);

            // === Group: Attachments ===
            this.grpAttachments.Text = "Attachments";
            this.grpAttachments.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpAttachments.ForeColor = Color.Cyan;
            this.grpAttachments.Location = new System.Drawing.Point(20, 260);
            this.grpAttachments.Size = new System.Drawing.Size(560, 130);
            this.grpAttachments.BackColor = Color.FromArgb(35, 35, 45);

            // btnAttach
            this.btnAttach.BackColor = Color.MediumPurple;
            this.btnAttach.ForeColor = Color.White;
            this.btnAttach.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAttach.FlatAppearance.BorderSize = 0;
            this.btnAttach.Location = new System.Drawing.Point(20, 45);
            this.btnAttach.Size = new System.Drawing.Size(150, 30);
            this.btnAttach.Text = "📎 Attach Media";
            this.btnAttach.UseVisualStyleBackColor = false;
            this.btnAttach.Click += new System.EventHandler(this.btnAttach_Click);

            // lstAttachments
            this.lstAttachments.Location = new System.Drawing.Point(190, 30);
            this.lstAttachments.Size = new System.Drawing.Size(340, 74);
            this.lstAttachments.BackColor = Color.FromArgb(40, 40, 50);
            this.lstAttachments.ForeColor = Color.Cyan;
            this.lstAttachments.BorderStyle = BorderStyle.FixedSingle;
            this.lstAttachments.Font = new System.Drawing.Font("Consolas", 9);

            // Add controls to Attachments group
            this.grpAttachments.Controls.Add(this.btnAttach);
            this.grpAttachments.Controls.Add(this.lstAttachments);

            // === Engagement Label + ProgressBar ===
            this.lblEngagement.AutoSize = true;
            this.lblEngagement.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Italic);
            this.lblEngagement.ForeColor = Color.LightCyan;
            this.lblEngagement.Location = new System.Drawing.Point(20, 405);
            this.lblEngagement.Text = "🌟 Thank you for helping improve the community!";

            this.progressEngagement.Location = new System.Drawing.Point(20, 430);
            this.progressEngagement.Size = new System.Drawing.Size(560, 18);
            this.progressEngagement.Value = 60;
            this.progressEngagement.ForeColor = Color.MediumSeaGreen;
            this.progressEngagement.BackColor = Color.DarkGray;

            // === Buttons ===
            this.btnBack.BackColor = Color.OrangeRed;
            this.btnBack.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBack.FlatAppearance.BorderSize = 0;
            this.btnBack.Location = new System.Drawing.Point(140, 460);
            this.btnBack.Size = new System.Drawing.Size(160, 35);
            this.btnBack.ForeColor = Color.White;
            this.btnBack.Text = "← Back to Main Menu";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);

            this.btnSubmit.BackColor = Color.MediumSeaGreen;
            this.btnSubmit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSubmit.FlatAppearance.BorderSize = 0;
            this.btnSubmit.ForeColor = Color.White;
            this.btnSubmit.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnSubmit.Location = new System.Drawing.Point(340, 460);
            this.btnSubmit.Size = new System.Drawing.Size(160, 35);
            this.btnSubmit.Text = "✔ Submit Report";
            this.btnSubmit.UseVisualStyleBackColor = false;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);

            // === Add Controls to Form ===
            this.Controls.Add(this.grpIssueDetails);
            this.Controls.Add(this.grpAttachments);
            this.Controls.Add(this.lblEngagement);
            this.Controls.Add(this.progressEngagement);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnSubmit);

            this.grpIssueDetails.ResumeLayout(false);
            this.grpIssueDetails.PerformLayout();
            this.grpAttachments.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion
    }
}

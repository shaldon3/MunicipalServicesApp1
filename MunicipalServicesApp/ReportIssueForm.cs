using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using MunicipalServicesApp.Models;

namespace MunicipalServicesApp
{
    public partial class ReportIssueForm : Form
    {
        private static List<Issue> _issues = new List<Issue>();
        private List<string> _attachments = new List<string>();

        private readonly string[] _encouragements = new[]
        {
            "🌟 Thank you — your report helps improve your community!",
            "📸 Tip: Add photos for faster resolution.",
            "✅ Well done! Detailed reports get quicker responses."
        };
        private int _encIndex = 0;

        public ReportIssueForm()
        {
            InitializeComponent();

            // Populate categories
            cmbCategory.Items.AddRange(new string[]
            {
                "Sanitation",
                "Roads",
                "Water / Utilities",
                "Street Lighting",
                "Other"
            });
            cmbCategory.SelectedIndex = 0;

            // Rotate engagement message
            var timer = new Timer { Interval = 3500 };
            timer.Tick += (s, e) =>
            {
                lblEngagement.Text = _encouragements[_encIndex];
                _encIndex = (_encIndex + 1) % _encouragements.Length;
            };
            timer.Start();
        }

        private void btnAttach_Click(object sender, EventArgs e)
        {
            using (var dlg = new OpenFileDialog())
            {
                dlg.Multiselect = true;
                dlg.Filter = "Images and Documents|*.jpg;*.jpeg;*.png;*.pdf;*.docx;*.doc|All Files|*.*";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    foreach (var file in dlg.FileNames)
                    {
                        _attachments.Add(file);
                        lstAttachments.Items.Add(Path.GetFileName(file));
                    }
                }
            }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLocation.Text))
            {
                MessageBox.Show("Please enter the issue location.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLocation.Focus();
                return;
            }

            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("Please select a category.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategory.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(rtbDescription.Text))
            {
                MessageBox.Show("Please enter a short description of the issue.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                rtbDescription.Focus();
                return;
            }

            var newIssue = new Issue
            {
                Location = txtLocation.Text.Trim(),
                Category = cmbCategory.SelectedItem.ToString(),
                Description = rtbDescription.Text.Trim(),
                AttachmentPaths = new List<string>(_attachments)
            };

            _issues.Add(newIssue);

            MessageBox.Show(
                $"✅ Report submitted successfully!\nReference ID: {newIssue.Id}",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearForm();
        }

        private void ClearForm()
        {
            txtLocation.Clear();
            rtbDescription.Clear();
            lstAttachments.Items.Clear();
            _attachments.Clear();
            cmbCategory.SelectedIndex = 0;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

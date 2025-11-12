using System;
using System.Windows.Forms;
using MunicipalServicesApp.Services;

namespace MunicipalServicesApp
{
    public partial class MainMenuForm : Form
    {
        private readonly RequestManager _requestManager;

        public MainMenuForm()
        {
            InitializeComponent();

            // Initialize the RequestManager instance
            _requestManager = new RequestManager();

            // Enable the buttons
            btnLocalEvents.Enabled = true;
            btnServiceStatus.Enabled = true; // Now active
        }

        // === Opens the Report Issues form ===
        private void btnReportIssues_Click(object sender, EventArgs e)
        {
            using (var reportForm = new ReportIssueForm())
            {
                reportForm.ShowDialog();
            }
        }

        // === Opens the Local Events & Announcements form ===
        private void btnLocalEvents_Click(object sender, EventArgs e)
        {
            using (var eventsForm = new LocalEventsForm())
            {
                eventsForm.ShowDialog();
            }
        }

        // === Opens the Service Status form (Part 3 feature) ===
        private void btnServiceStatus_Click(object sender, EventArgs e)
        {
            using (var statusForm = new ServiceStatusForm(_requestManager))
            {
                statusForm.ShowDialog();
            }
        }
    }
}

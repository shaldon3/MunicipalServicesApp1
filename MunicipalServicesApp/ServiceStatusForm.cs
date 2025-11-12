using System;
using System.Linq;
using System.Windows.Forms;
using MunicipalServicesApp.Models;
using MunicipalServicesApp.Services;

namespace MunicipalServicesApp
{
    public partial class ServiceStatusForm : Form
    {
        private readonly RequestManager _requestManager;

        // Constructor (main)
        public ServiceStatusForm(RequestManager requestManager)
        {
            InitializeComponent();
            _requestManager = requestManager ?? new RequestManager();

            LoadAllRequests();
        }

        // Optional empty constructor (for Designer)
        public ServiceStatusForm()
        {
            InitializeComponent();
            _requestManager = new RequestManager();
            LoadAllRequests();
        }

        // === Load all requests into ListView ===
        private void LoadAllRequests()
        {
            lvRequests.Items.Clear();

            var requests = _requestManager.GetAllRequests();

            foreach (ServiceRequest req in requests)
            {
                var item = new ListViewItem(req.RequestId);
                item.SubItems.Add(req.Description);
                item.SubItems.Add(req.Status);
                lvRequests.Items.Add(item);
            }

            lblCount.Text = $"Total Requests: {requests.Count}";
        }

        // === Search by Request ID ===
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchId = txtSearchId.Text.Trim();

            if (string.IsNullOrEmpty(searchId))
            {
                MessageBox.Show("Please enter a Request ID to search.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ServiceRequest request = _requestManager.GetRequestById(searchId);

            lvRequests.Items.Clear();

            if (request != null)
            {
                var item = new ListViewItem(request.RequestId);
                item.SubItems.Add(request.Description);
                item.SubItems.Add(request.Status);
                lvRequests.Items.Add(item);
                lblCount.Text = "Total Requests: 1";
            }
            else
            {
                MessageBox.Show("No request found with that ID.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblCount.Text = "Total Requests: 0";
            }
        }

        // === Show dependencies (mock example) ===
        private void btnShowConnections_Click(object sender, EventArgs e)
        {
            if (lvRequests.SelectedItems.Count == 0)
            {
                MessageBox.Show("Please select a request to view dependencies.", "Selection Required", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string selectedId = lvRequests.SelectedItems[0].Text;

            MessageBox.Show(
                $"Dependencies for {selectedId}:\n\n- Billing System\n- Maintenance Team\n- Citizen Feedback Portal",
                "Request Dependencies",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // === Back Button ===
        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lvRequests_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MunicipalServicesApp.Models;
using MunicipalServicesApp.Services;

namespace MunicipalServicesApp
{
    public partial class LocalEventsForm : Form
    {
        private EventManager _manager;

        public LocalEventsForm()
        {
            InitializeComponent();
            _manager = new EventManager();

            // --- Set placeholder text for search box ---
            txtKeyword.Text = "Keyword (title, tag or description)";
            txtKeyword.ForeColor = System.Drawing.Color.Gray;

            // Event handlers for placeholder behavior
            txtKeyword.GotFocus += TxtKeyword_GotFocus;
            txtKeyword.LostFocus += TxtKeyword_LostFocus;

            // Populate category combo
            var cats = _manager.GetCategories().ToList();
            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("(All)");
            foreach (var c in cats) cmbCategory.Items.Add(c);
            cmbCategory.SelectedIndex = 0;

            // Load upcoming events
            RefreshEventList(_manager.GetUpcomingEvents());

            // Show featured events
            ShowFeatured();

            // Show recommendations initially
            ShowRecommendations();
        }

        // --- Placeholder behavior ---
        private void TxtKeyword_GotFocus(object sender, EventArgs e)
        {
            if (txtKeyword.Text == "Keyword (title, tag or description)")
            {
                txtKeyword.Text = "";
                txtKeyword.ForeColor = System.Drawing.Color.Black;
            }
        }

        private void TxtKeyword_LostFocus(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtKeyword.Text))
            {
                txtKeyword.Text = "Keyword (title, tag or description)";
                txtKeyword.ForeColor = System.Drawing.Color.Gray;
            }
        }

        // --- Refresh event list ---
        private void RefreshEventList(List<EventItem> items)
        {
            lvEvents.Items.Clear();
            foreach (var ev in items)
            {
                var lvi = new ListViewItem(ev.StartDate.ToString("yyyy-MM-dd"));
                lvi.SubItems.Add(ev.Title);
                lvi.SubItems.Add(ev.Category);
                lvi.SubItems.Add(ev.Location);
                lvi.Tag = ev;
                lvEvents.Items.Add(lvi);
            }
            lblCount.Text = $"Events found: {lvEvents.Items.Count}";
        }

        // --- Show featured events ---
        private void ShowFeatured()
        {
            lvFeatured.Items.Clear();
            var featured = _manager.GetFeatured(5);
            foreach (var ev in featured)
            {
                var lvi = new ListViewItem(ev.StartDate.ToString("yyyy-MM-dd"));
                lvi.SubItems.Add(ev.Title);
                lvi.SubItems.Add(ev.Category);
                lvi.Tag = ev;
                lvFeatured.Items.Add(lvi);
            }
        }

        // --- Show recommendations ---
        private void ShowRecommendations()
        {
            lvRecommendations.Items.Clear();
            var recs = _manager.Recommend(5);
            foreach (var ev in recs)
            {
                var lvi = new ListViewItem(ev.StartDate.ToString("yyyy-MM-dd"));
                lvi.SubItems.Add(ev.Title);
                lvi.SubItems.Add(ev.Category);
                lvi.Tag = ev;
                lvRecommendations.Items.Add(lvi);
            }
        }

        // --- Search button ---
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string category = (cmbCategory.SelectedIndex > 0) ? cmbCategory.SelectedItem.ToString() : null;
            DateTime? start = null, end = null;
            if (dtpStart.Checked) start = dtpStart.Value.Date;
            if (dtpEnd.Checked) end = dtpEnd.Value.Date;

            string keyword = txtKeyword.Text.Trim();
            if (keyword == "Keyword (title, tag or description)") keyword = ""; // ignore placeholder text

            var results = _manager.Search(category, start, end, keyword);
            RefreshEventList(results);
            ShowRecommendations(); // recommendations adapt based on searches
        }

        // --- Double click to view details ---
        private void lvEvents_DoubleClick(object sender, EventArgs e)
        {
            if (lvEvents.SelectedItems.Count == 0) return;
            var ev = lvEvents.SelectedItems[0].Tag as EventItem;
            ShowEventDetails(ev);
        }

        // --- Show event details popup ---
        private void ShowEventDetails(EventItem ev)
        {
            if (ev == null) return;
            _manager.MarkViewed(ev.Id);
            var text = $"Title: {ev.Title}\nCategory: {ev.Category}\nDate: {ev.StartDate:yyyy-MM-dd HH:mm} - {ev.EndDate:yyyy-MM-dd HH:mm}\nLocation: {ev.Location}\n\nDescription:\n{ev.Description}\n\nTags: {string.Join(", ", ev.Tags)}";
            MessageBox.Show(text, "Event Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ShowRecommendations(); // refresh recommendations
        }

        // --- Clear button ---
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtKeyword.Text = "Keyword (title, tag or description)";
            txtKeyword.ForeColor = System.Drawing.Color.Gray;
            dtpStart.Checked = false;
            dtpEnd.Checked = false;
            cmbCategory.SelectedIndex = 0;
            RefreshEventList(_manager.GetUpcomingEvents());
        }
    }
}

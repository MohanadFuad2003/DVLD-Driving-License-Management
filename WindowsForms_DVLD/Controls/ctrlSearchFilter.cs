using DVLD_Domain.GenericSearch;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace WindowsForms_DVLD
{
    // The filter on top of every list screen. "None" shows all the records.
    public partial class ctrlSearchFilter : UserControl
    {
        private readonly Dictionary<string, string[]> _choices = new Dictionary<string, string[]>();

        public event EventHandler Search;

        public ctrlSearchFilter()
        {
            InitializeComponent();
        }

        // A filter with fixed values, for example Status: New, Cancelled, Completed.
        public void SetChoices(string filter, params string[] values)
        {
            _choices[filter] = values;
        }

        public void SetFilters(params string[] filters)
        {
            cmbFilterBy.Items.Clear();
            cmbFilterBy.Items.Add("None");
            cmbFilterBy.Items.AddRange(filters);
            cmbFilterBy.SelectedIndex = 0;
        }

        public clsGenericSearch GetSearch()
        {
            return new clsGenericSearch
            {
                FilterBy = cmbFilterBy.Text,
                SearchValue = cmbFilterValue.Visible ? cmbFilterValue.Text : txtFilterValue.Text.Trim()
            };
        }

        private void OnSearch()
        {
            Search?.Invoke(this, EventArgs.Empty);
        }

        private void cmbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool isChoice = _choices.ContainsKey(cmbFilterBy.Text);

            txtFilterValue.Clear();
            txtFilterValue.Enabled = cmbFilterBy.SelectedIndex > 0;
            txtFilterValue.Visible = !isChoice;
            cmbFilterValue.Visible = isChoice;

            if (isChoice)
            {
                cmbFilterValue.Items.Clear();
                cmbFilterValue.Items.AddRange(_choices[cmbFilterBy.Text]);
                cmbFilterValue.SelectedIndex = 0;
                return;
            }

            if (cmbFilterBy.SelectedIndex == 0)
                OnSearch();
        }

        private void cmbFilterValue_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbFilterValue.SelectedIndex >= 0)
                OnSearch();
        }

        private void txtFilterValue_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
                return;

            e.SuppressKeyPress = true;
            OnSearch();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            OnSearch();
        }
    }
}

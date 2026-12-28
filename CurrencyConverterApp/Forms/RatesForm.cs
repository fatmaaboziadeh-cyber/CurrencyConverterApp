using System;
using System.Globalization;
using System.Windows.Forms;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class RatesForm : Form
    {
        private readonly IRateService _rateService;
        private bool _isLoadingDates = false;

        public RatesForm(IRateService rateService)
        {
            InitializeComponent();
            _rateService = rateService ?? throw new ArgumentNullException(nameof(rateService));

            SetupGrid();
            cmbDates.SelectedIndexChanged += CmbDates_SelectedIndexChanged;
            btnImport.Click += BtnImport_Click;

            RefreshDatesList();
        }

        private void SetupGrid()
        {
            dgvRates.AutoGenerateColumns = false;
            dgvRates.Columns.Clear();
            dgvRates.Columns.Add("Code", "الرمز");
            dgvRates.Columns.Add("Name", "العملة");
            dgvRates.Columns.Add("Rate", "لكل دولار");

            dgvRates.ReadOnly = true;
            dgvRates.AllowUserToAddRows = false;
            dgvRates.AllowUserToDeleteRows = false;
            dgvRates.AllowUserToResizeRows = false;
            dgvRates.MultiSelect = false;
            dgvRates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRates.RowHeadersVisible = false;
        }

        private void RefreshDatesList()
        {
            string previousDate = cmbDates.SelectedItem?.ToString();

            _isLoadingDates = true;
            cmbDates.Items.Clear();

            foreach (DateTime date in _rateService.Archive.Keys)
            {
                cmbDates.Items.Add(date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
            }

            _isLoadingDates = false;

            if (cmbDates.Items.Count > 0)
            {
                int prevIndex = !string.IsNullOrEmpty(previousDate) ? cmbDates.Items.IndexOf(previousDate) : -1;
                cmbDates.SelectedIndex = prevIndex >= 0 ? prevIndex : cmbDates.Items.Count - 1;
                LoadSelectedDateRates();
            }
            else
            {
                dgvRates.Rows.Clear();
                lblCount.Text = "عدد العملات: 0 (لا توجد بيانات)";
            }
        }

        private void CmbDates_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingDates)
                return;

            LoadSelectedDateRates();
        }

        private void LoadSelectedDateRates()
        {
            if (cmbDates.SelectedItem == null)
            {
                dgvRates.Rows.Clear();
                lblCount.Text = "عدد العملات: 0 (لا توجد بيانات)";
                return;
            }

            string dateText = cmbDates.SelectedItem.ToString();
            if (!DateTime.TryParseExact(dateText, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime selectedDate))
            {
                MessageBox.Show("صيغة التاريخ المحددة غير صالحة.", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_rateService.Archive.TryGetValue(selectedDate.Date, out DailyRates daily))
            {
                dgvRates.Rows.Clear();
                foreach (var item in daily.Rates)
                {
                    dgvRates.Rows.Add(
                        item.Key,
                        DailyRates.GetArabicName(item.Key),
                        item.Value.ToString("0.0000", CultureInfo.InvariantCulture)
                    );
                }

                string formattedDate = daily.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
                lblCount.Text = $"عدد العملات: {daily.Rates.Count} | التاريخ: {formattedDate}";
            }
            else
            {
                dgvRates.Rows.Clear();
                lblCount.Text = "عدد العملات: 0 (لا توجد أسعار لهذا التاريخ)";
            }
        }

        private void BtnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "JSON Files (*.json)|*.json";
                ofd.Multiselect = true;
                ofd.Title = "اختر ملفات أسعار العملات (JSON)";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    int importedCount = 0;
                    foreach (string file in ofd.FileNames)
                    {
                        try
                        {
                            _rateService.ImportFile(file);
                            importedCount++;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"فشل قراءة الملف:\n{file}\nالسبب: {ex.Message}",
                                "خطأ في الاستيراد", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }

                    if (importedCount > 0)
                    {
                        RefreshDatesList();
                        MessageBox.Show($"تم استيراد {importedCount} ملف بنجاح.", "نجاح",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }
    }
}
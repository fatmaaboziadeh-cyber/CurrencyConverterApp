using System;
using System.Globalization;
using System.Windows.Forms;
using CurrencyConverterApp.Models;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class ConverterForm : Form
    {
        private readonly IRateService _rateService;
        private readonly ConversionService _conversionService;
        private bool _isInitializing = false;

        public ConverterForm(
            IRateService rateService,
            ConversionService conversionService,
            string presetFrom = null,
            string presetTo = null)
        {
            InitializeComponent();
            _rateService = rateService ?? throw new ArgumentNullException(nameof(rateService));
            _conversionService = conversionService ?? throw new ArgumentNullException(nameof(conversionService));

            txtResult.ReadOnly = true;

            LoadLatestCurrencies(presetFrom, presetTo);

            cmbFromCurrency.SelectedIndexChanged += InputsChanged;
            cmbToCurrency.SelectedIndexChanged += InputsChanged;
            txtAmount.TextChanged += InputsChanged;
            btnSwap.Click += BtnSwap_Click;
            btnConvert.Click += BtnConvert_Click;
            btnAddFavorite.Click += BtnAddFavorite_Click;

            CalculateConversion(showErrors: false);
        }

        private void LoadLatestCurrencies(string presetFrom, string presetTo)
        {
            _isInitializing = true;
            cmbFromCurrency.Items.Clear();
            cmbToCurrency.Items.Clear();

            DailyRates latest = _rateService.GetLatestRates();
            if (latest == null || latest.Rates.Count == 0)
            {
                lblLatestDate.Text = "أحدث تاريخ للأسعار: لا توجد بيانات";
                _isInitializing = false;
                return;
            }

            lblLatestDate.Text = $"أحدث تاريخ للأسعار: {latest.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)}";

            foreach (string code in latest.Rates.Keys)
            {
                cmbFromCurrency.Items.Add(code);
                cmbToCurrency.Items.Add(code);
            }

            SelectCurrency(cmbFromCurrency, presetFrom, "USD", 0);
            SelectCurrency(cmbToCurrency, presetTo, "ILS", cmbToCurrency.Items.Count > 1 ? 1 : 0);

            _isInitializing = false;
        }

        private static void SelectCurrency(ComboBox combo, string preset, string fallbackCode, int fallbackIndex)
        {
            if (!string.IsNullOrWhiteSpace(preset))
            {
                for (int i = 0; i < combo.Items.Count; i++)
                {
                    if (string.Equals(combo.Items[i].ToString(), preset.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        combo.SelectedIndex = i;
                        return;
                    }
                }
            }

            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (string.Equals(combo.Items[i].ToString(), fallbackCode, StringComparison.OrdinalIgnoreCase))
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }

            if (combo.Items.Count > fallbackIndex && fallbackIndex >= 0)
                combo.SelectedIndex = fallbackIndex;
        }

        private void InputsChanged(object sender, EventArgs e)
        {
            if (_isInitializing) return;
            CalculateConversion(showErrors: false);
        }

        private void BtnSwap_Click(object sender, EventArgs e)
        {
            if (cmbFromCurrency.SelectedItem == null || cmbToCurrency.SelectedItem == null)
                return;

            _isInitializing = true;
            object temp = cmbFromCurrency.SelectedItem;
            cmbFromCurrency.SelectedItem = cmbToCurrency.SelectedItem;
            cmbToCurrency.SelectedItem = temp;
            _isInitializing = false;

            CalculateConversion(showErrors: false);
        }

        private void BtnConvert_Click(object sender, EventArgs e)
        {
            CalculateConversion(showErrors: true);
        }

        private void CalculateConversion(bool showErrors)
        {
            DailyRates latest = _rateService.GetLatestRates();
            if (latest == null || cmbFromCurrency.SelectedItem == null || cmbToCurrency.SelectedItem == null)
            {
                txtResult.Text = string.Empty;
                lblUnitRate.Text = string.Empty;
                return;
            }

            string fromCode = cmbFromCurrency.SelectedItem.ToString();
            string toCode = cmbToCurrency.SelectedItem.ToString();

            if (!latest.TryGetRate(fromCode, out decimal rateFrom) ||
                !latest.TryGetRate(toCode, out decimal rateTo))
            {
                txtResult.Text = string.Empty;
                lblUnitRate.Text = string.Empty;
                return;
            }

            decimal unitRate = _conversionService.GetUnitRate(rateFrom, rateTo);
            lblUnitRate.Text = $"1 {fromCode} = {unitRate.ToString("0.000000", CultureInfo.InvariantCulture)} {toCode}";

            string amountText = txtAmount.Text.Trim();
            if (string.IsNullOrEmpty(amountText))
            {
                txtResult.Text = string.Empty;
                return;
            }

            if (!decimal.TryParse(amountText, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal amount) &&
                !decimal.TryParse(amountText, NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
            {
                txtResult.Text = string.Empty;
                if (showErrors)
                    MessageBox.Show("يرجى إدخال مبلغ رقمي صحيح.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (amount < 0m)
            {
                txtResult.Text = string.Empty;
                if (showErrors)
                    MessageBox.Show("لا يُسمح بإدخال مبلغ سالب.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal result = _conversionService.ConvertAmount(amount, rateFrom, rateTo);
            txtResult.Text = $"{result.ToString("0.0000", CultureInfo.InvariantCulture)} {toCode}";
        }

        private void BtnAddFavorite_Click(object sender, EventArgs e)
        {
            if (cmbFromCurrency.SelectedItem == null || cmbToCurrency.SelectedItem == null)
                return;

            string fromCode = cmbFromCurrency.SelectedItem.ToString();
            string toCode = cmbToCurrency.SelectedItem.ToString();

            if (_conversionService.AddFavorite(fromCode, toCode, out string message))
                MessageBox.Show(message, "المفضلة", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
                MessageBox.Show(message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void label4_Click(object sender, EventArgs e)
        {
        }

        private void ConverterForm_Load(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void label2_Click(object sender, EventArgs e)
        {
        }
    }
}
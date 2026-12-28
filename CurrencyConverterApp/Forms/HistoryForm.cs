using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class HistoryForm : Form
    {
        private readonly IRateService _rateService;
        private readonly List<Tuple<DateTime, decimal>> _points = new List<Tuple<DateTime, decimal>>();

        public HistoryForm(IRateService rateService)
        {
            InitializeComponent();
            _rateService = rateService ?? throw new ArgumentNullException(nameof(rateService));

            DoubleBuffered = true;

            dtpFrom.Format = DateTimePickerFormat.Custom;
            dtpFrom.CustomFormat = "yyyy-MM-dd";

            dtpTo.Format = DateTimePickerFormat.Custom;
            dtpTo.CustomFormat = "yyyy-MM-dd";

            LoadCurrenciesAndDates();
            btnShowChart.Click += BtnShowChart_Click;
            pnlChart.Paint += PnlChart_Paint;

            if (cmbCurrency.Items.Count > 0)
            {
                BuildSeries(showNoDataMessage: false);
            }
            else
            {
                UpdateStatsEmpty();
            }
        }

        private void LoadCurrenciesAndDates()
        {
            cmbCurrency.Items.Clear();

            var codes = new SortedSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var daily in _rateService.Archive.Values)
            {
                foreach (string code in daily.Rates.Keys)
                {
                    if (!string.Equals(code, "USD", StringComparison.OrdinalIgnoreCase))
                    {
                        codes.Add(code.ToUpperInvariant());
                    }
                }
            }

            foreach (string code in codes)
            {
                cmbCurrency.Items.Add(code);
            }

            if (cmbCurrency.Items.Contains("ILS"))
                cmbCurrency.SelectedItem = "ILS";
            else if (cmbCurrency.Items.Count > 0)
                cmbCurrency.SelectedIndex = 0;

            if (_rateService.Archive.Count > 0)
            {
                DateTime minDate = _rateService.Archive.Keys.First().Date;
                DateTime maxDate = _rateService.Archive.Keys.Last().Date;

                dtpFrom.MinDate = DateTimePicker.MinimumDateTime;
                dtpFrom.MaxDate = DateTimePicker.MaximumDateTime;
                dtpTo.MinDate = DateTimePicker.MinimumDateTime;
                dtpTo.MaxDate = DateTimePicker.MaximumDateTime;

                dtpFrom.Value = minDate;
                dtpTo.Value = maxDate;
            }
        }

        private void BtnShowChart_Click(object sender, EventArgs e)
        {
            BuildSeries(showNoDataMessage: true);
        }

        private void BuildSeries(bool showNoDataMessage)
        {
            _points.Clear();

            if (cmbCurrency.SelectedItem == null)
            {
                if (showNoDataMessage)
                    MessageBox.Show("لا توجد عملات متاحة للتحليل.", "تنبيه",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                UpdateStatsEmpty();
                pnlChart.Invalidate();
                return;
            }

            DateTime startDate = dtpFrom.Value.Date;
            DateTime endDate = dtpTo.Value.Date;

            if (startDate > endDate)
            {
                MessageBox.Show("تاريخ البداية يجب أن يكون أقدم من أو يساوي تاريخ النهاية.",
                    "تحقق من الفترة", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string currency = cmbCurrency.SelectedItem.ToString();

            // SortedList مرتب زمنياً مسبقاً؛ نستخرج فقط الأيام الموجودة فعلياً داخل الفترة
            foreach (var entry in _rateService.Archive)
            {
                DateTime entryDate = entry.Key.Date;
                if (entryDate >= startDate && entryDate <= endDate)
                {
                    if (entry.Value.TryGetRate(currency, out decimal rate))
                    {
                        _points.Add(Tuple.Create(entryDate, rate));
                    }
                }
            }

            if (_points.Count == 0)
            {
                UpdateStatsEmpty();
                pnlChart.Invalidate();
                if (showNoDataMessage)
                {
                    MessageBox.Show("لا توجد بيانات متوفرة للعملة المختارة ضمن الفترة المحددة.",
                        "لا توجد بيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                return;
            }

            int daysCount = _points.Count;
            decimal minRate = _points.Min(p => p.Item2);
            decimal maxRate = _points.Max(p => p.Item2);
            decimal avgRate = _points.Average(p => p.Item2);

            lblStats.Text =
                $"عدد الأيام: {daysCount} | أدنى: {minRate.ToString("0.0000", CultureInfo.InvariantCulture)} | " +
                $"أعلى: {maxRate.ToString("0.0000", CultureInfo.InvariantCulture)} | " +
                $"المتوسط: {avgRate.ToString("0.0000", CultureInfo.InvariantCulture)}";

            pnlChart.Invalidate();
        }

        private void UpdateStatsEmpty()
        {
            lblStats.Text = "عدد الأيام: 0 | أدنى: - | أعلى: - | المتوسط: -";
        }

        private void PnlChart_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            if (_points.Count == 0)
            {
                using (Font f = new Font("Tahoma", 10))
                using (Brush b = new SolidBrush(Color.Gray))
                {
                    g.DrawString("لا توجد بيانات للرسم في هذه الفترة", f, b, 20, 20);
                }
                return;
            }

            int padLeft = 65;
            int padRight = 25;
            int padTop = 20;
            int padBottom = 35;

            int plotWidth = Math.Max(50, pnlChart.Width - padLeft - padRight);
            int plotHeight = Math.Max(50, pnlChart.Height - padTop - padBottom);

            decimal minVal = _points.Min(p => p.Item2);
            decimal maxVal = _points.Max(p => p.Item2);
            if (minVal == maxVal)
            {
                minVal -= 0.01m;
                maxVal += 0.01m;
            }

            using (Pen axisPen = new Pen(Color.Silver, 1))
            using (Pen linePen = new Pen(Color.SteelBlue, 2.5f))
            using (Brush pointBrush = new SolidBrush(Color.DarkBlue))
            using (Brush textBrush = new SolidBrush(Color.DimGray))
            using (Font labelFont = new Font("Tahoma", 8))
            {
                // محور ص (أدنى وأعلى قيمة)
                g.DrawLine(axisPen, padLeft, padTop, padLeft, padTop + plotHeight);
                g.DrawString(maxVal.ToString("0.0000", CultureInfo.InvariantCulture), labelFont, textBrush, 5, padTop - 4);
                g.DrawString(minVal.ToString("0.0000", CultureInfo.InvariantCulture), labelFont, textBrush, 5, padTop + plotHeight - 8);

                // محور س (التاريخ)
                g.DrawLine(axisPen, padLeft, padTop + plotHeight, padLeft + plotWidth, padTop + plotHeight);

                PointF[] screenPoints = new PointF[_points.Count];
                for (int i = 0; i < _points.Count; i++)
                {
                    float x;
                    if (_points.Count == 1)
                        x = padLeft + plotWidth / 2f;
                    else
                        x = padLeft + (i * (float)plotWidth / (_points.Count - 1));

                    float normalizedY = (float)((_points[i].Item2 - minVal) / (maxVal - minVal));
                    float y = padTop + plotHeight - (normalizedY * plotHeight);

                    screenPoints[i] = new PointF(x, y);

                    string dateLabel = _points[i].Item1.ToString("MM-dd", CultureInfo.InvariantCulture);
                    g.DrawString(dateLabel, labelFont, textBrush, x - 14, padTop + plotHeight + 6);
                }

                if (screenPoints.Length > 1)
                {
                    g.DrawLines(linePen, screenPoints);
                }

                foreach (PointF pt in screenPoints)
                {
                    g.FillEllipse(pointBrush, pt.X - 4, pt.Y - 4, 8, 8);
                }
            }
        }
    }
}
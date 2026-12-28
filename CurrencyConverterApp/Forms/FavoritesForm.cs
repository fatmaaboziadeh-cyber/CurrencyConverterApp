using System;
using System.Windows.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class FavoritesForm : Form
    {
        private readonly ConversionService _conversionService;
        private readonly Action<string, string> _onUsePair;

        public FavoritesForm(ConversionService conversionService, Action<string, string> onUsePair)
        {
            InitializeComponent();
            _conversionService = conversionService ?? throw new ArgumentNullException(nameof(conversionService));
            _onUsePair = onUsePair;

            SetupGrid();
            RefreshGrid();

            btnUsePair.Click += BtnUsePair_Click;
            btnDeletePair.Click += BtnDeletePair_Click;
            dgvFavorites.CellDoubleClick += DgvFavorites_CellDoubleClick;
        }

        private void SetupGrid()
        {
            dgvFavorites.AutoGenerateColumns = false;
            dgvFavorites.Columns.Clear();
            dgvFavorites.Columns.Add("FromCurrency", "من عملة");
            dgvFavorites.Columns.Add("ToCurrency", "إلى عملة");

            dgvFavorites.ReadOnly = true;
            dgvFavorites.AllowUserToAddRows = false;
            dgvFavorites.AllowUserToDeleteRows = false;
            dgvFavorites.AllowUserToResizeRows = false;
            dgvFavorites.MultiSelect = false;
            dgvFavorites.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFavorites.RowHeadersVisible = false;
        }

        private void RefreshGrid()
        {
            dgvFavorites.Rows.Clear();
            foreach (var pair in _conversionService.Favorites)
            {
                dgvFavorites.Rows.Add(pair.Item1, pair.Item2);
            }
        }

        private int GetSelectedRowIndex()
        {
            if (dgvFavorites.SelectedRows.Count > 0)
                return dgvFavorites.SelectedRows[0].Index;

            if (dgvFavorites.CurrentRow != null)
                return dgvFavorites.CurrentRow.Index;

            return -1;
        }

        private void UseSelectedRow(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvFavorites.Rows.Count)
                return;

            string fromCurrency = dgvFavorites.Rows[rowIndex].Cells[0].Value?.ToString();
            string toCurrency = dgvFavorites.Rows[rowIndex].Cells[1].Value?.ToString();

            if (!string.IsNullOrWhiteSpace(fromCurrency) && !string.IsNullOrWhiteSpace(toCurrency))
            {
                _onUsePair?.Invoke(fromCurrency, toCurrency);
            }
        }

        private void BtnUsePair_Click(object sender, EventArgs e)
        {
            int rowIndex = GetSelectedRowIndex();
            if (rowIndex < 0)
            {
                MessageBox.Show("يرجى تحديد زوج عملات من الجدول أولاً.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            UseSelectedRow(rowIndex);
        }

        private void DgvFavorites_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // تجاهل النقر على رؤوس الأعمدة (e.RowIndex < 0)
            if (e.RowIndex < 0)
                return;

            UseSelectedRow(e.RowIndex);
        }

        private void BtnDeletePair_Click(object sender, EventArgs e)
        {
            int index = GetSelectedRowIndex();
            if (index < 0)
            {
                MessageBox.Show("يرجى تحديد زوج عملات لحذفه.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_conversionService.RemoveFavoriteAt(index))
            {
                RefreshGrid();
            }
        }
    }
}
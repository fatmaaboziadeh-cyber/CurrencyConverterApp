using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp
{
    public partial class Form1 : Form
    {
        public bool IsLoggedOut { get; private set; } = false;
        private bool isSidebarExpanded = true;
        private readonly IRateService _rateService = new JsonRateService();
        private readonly ConversionService _conversionService = new ConversionService();
        private Form currentChildForm = null;

        public Form1()
        {
            InitializeComponent();
            _rateService.LoadFromFolder(Path.Combine(Application.StartupPath, "Data"));
            HighlightButton(button2); // الرئيسية نشطة في البداية
            OpenChildForm(new Forms.HomeForm());
        }

        private void HighlightButton(Button activeButton)
        {
            Button[] navButtons = { button2, button3, button4, button5, button6 };
            foreach (Button btn in navButtons)
            {
                if (btn != null)
                {
                    btn.BackColor = (btn == activeButton) ? Color.SteelBlue : pnlSidebar.BackColor;
                }
            }
        }

        // زر: القائمة (طي وتوسيع)
        private void button1_Click(object sender, EventArgs e)
        {
            if (isSidebarExpanded)
            {
                pnlSidebar.Width = 70;
                isSidebarExpanded = false;
            }
            else
            {
                pnlSidebar.Width = 180;
                isSidebarExpanded = true;
            }
        }

        // زر: الرئيسية
        private void button2_Click(object sender, EventArgs e)
        {
            HighlightButton(button2);
            OpenChildForm(new Forms.HomeForm());
        }

        // زر: أسعار العملات
        private void button3_Click(object sender, EventArgs e)
        {
            HighlightButton(button3);
            OpenChildForm(new Forms.RatesForm(_rateService));
        }

        private void pnlSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        // زر: تحويل العملات
        private void button4_Click(object sender, EventArgs e)
        {
            HighlightButton(button4);
            OpenChildForm(new Forms.ConverterForm(_rateService, _conversionService));
        }

        // زر: المفضلة (سنربطه لاحقاً)
        private void button5_Click(object sender, EventArgs e)
        {
            HighlightButton(button5);
            OpenChildForm(new Forms.FavoritesForm(_conversionService, (fromCur, toCur) =>
            {
                HighlightButton(button4);
                OpenChildForm(new Forms.ConverterForm(_rateService, _conversionService, fromCur, toCur));
            }));
        }

        // زر: التحليل التاريخي (سنربطه لاحقاً)
        private void button6_Click(object sender, EventArgs e)
        {
            HighlightButton(button6);
            OpenChildForm(new Forms.HistoryForm(_rateService));
        }

        // زر: تسجيل الخروج
        private void button7_Click(object sender, EventArgs e)
        {
            _conversionService.ClearFavorites();
            IsLoggedOut = true;
            this.Close();
        }

        private void OpenChildForm(Form childForm)
        {
            if (childForm == null || pnlContent == null)
                return;

            if (currentChildForm != null)
            {
                currentChildForm.Close();
            }

            currentChildForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            pnlContent.Controls.Clear();
            pnlContent.Controls.Add(childForm);
            childForm.BringToFront();
            childForm.Show();
        }
    }
}
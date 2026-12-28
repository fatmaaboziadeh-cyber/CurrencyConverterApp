using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using CurrencyConverterApp.Services;

namespace CurrencyConverterApp.Forms
{
    public partial class HomeForm : Form
    {
        private readonly IRateService _rateService;
        private readonly ConversionService _conversionService;
        private Panel pnlMenu;
        private Panel pnlContent;
        private Form _activeChild;
        private bool _isMenuCollapsed;
        private Button[] _navButtons;

        public bool IsLoggedOut { get; private set; }

        public HomeForm()
        {
            InitializeComponent();

            _rateService = new JsonRateService();
            string dataFolder = Path.Combine(Application.StartupPath, "Data");
            _rateService.LoadFromFolder(dataFolder);

            _conversionService = new ConversionService();

            BuildMainScreen();
        }

        private void BuildMainScreen()
        {
            Text = "نظام تحويل العملات";
            Size = new Size(1000, 650);
            StartPosition = FormStartPosition.CenterScreen;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = false;

            Controls.Clear();

            pnlContent = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                AutoScroll = true,
                RightToLeft = RightToLeft.No
            };

            pnlMenu = new Panel
            {
                Dock = DockStyle.Right,
                Width = 190,
                BackColor = Color.SteelBlue,
                RightToLeft = RightToLeft.Yes
            };

            // ترتيب الإضافة مهم في WinForms: Fill أولاً ثم Right
            Controls.Add(pnlContent);
            Controls.Add(pnlMenu);

            Button btnToggle = CreateMenuButton("القائمة", 20, BtnToggleMenu_Click);
            btnToggle.BackColor = Color.FromArgb(55, 110, 155);

            Button btnHome = CreateMenuButton("الرئيسية", 80, BtnHome_Click);
            Button btnRates = CreateMenuButton("أسعار العملات", 135, BtnRates_Click);
            Button btnConverter = CreateMenuButton("تحويل العملات", 190, BtnConverter_Click);
            Button btnFavorites = CreateMenuButton("المفضلة", 245, BtnFavorites_Click);
            Button btnHistory = CreateMenuButton("التحليل التاريخي", 300, BtnHistory_Click);
            Button btnLogout = CreateMenuButton("تسجيل الخروج", 380, BtnLogout_Click);

            _navButtons = new[] { btnHome, btnRates, btnConverter, btnFavorites, btnHistory, btnLogout };

            pnlMenu.Controls.Add(btnToggle);
            foreach (Button btn in _navButtons)
                pnlMenu.Controls.Add(btn);

            ShowHome();
        }

        private Button CreateMenuButton(string title, int top, EventHandler clickEvent)
        {
            Button btn = new Button
            {
                Text = title,
                Tag = title,
                Width = 170,
                Height = 42,
                Left = 10,
                Top = top,
                BackColor = Color.FromArgb(78, 138, 186),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Tahoma", 10),
                TextAlign = ContentAlignment.MiddleRight
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += clickEvent;
            return btn;
        }

        private void BtnToggleMenu_Click(object sender, EventArgs e)
        {
            _isMenuCollapsed = !_isMenuCollapsed;
            pnlMenu.Width = _isMenuCollapsed ? 62 : 190;

            foreach (Button btn in _navButtons)
            {
                btn.Width = _isMenuCollapsed ? 42 : 170;
                btn.Text = _isMenuCollapsed ? "•" : (btn.Tag?.ToString() ?? string.Empty);
                btn.TextAlign = _isMenuCollapsed ? ContentAlignment.MiddleCenter : ContentAlignment.MiddleRight;
            }
        }

        private void ShowHome()
        {
            DisposeActiveChild();
            pnlContent.Controls.Clear();

            Panel wrapper = new Panel
            {
                Dock = DockStyle.Fill,
                RightToLeft = RightToLeft.Yes,
                Padding = new Padding(40, 80, 50, 40)
            };

            Label lblTitle = new Label
            {
                Text = "نظام تحويل العملات",
                Font = new Font("Tahoma", 20, FontStyle.Bold),
                ForeColor = Color.SteelBlue,
                AutoSize = true,
                RightToLeft = RightToLeft.Yes,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            Label lblWelcome = new Label
            {
                Text = "مرحباً بك في نظام تحويل العملات",
                Font = new Font("Tahoma", 14, FontStyle.Bold),
                ForeColor = Color.SteelBlue,
                AutoSize = true,
                RightToLeft = RightToLeft.Yes,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            Label lblDesc = new Label
            {
                Text = "إدارة أسعار الصرف وتحويل العملات وتحليلها تاريخياً\nاختر إحدى الوظائف من القائمة الجانبية",
                Font = new Font("Tahoma", 12),
                ForeColor = Color.SteelBlue,
                AutoSize = true,
                RightToLeft = RightToLeft.Yes,
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };

            wrapper.Controls.Add(lblTitle);
            wrapper.Controls.Add(lblWelcome);
            wrapper.Controls.Add(lblDesc);
            pnlContent.Controls.Add(wrapper);

            lblTitle.Top = 60;
            lblWelcome.Top = 125;
            lblDesc.Top = 175;

            lblTitle.Left = Math.Max(40, pnlContent.ClientSize.Width - lblTitle.Width - 50);
            lblWelcome.Left = Math.Max(40, pnlContent.ClientSize.Width - lblWelcome.Width - 50);
            lblDesc.Left = Math.Max(40, pnlContent.ClientSize.Width - lblDesc.Width - 50);
        }

        private void DisposeActiveChild()
        {
            if (_activeChild != null)
            {
                _activeChild.Close();
                _activeChild.Dispose();
                _activeChild = null;
            }
        }

        private void OpenChildForm(Form child)
        {
            DisposeActiveChild();
            pnlContent.Controls.Clear();

            _activeChild = child;
            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;

            pnlContent.Controls.Add(child);
            child.Show();
        }

        private void BtnHome_Click(object sender, EventArgs e)
        {
            ShowHome();
        }

        private void BtnRates_Click(object sender, EventArgs e)
        {
            OpenChildForm(new RatesForm(_rateService));
        }

        private void BtnConverter_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ConverterForm(_rateService, _conversionService));
        }

        private void BtnFavorites_Click(object sender, EventArgs e)
        {
            OpenChildForm(new FavoritesForm(
                _conversionService,
                (from, to) =>
                {
                    OpenChildForm(new ConverterForm(_rateService, _conversionService, from, to));
                }));
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            _conversionService.ClearFavorites();
            IsLoggedOut = true;
            Close();
        }

        private void BtnHistory_Click(object sender, EventArgs e)
        {
            OpenChildForm(new HistoryForm(_rateService));
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }
    }
}
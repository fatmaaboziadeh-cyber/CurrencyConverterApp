using System;
using System.Windows.Forms;

namespace CurrencyConverterApp.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            AcceptButton = btnLogin;
            txtPassword.UseSystemPasswordChar = true;
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = false;
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void label3_Click(object sender, EventArgs e)
        {
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            int centerX = (ClientSize.Width - btnLogin.Width) / 2;
            label1.Left = (ClientSize.Width - label1.Width) / 2;
            txtUsername.Left = centerX + 10;
            label3.Left = txtUsername.Left + txtUsername.Width + 12;
            txtPassword.Left = centerX + 10;
            label2.Left = txtPassword.Left + txtPassword.Width + 12;
            btnLogin.Left = centerX;
            txtUsername.Focus();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("يرجى إدخال اسم المستخدم وكلمة المرور.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            if (username == "Admin" && password == "123")
            {
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة.", "خطأ",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}
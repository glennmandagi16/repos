using System;
using System.Drawing;
using System.Windows.Forms;
using LockBoxManager.Services;
using LockBoxManager.Models;

namespace LockBoxManager.Forms
{
    public partial class LoginForm : Form
    {
        private Label lblMessage;
        private TextBox txtPassword;
        private Button btnLogin;
        private StorageService _storage;

        public string MasterPassword { get; private set; }
        public LockBoxData Data { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            _storage = new StorageService();
            
            if (!_storage.DataExists)
            {
                lblMessage.Text = "Selamat Datang! Silakan buat Kata Sandi Utama untuk pertama kali.";
                btnLogin.Text = "Buat Vault";
            }
            else
            {
                lblMessage.Text = "Masukkan Kata Sandi Utama untuk membuka Vault.";
                btnLogin.Text = "Buka";
            }
        }

        private void InitializeComponent()
        {
            this.lblMessage = new Label();
            this.txtPassword = new TextBox();
            this.btnLogin = new Button();
            this.SuspendLayout();

            // lblMessage
            this.lblMessage.Location = new Point(20, 20);
            this.lblMessage.Size = new Size(340, 40);
            this.lblMessage.TextAlign = ContentAlignment.MiddleCenter;
            this.lblMessage.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            // txtPassword
            this.txtPassword.Location = new Point(50, 70);
            this.txtPassword.Size = new Size(280, 25);
            this.txtPassword.PasswordChar = '●';
            this.txtPassword.TextAlign = HorizontalAlignment.Center;

            // btnLogin
            this.btnLogin.Location = new Point(130, 110);
            this.btnLogin.Size = new Size(120, 35);
            this.btnLogin.BackColor = Color.FromArgb(52, 152, 219);
            this.btnLogin.ForeColor = Color.White;
            this.btnLogin.FlatStyle = FlatStyle.Flat;
            this.btnLogin.Text = "Buka";
            this.btnLogin.Click += btnLogin_Click;

            // LoginForm
            this.ClientSize = new Size(380, 170);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.txtPassword);
            this.Controls.Add(this.btnLogin);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "LockBox Manager - Login";
            this.AcceptButton = btnLogin;
            
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string pass = txtPassword.Text;
            if (string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Kata sandi tidak boleh kosong!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!_storage.DataExists)
            {
                MasterPassword = pass;
                Data = new LockBoxData();
                _storage.SaveData(Data, MasterPassword);
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                var data = _storage.LoadData(pass);
                if (data != null)
                {
                    MasterPassword = pass;
                    Data = data;
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("Kata sandi salah!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                }
            }
        }
    }
}

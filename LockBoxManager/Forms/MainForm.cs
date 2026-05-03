using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using LockBoxManager.Models;
using LockBoxManager.Services;

namespace LockBoxManager.Forms
{
    public partial class MainForm : Form
    {
        private readonly string _masterPassword;
        private readonly LockBoxData _data;
        private readonly StorageService _storage;
        private LockBoxEntry _currentEntry;
        private bool _isEditing = false;

        private ListBox lstEntries;
        private TextBox txtSearch;
        private TextBox txtTitle, txtUsername, txtPassword, txtNotes;
        private Button btnAdd, btnEdit, btnDelete, btnSave, btnCancel, btnShowPass;
        private Label lblTitle, lblUser, lblPass, lblNotes, lblHeader;

        public MainForm(string masterPassword, LockBoxData data)
        {
            _masterPassword = masterPassword;
            _data = data;
            _storage = new StorageService();
            InitializeComponent();
            RefreshList();
            SetMode(false);
        }

        private void InitializeComponent()
        {
            this.lstEntries = new ListBox();
            this.txtSearch = new TextBox();
            this.txtTitle = new TextBox();
            this.txtUsername = new TextBox();
            this.txtPassword = new TextBox();
            this.txtNotes = new TextBox();
            this.btnAdd = new Button();
            this.btnEdit = new Button();
            this.btnDelete = new Button();
            this.btnSave = new Button();
            this.btnCancel = new Button();
            this.btnShowPass = new Button();
            this.lblTitle = new Label();
            this.lblUser = new Label();
            this.lblPass = new Label();
            this.lblNotes = new Label();
            this.lblHeader = new Label();

            this.SuspendLayout();

            // Header
            this.lblHeader.BackColor = Color.FromArgb(44, 62, 80);
            this.lblHeader.Dock = DockStyle.Top;
            this.lblHeader.Font = new Font("Segoe UI Semibold", 14F);
            this.lblHeader.ForeColor = Color.White;
            this.lblHeader.Padding = new Padding(10, 0, 0, 0);
            this.lblHeader.Size = new Size(800, 50);
            this.lblHeader.Text = "LockBox Manager";
            this.lblHeader.TextAlign = ContentAlignment.MiddleLeft;

            // Search
            this.txtSearch.Location = new Point(12, 65);
            this.txtSearch.Size = new Size(250, 25);
            this.txtSearch.TextChanged += (s, e) => RefreshList(txtSearch.Text);

            // List
            this.lstEntries.Location = new Point(12, 100);
            this.lstEntries.Size = new Size(250, 380);
            this.lstEntries.BorderStyle = BorderStyle.FixedSingle;
            this.lstEntries.SelectedIndexChanged += lstEntries_SelectedIndexChanged;

            // Details labels & inputs
            int detailX = 280;
            SetupLabel(lblTitle, "Judul / Akun", detailX, 65);
            SetupTextBox(txtTitle, detailX, 85, 480);

            SetupLabel(lblUser, "Nama Pengguna", detailX, 125);
            SetupTextBox(txtUsername, detailX, 145, 480);

            SetupLabel(lblPass, "Kata Sandi", detailX, 185);
            SetupTextBox(txtPassword, detailX, 205, 400);
            txtPassword.PasswordChar = '●';

            this.btnShowPass.Location = new Point(detailX + 410, 205);
            this.btnShowPass.Size = new Size(70, 25);
            this.btnShowPass.Text = "Lihat";
            this.btnShowPass.Click += (s, e) => txtPassword.PasswordChar = txtPassword.PasswordChar == '●' ? '\0' : '●';

            SetupLabel(lblNotes, "Catatan", detailX, 245);
            this.txtNotes.Location = new Point(detailX, 265);
            this.txtNotes.Size = new Size(480, 150);
            this.txtNotes.Multiline = true;
            this.txtNotes.ScrollBars = ScrollBars.Vertical;

            // Buttons
            SetupButton(btnAdd, "Tambah", 280, 435, Color.FromArgb(46, 204, 113));
            SetupButton(btnEdit, "Ubah", 390, 435, Color.FromArgb(241, 196, 15));
            SetupButton(btnDelete, "Hapus", 500, 435, Color.FromArgb(231, 76, 60));
            SetupButton(btnSave, "Simpan", 610, 435, Color.FromArgb(52, 152, 219));
            SetupButton(btnCancel, "Batal", 720, 435, Color.FromArgb(149, 165, 166));

            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
            btnSave.Click += btnSave_Click;
            btnCancel.Click += btnCancel_Click;

            // MainForm
            this.ClientSize = new Size(800, 500);
            this.Controls.AddRange(new Control[] { 
                lblHeader, txtSearch, lstEntries, lblTitle, txtTitle, lblUser, txtUsername, 
                lblPass, txtPassword, btnShowPass, lblNotes, txtNotes, 
                btnAdd, btnEdit, btnDelete, btnSave, btnCancel 
            });
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "LockBox Manager - Pengelola Kata Sandi";

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private void SetupLabel(Label lbl, string text, int x, int y) {
            lbl.Text = text;
            lbl.Location = new Point(x, y);
            lbl.AutoSize = true;
            lbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void SetupTextBox(TextBox txt, int x, int y, int w) {
            txt.Location = new Point(x, y);
            txt.Size = new Size(w, 25);
        }

        private void SetupButton(Button btn, string text, int x, int y, Color color) {
            btn.Text = text;
            btn.Location = new Point(x, y);
            btn.Size = new Size(70, 35);
            btn.BackColor = color;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
        }

        private void RefreshList(string filter = "")
        {
            lstEntries.Items.Clear();
            var items = _data.Entries.OrderBy(e => e.Title);
            if (!string.IsNullOrEmpty(filter))
            {
                items = items.Where(e => e.Title.ToLower().Contains(filter.ToLower())).OrderBy(e => e.Title);
            }
            foreach (var entry in items) lstEntries.Items.Add(entry);
        }

        private void SetMode(bool editing)
        {
            _isEditing = editing;
            txtTitle.ReadOnly = txtUsername.ReadOnly = txtPassword.ReadOnly = txtNotes.ReadOnly = !editing;
            btnAdd.Enabled = btnEdit.Enabled = btnDelete.Enabled = lstEntries.Enabled = txtSearch.Enabled = !editing;
            btnSave.Visible = btnCancel.Visible = editing;
            if (!editing) txtPassword.PasswordChar = '●';
        }

        private void ClearFields()
        {
            txtTitle.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtNotes.Clear();
        }

        private void lstEntries_SelectedIndexChanged(object sender, EventArgs e)
        {
            _currentEntry = lstEntries.SelectedItem as LockBoxEntry;
            if (_currentEntry != null)
            {
                txtTitle.Text = _currentEntry.Title;
                txtUsername.Text = _currentEntry.Username;
                txtPassword.Text = _currentEntry.Password;
                txtNotes.Text = _currentEntry.Notes;
            }
            else
            {
                ClearFields();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            _currentEntry = null;
            ClearFields();
            SetMode(true);
            txtTitle.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_currentEntry == null) return;
            SetMode(true);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_currentEntry == null) return;
            var res = MessageBox.Show($"Hapus '{_currentEntry.Title}'?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                _data.Entries.Remove(_currentEntry);
                _storage.SaveData(_data, _masterPassword);
                RefreshList();
                ClearFields();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Judul wajib diisi!", "Peringatan", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_currentEntry == null)
            {
                _currentEntry = new LockBoxEntry();
                _data.Entries.Add(_currentEntry);
            }

            _currentEntry.Title = txtTitle.Text;
            _currentEntry.Username = txtUsername.Text;
            _currentEntry.Password = txtPassword.Text;
            _currentEntry.Notes = txtNotes.Text;

            _storage.SaveData(_data, _masterPassword);
            SetMode(false);
            RefreshList();
            lstEntries.SelectedItem = _currentEntry;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            SetMode(false);
            lstEntries_SelectedIndexChanged(null, null);
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PrisonManagementSystem
{
    public partial class Form1 : Form
    {
        // نص الاتصال بقاعدة البيانات
        internal const string ConnectionString =
    @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\Database1.mdf;Integrated Security=True";

        public Form1()
        {
            InitializeComponent();

            cmbCrimeReason.Items.Clear();
            cmbCrimeReason.Items.AddRange(new string[]
            {
                "سرقة",
                "احتيال",
                "تزوير",
                "قتل",
                "اعتداء"
            });

            cmbCrimeReason.SelectedIndex = -1;

            dtpBirthDate.Format = DateTimePickerFormat.Custom;
            dtpBirthDate.CustomFormat = "dd/MM/yyyy";
            dtpBirthDate.Value = DateTime.Today.AddYears(-20);

            dtpEntryDate.Format = DateTimePickerFormat.Custom;
            dtpEntryDate.CustomFormat = "dd/MM/yyyy";

            numDuration.Minimum = 1;
            numDuration.Maximum = 50;

            dgvPrisoners.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvPrisoners.MultiSelect = false;
            dgvPrisoners.ReadOnly = true;
            dgvPrisoners.AllowUserToAddRows = false;

            // أعمدة إضافية مخفية: رقم النزيل في القاعدة وتاريخ الميلاد
            dgvPrisoners.Columns.Add("colId", "Id");
            dgvPrisoners.Columns["colId"].Visible = false;

            dgvPrisoners.Columns.Add("colBirthDate", "تاريخ الميلاد");
            dgvPrisoners.Columns["colBirthDate"].Visible = false;

            // عرض تاريخ الدخول بصيغة يوم/شهر/سنة
            dgvPrisoners.Columns["colEntryDate"].DefaultCellStyle.Format = "dd/MM/yyyy";

            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
            btnSearch.Click += btnSearch_Click;

            dgvPrisoners.CellClick += dgvPrisoners_CellClick;

            txtSearch.KeyDown += txtSearch_KeyDown;

            CreateMenuItems();

            LoadPrisoners();
            UpdateStatistics();
        }

        // إنشاء عناصر القوائم
        private void CreateMenuItems()
        {
            ToolStripMenuItem exitItem =
                new ToolStripMenuItem("خروج");

            exitItem.Click += (s, e) =>
            {
                Application.Exit();
            };

            menuFile.DropDownItems.Add(exitItem);

            ToolStripMenuItem reportItem =
                new ToolStripMenuItem("عرض الإحصائيات");

            reportItem.Click += (s, e) =>
            {
                UpdateStatistics();

                MessageBox.Show(
                    lblPrisonerCount.Text + "\n" +
                    lblAverageDuration.Text,
                    "تقارير النزلاء",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            };

            menuReports.DropDownItems.Add(reportItem);

            ToolStripMenuItem aboutItem =
                new ToolStripMenuItem("حول البرنامج");

            aboutItem.Click += (s, e) =>
            {
                MessageBox.Show(
                    "نظام تسجيل بيانات النزلاء\n" +
                    "إصدار تجريبي",
                    "مساعدة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            };

            menuHelp.DropDownItems.Add(aboutItem);
        }

        // تحميل النزلاء من قاعدة البيانات (مع بحث اختياري)
        private void LoadPrisoners(string search = null)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand())
                {
                    cmd.Connection = conn;

                    string sql =
                        "SELECT Id, Name, NationalID, CrimeReason, EntryDate, Duration, BirthDate " +
                        "FROM Prisoners ";

                    if (!string.IsNullOrWhiteSpace(search))
                    {
                        sql += "WHERE Name LIKE @s OR NationalID LIKE @s OR CrimeReason LIKE @s ";
                        cmd.Parameters.AddWithValue("@s", "%" + search + "%");
                    }

                    sql += "ORDER BY Id";
                    cmd.CommandText = sql;

                    conn.Open();

                    dgvPrisoners.Rows.Clear();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // ترتيب القيم = ترتيب الأعمدة في الجدول
                            dgvPrisoners.Rows.Add(
                                reader.GetString(1),     // colName
                                reader.GetString(2),     // colNationalID
                                reader.GetString(3),     // colCrimeReason
                                reader.GetDateTime(4),   // colEntryDate
                                reader.GetInt32(5),      // colDuration
                                reader.GetInt32(0),      // colId (مخفي)
                                reader.GetDateTime(6)    // colBirthDate (مخفي)
                            );
                        }
                    }
                }

                dgvPrisoners.ClearSelection();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("خطأ في الاتصال بقاعدة البيانات:\n" + ex.Message);
            }
        }

        // التحقق من البيانات
        private bool ValidateData()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("من فضلك أدخلي اسم النزيل");
                txtName.Focus();
                return false;
            }

            if (txtNationalID.Text.Trim().Length != 14)
            {
                MessageBox.Show("الرقم القومي يجب أن يتكون من 14 رقمًا");
                txtNationalID.Focus();
                return false;
            }

            foreach (char c in txtNationalID.Text.Trim())
            {
                if (!char.IsDigit(c))
                {
                    MessageBox.Show("الرقم القومي يجب أن يحتوي على أرقام فقط");
                    txtNationalID.Focus();
                    return false;
                }
            }

            if (cmbCrimeReason.SelectedIndex == -1)
            {
                MessageBox.Show("من فضلك اختاري سبب الحبس");
                cmbCrimeReason.Focus();
                return false;
            }

            if (dtpBirthDate.Value.Date >= DateTime.Today)
            {
                MessageBox.Show("تاريخ الميلاد غير صحيح");
                return false;
            }

            if (dtpEntryDate.Value.Date > DateTime.Today)
            {
                MessageBox.Show("تاريخ الدخول لا يمكن أن يكون في المستقبل");
                return false;
            }

            if (dtpBirthDate.Value.Date >= dtpEntryDate.Value.Date)
            {
                MessageBox.Show("تاريخ الدخول يجب أن يكون بعد تاريخ الميلاد");
                return false;
            }

            return true;
        }

        // التأكد من عدم تكرار الرقم القومي (من قاعدة البيانات)
        private bool IsNationalIDExists(string nationalID, int excludedId = -1)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(
                "SELECT COUNT(*) FROM Prisoners WHERE NationalID = @NationalID AND Id <> @Id",
                conn))
            {
                cmd.Parameters.AddWithValue("@NationalID", nationalID);
                cmd.Parameters.AddWithValue("@Id", excludedId);

                conn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        // إضافة نزيل
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateData())
                return;

            try
            {
                if (IsNationalIDExists(txtNationalID.Text.Trim()))
                {
                    MessageBox.Show("هذا الرقم القومي مسجل بالفعل");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Prisoners (Name, NationalID, BirthDate, EntryDate, CrimeReason, Duration) " +
                    "VALUES (@Name, @NationalID, @BirthDate, @EntryDate, @CrimeReason, @Duration)",
                    conn))
                {
                    cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@NationalID", txtNationalID.Text.Trim());
                    cmd.Parameters.Add("@BirthDate", SqlDbType.Date).Value = dtpBirthDate.Value.Date;
                    cmd.Parameters.Add("@EntryDate", SqlDbType.Date).Value = dtpEntryDate.Value.Date;
                    cmd.Parameters.AddWithValue("@CrimeReason", cmbCrimeReason.Text);
                    cmd.Parameters.AddWithValue("@Duration", (int)numDuration.Value);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show(
                    "تمت إضافة النزيل بنجاح",
                    "إضافة",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                txtSearch.Clear();
                ClearFields();
                LoadPrisoners();
                UpdateStatistics();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("حدث خطأ أثناء الإضافة:\n" + ex.Message);
            }
        }

        // تعديل بيانات نزيل
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvPrisoners.SelectedRows.Count == 0)
            {
                MessageBox.Show("اختاري النزيل المراد تعديله من الجدول");
                return;
            }

            if (!ValidateData())
                return;

            int id = Convert.ToInt32(
                dgvPrisoners.SelectedRows[0].Cells["colId"].Value);

            try
            {
                if (IsNationalIDExists(txtNationalID.Text.Trim(), id))
                {
                    MessageBox.Show("الرقم القومي مسجل لنزيل آخر");
                    return;
                }

                using (SqlConnection conn = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE Prisoners SET Name = @Name, NationalID = @NationalID, " +
                    "BirthDate = @BirthDate, EntryDate = @EntryDate, " +
                    "CrimeReason = @CrimeReason, Duration = @Duration " +
                    "WHERE Id = @Id",
                    conn))
                {
                    cmd.Parameters.AddWithValue("@Name", txtName.Text.Trim());
                    cmd.Parameters.AddWithValue("@NationalID", txtNationalID.Text.Trim());
                    cmd.Parameters.Add("@BirthDate", SqlDbType.Date).Value = dtpBirthDate.Value.Date;
                    cmd.Parameters.Add("@EntryDate", SqlDbType.Date).Value = dtpEntryDate.Value.Date;
                    cmd.Parameters.AddWithValue("@CrimeReason", cmbCrimeReason.Text);
                    cmd.Parameters.AddWithValue("@Duration", (int)numDuration.Value);
                    cmd.Parameters.AddWithValue("@Id", id);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("تم تعديل بيانات النزيل بنجاح");

                txtSearch.Clear();
                ClearFields();
                LoadPrisoners();
                UpdateStatistics();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("حدث خطأ أثناء التعديل:\n" + ex.Message);
            }
        }

        // حذف نزيل
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPrisoners.SelectedRows.Count == 0)
            {
                MessageBox.Show("اختاري النزيل المراد حذفه");
                return;
            }

            DialogResult result = MessageBox.Show(
                "هل أنت متأكدة من حذف بيانات هذا النزيل؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            int id = Convert.ToInt32(
                dgvPrisoners.SelectedRows[0].Cells["colId"].Value);

            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Prisoners WHERE Id = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", id);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("تم حذف النزيل بنجاح");

                txtSearch.Clear();
                ClearFields();
                LoadPrisoners();
                UpdateStatistics();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("حدث خطأ أثناء الحذف:\n" + ex.Message);
            }
        }

        // تحديد نزيل من الجدول
        private void dgvPrisoners_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvPrisoners.Rows[e.RowIndex];

            txtName.Text =
                row.Cells["colName"].Value.ToString();

            txtNationalID.Text =
                row.Cells["colNationalID"].Value.ToString();

            cmbCrimeReason.Text =
                row.Cells["colCrimeReason"].Value.ToString();

            dtpEntryDate.Value =
                (DateTime)row.Cells["colEntryDate"].Value;

            dtpBirthDate.Value =
                (DateTime)row.Cells["colBirthDate"].Value;

            numDuration.Value =
                Convert.ToDecimal(row.Cells["colDuration"].Value);
        }

        // البحث (يتم في قاعدة البيانات)
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();

            LoadPrisoners(searchText);

            if (searchText != "" && dgvPrisoners.Rows.Count == 0)
            {
                MessageBox.Show("لم يتم العثور على نتائج");
            }
        }

        // البحث عند الضغط على Enter
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnSearch.PerformClick();
                e.SuppressKeyPress = true;
            }
        }

        // مسح الحقول
        private void ClearFields()
        {
            txtName.Clear();
            txtNationalID.Clear();

            cmbCrimeReason.SelectedIndex = -1;

            dtpBirthDate.Value = DateTime.Today.AddYears(-20);
            dtpEntryDate.Value = DateTime.Today;

            numDuration.Value = 1;

            dgvPrisoners.ClearSelection();

            txtName.Focus();
        }

        // تحديث الإحصائيات (من قاعدة البيانات)
        private void UpdateStatistics()
        {
            int count = 0;
            double average = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*), ISNULL(AVG(CAST(Duration AS FLOAT)), 0) FROM Prisoners",
                    conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            count = reader.GetInt32(0);
                            average = reader.GetDouble(1);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("تعذر تحديث الإحصائيات:\n" + ex.Message);
            }

            lblPrisonerCount.Text =
                "عدد النزلاء: " + count;

            lblAverageDuration.Text =
                "متوسط مدة الحكم: " + average.ToString("0.0") + " سنة";
        }

        // الأحداث الموجودة بالفعل في Designer (لازم تفضل موجودة)
        private void lblMinistry_Click(object sender, EventArgs e)
        {
        }

        private void lblName_Click(object sender, EventArgs e)
        {
        }

        private void lblCrimeReason_Click(object sender, EventArgs e)
        {
        }

        private void dgvPrisoners_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void statusStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
        }
    }
}
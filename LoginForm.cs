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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (txtUsername.Text.Trim() == "" || txtPassword.Text == "")
            {
                MessageBox.Show("من فضلك أدخلي اسم المستخدم وكلمة المرور");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(Form1.ConnectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Users " +
                    "WHERE Username = @u AND PasswordHash = HASHBYTES('SHA2_256', @p)",
                    conn))
                {
                    cmd.Parameters.AddWithValue("@u", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@p", txtPassword.Text);

                    conn.Open();

                    if ((int)cmd.ExecuteScalar() > 0)
                    {
                        DialogResult = DialogResult.OK;
                    }
                    else
                    {
                        MessageBox.Show("اسم المستخدم أو كلمة المرور غير صحيحة");
                        txtPassword.Clear();
                        txtPassword.Focus();
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("خطأ في الاتصال بقاعدة البيانات:\n" + ex.Message);
            }
        }
    }
}

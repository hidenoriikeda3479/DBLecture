using DBLecture.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DBLecture
{
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }


        private void UserControl1_Load(object sender, EventArgs e)
        {
            // DBの住所を入力
            DatabaseHelper dbHelper = new DatabaseHelper(@"Data Source=C241;Initial Catalog=DbSqlTraining;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");

            // 接続を開始
            var connection = dbHelper.OpenConnection();

            // SQLを入力
            string sql = "SELECT * FROM Users;";

            // SQLを実行
            DataTable employeeData = dbHelper.ExecuteQuery(connection, sql);

            // 取得結果を画面に表示
            dataGridView2.DataSource = employeeData;
        }

        private void button6_Click(object sender, EventArgs e)
        {
            // DBの住所を入力
            DatabaseHelper dbHelper = new DatabaseHelper(@"Data Source=C241;Initial Catalog=DbSqlTraining;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");

            // 接続を開始
            var connection = dbHelper.OpenConnection();

            // SQLを入力
            string sql = "SELECT * FROM Users WHERE 1 = 1";
            if (textBox3.Text != "")
            {
                sql += " AND UserName =" + "'" + textBox3.Text + "'";
                // string.Format(" AND UserName = '{0}'", textBox3.Text);
            }

            if (textBox4.Text != "")
            {
                sql += " AND Email =" + "'" + textBox4.Text + "'";
            }

            // SQLを実行
            DataTable employeeData = dbHelper.ExecuteQuery(connection, sql);

            // 取得結果を画面に表示
            dataGridView2.DataSource = employeeData;
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Form7 F7 = new Form7();
            F7.ShowDialog();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Form8 F8 = new Form8(1);
            F8.ShowDialog();
        }

        private void dataGridView2_DoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                int value = (int)dataGridView2.Rows[e.RowIndex].Cells["UserId"].Value;
                Form8 F8 = new Form8(value);
                F8.ShowDialog();
            }
        }
    }
}

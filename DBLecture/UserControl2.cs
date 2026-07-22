using DBLecture.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DBLecture
{
    public partial class UserControl2 : UserControl
    {
        public UserControl2()
        {
            InitializeComponent();
        }

        private void UserControl2_Load(object sender, EventArgs e)
        {
            // DBの住所を入力
            DatabaseHelper dbHelper = new DatabaseHelper(@"Data Source=C241;Initial Catalog=DbSqlTraining;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");

            // 接続を開始
            var connection = dbHelper.OpenConnection();

            // SQLを入力
            string sql = "SELECT * FROM Products;";

            // SQLを実行
            DataTable employeeData = dbHelper.ExecuteQuery(connection, sql);

            // 取得結果を画面に表示
            dataGridView1.DataSource = employeeData;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // DBの住所を入力
            DatabaseHelper dbHelper = new DatabaseHelper(@"Data Source=C241;Initial Catalog=DbSqlTraining;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");

            // 接続を開始
            var connection = dbHelper.OpenConnection();

            // SQLを入力
            string sql = "SELECT * FROM Products WHERE 1 = 1";
            if (textBox1.Text != "")
            {
                sql += " AND ProductName =" + "'" + textBox1.Text + "'";
                // string.Format(" AND ProductName = '{0}'", textBox1.Text);
            }

            if (textBox2.Text != "")
            {
                sql += " AND Price =" + "'" + textBox2.Text + "'";
            }

            // SQLを実行
            DataTable employeeData = dbHelper.ExecuteQuery(connection, sql);

            // 取得結果を画面に表示
            dataGridView1.DataSource = employeeData;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 F2 = new Form2();
            F2.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form3 F3 = new Form3(1);
            F3.ShowDialog();
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {
                int value = (int)dataGridView1.Rows[e.RowIndex].Cells["ProductId"].Value;
                Form3 F3 = new Form3(value);
                F3.ShowDialog();
            }
        }
    }
}

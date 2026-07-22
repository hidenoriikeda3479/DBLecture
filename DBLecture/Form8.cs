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
    public partial class Form8 : Form
    {
        private readonly int _userId;
        public Form8(int userId)
        {
            InitializeComponent();
            _userId = userId;
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            // DBの住所を入力
            DatabaseHelper dbHelper = new DatabaseHelper(@"Data Source=C241;Initial Catalog=DbSqlTraining;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");

            // 接続を開始
            var connection = dbHelper.OpenConnection();

            // SQLを入力
            string sql = "SELECT * FROM Users WHERE UserId =";
            sql += _userId.ToString();

            // SQLを実行
            DataTable employeeData = dbHelper.ExecuteQuery(connection, sql);

            // 取得結果を画面に表示
            string email = (string)employeeData.Rows[0]["Email"];
            string name = (string)employeeData.Rows[0]["UserName"];
            bool isActive = (bool)employeeData.Rows[0]["isActive"];
            textBox1.Text = name;
            textBox2.Text = email;
            checkBox1.Checked = isActive;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // DBの住所を入力
            DatabaseHelper dbHelper = new DatabaseHelper(@"Data Source=C241;Initial Catalog=DbSqlTraining;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");

            // 接続を開始
            var connection = dbHelper.OpenConnection();
            string sql;
            if (string.IsNullOrEmpty(textBox1.Text) || string.IsNullOrEmpty(textBox2.Text))
            {
                MessageBox.Show("未入力の項目があります");
                return;
            }
            else
            {
                // SQL文を入力
                sql = $"UPDATE Users SET UserName = '{textBox1.Text}', Email = '{textBox2.Text}', IsActive = ";
                // チェックボックスの状態を確認して、SQL文に追加
                if (checkBox1.Checked)
                {
                    sql += "1";
                }
                else
                {
                    sql += "0";
                }
                sql += $" WHERE UserId = {_userId}";
            }
            _ = dbHelper.ExecuteNonQuery(connection, sql);
            MessageBox.Show("登録完了");
        }
    }
}

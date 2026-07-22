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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            if (textBox2.Text != textBox3.Text || string.IsNullOrEmpty(textBox2.Text) || string.IsNullOrEmpty(textBox3.Text))
            {
                // パスワードが一致しないときと未入力があるときの処理
                MessageBox.Show("パスワードが一致しません");
                return;
            }

            // DBの住所を入力
            DatabaseHelper dbHelper = new DatabaseHelper(@"Data Source=C241;Initial Catalog=DbSqlTraining;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");

            // 接続を開始
            var connection = dbHelper.OpenConnection();

            // SQL文を入力
            string sql = $"INSERT INTO Employees (Email, Password) VALUES ('{textBox1.Text}','{textBox2.Text}')";

            // SQL文を実行
            int employeeData = dbHelper.ExecuteNonQuery(connection, sql);

            // 登録完了通知
            MessageBox.Show("登録完了");
            this.Hide();

            // ログイン画面を表示
            Form4 F4 = new Form4();
            F4.ShowDialog();
        }
    }
}

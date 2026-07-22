using DBLecture.Common;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace DBLecture
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // DBの住所を入力
            DatabaseHelper dbHelper = new DatabaseHelper(@"Data Source=C241;Initial Catalog=DbSqlTraining;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");

            // 接続を開始
            var connection = dbHelper.OpenConnection();

            // SQL文を作成
            string sql = $"SELECT COUNT(*) FROM Employees WHERE 1 = 1 AND Email = '{textBox1.Text}' AND Password = '{textBox2.Text}'";

            // SQLを実行
            Microsoft.Data.SqlClient.SqlCommand command = new Microsoft.Data.SqlClient.SqlCommand(sql, connection);

            // 結果を取得
            int count = (int)command.ExecuteScalar();

            //ログイン管理
            if (count == 0)
            {
                MessageBox.Show("メールアドレスかパスワードが間違っています");
                return;
            }
            else
            {
                MessageBox.Show("ログインできました");
                this.Hide();
                Form1 F1 = new Form1();
                F1.ShowDialog();
                this.Show();
            }
        }
    }
}

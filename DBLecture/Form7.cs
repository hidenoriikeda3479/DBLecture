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
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // DBの住所を入力
            DatabaseHelper dbHelper = new DatabaseHelper(@"Data Source=C241;Initial Catalog=DbSqlTraining;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");

            // 接続を開始
            var connection = dbHelper.OpenConnection();


            // 商品名と価格を取得
            string name = textBox1.Text;
            string email = textBox2.Text;
            string sql;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email))
            {
                MessageBox.Show("未入力の項目があります");
                return;
            }
            else
            {
                // SQL文を入力
                sql = $"INSERT INTO Users (UserName, Email, RegisteredAt, IsActive) VALUES ('{name}','{email}',CAST(GETDATE() AS DATE),";
                // チェックボックスの状態を確認して、SQL文に追加
                if (checkBox1.Checked)
                {
                    sql += "1)";
                }
                else
                {
                    sql += "0)";
                }
            }

            _ = dbHelper.ExecuteNonQuery(connection, sql);

            // 登録完了通知
            MessageBox.Show("登録完了");
        }
    }
}

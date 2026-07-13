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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // DBの住所を入力
            DatabaseHelper dbHelper = new DatabaseHelper(@"Data Source=C241;Initial Catalog=DbSqlTraining;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");

            // 接続を開始
            var connection = dbHelper.OpenConnection();

            // SQLを入力

            string name = textBox1.Text;
            string price = textBox2.Text;

            string sql = $"INSERT INTO Products (ProductName, Price,IsActive) VALUES ('{name}',{price},";
            if (checkBox1.Checked)
            {
                sql += "1)"; 
            }
            else
            {
                sql += "0)";
            }
            // SQLを実行
            int employeeData = dbHelper.ExecuteNonQuery(connection, sql);

            MessageBox.Show("登録完了");

        }
    }
}

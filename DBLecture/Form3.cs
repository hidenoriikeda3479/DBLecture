using DBLecture.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Xml.Linq;

namespace DBLecture
{
    public partial class Form3 : Form
    {
        private readonly int _productId;
        public Form3(int productId)
        {
            InitializeComponent();
            _productId = productId;
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            // DBの住所を入力
            DatabaseHelper dbHelper = new DatabaseHelper(@"Data Source=C241;Initial Catalog=DbSqlTraining;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");

            // 接続を開始
            var connection = dbHelper.OpenConnection();

            // SQLを入力
            string sql = "SELECT * FROM Products WHERE ProductId =";
            sql += _productId.ToString();

            // SQLを実行
            DataTable employeeData = dbHelper.ExecuteQuery(connection, sql);

            // 取得結果を画面に表示
            decimal prise = (decimal)employeeData.Rows[0]["Price"];
            string name = (string)employeeData.Rows[0]["ProductName"];
            bool isActive = (bool)employeeData.Rows[0]["isActive"];
            textBox1.Text = name;
            textBox2.Text = prise.ToString();
            checkBox1.Checked = isActive;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // DBの住所を入力
            DatabaseHelper dbHelper = new DatabaseHelper(@"Data Source=C241;Initial Catalog=DbSqlTraining;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");

            // 接続を開始
            var connection = dbHelper.OpenConnection();
            string sql;
            if (string.IsNullOrEmpty(textBox1.Text) || !decimal.TryParse(textBox2.Text, out decimal _))
            {
                MessageBox.Show("未入力の項目があります");
                return;
            }
            else
            {
                // SQL文を入力
                sql = $"UPDATE Products SET ProductName = '{textBox1.Text}', Price = {textBox2.Text}, IsActive = ";
                // チェックボックスの状態を確認して、SQL文に追加
                if (checkBox1.Checked)
                {
                    sql += "1";
                }
                else
                {
                    sql += "0";
                }
                sql += $" WHERE ProductId = {_productId}";
            }
            int employeeData = dbHelper.ExecuteNonQuery(connection, sql);
            MessageBox.Show("登録完了");
        }
    }
}

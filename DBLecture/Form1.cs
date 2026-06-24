using DBLecture.Common;
using System.Data;

namespace DBLecture
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// フォームロード
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Form1_Load(object sender, EventArgs e)
        {
            // DBの住所を入力
            DatabaseHelper dbHelper = new DatabaseHelper(@"Data Source=DESKTOP-E7RDM0S\MSSQLSERVER1;Initial Catalog=DbSqlTraining;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");

            // 接続を開始
            var connection = dbHelper.OpenConnection();

            // SQLを入力
            string sql = "SELECT * FROM Users;";

            // SQLを実行
            DataTable employeeData = dbHelper.ExecuteQuery(connection, sql);

            // 取得結果を画面に表示
            dataGridView1.DataSource = employeeData;
        }
    }
}

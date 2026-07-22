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
            ShowPage(new UserControl2());
        }



        

        // 右側パネルの中身を入れ替える関数
        private void ShowPage(Control page)
        {
            // 1. 今右側パネルに表示されている古い画面をクリアする
            panel2.Controls.Clear();

            // 2. 新しい画面のサイズを右側パネルにぴったり合わせる
            page.Dock = DockStyle.Fill;

            // 3. 右側パネルに新しい画面を追加する
            panel2.Controls.Add(page);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            ShowPage(new UserControl2());
        }

        private void button4_Click(object sender, EventArgs e)
        {
            ShowPage(new UserControl1());
        }
    }
}

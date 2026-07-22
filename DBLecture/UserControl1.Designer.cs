namespace DBLecture
{
    partial class UserControl1
    {
        /// <summary> 
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region コンポーネント デザイナーで生成されたコード

        /// <summary> 
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を 
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            label4 = new Label();
            label3 = new Label();
            button8 = new Button();
            button7 = new Button();
            button6 = new Button();
            dataGridView2 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Yu Gothic UI Semibold", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 128);
            label1.Location = new Point(67, 31);
            label1.Name = "label1";
            label1.Size = new Size(170, 50);
            label1.TabIndex = 27;
            label1.Text = "顧客情報";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(774, 38);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(239, 39);
            textBox4.TabIndex = 26;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(354, 42);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(242, 39);
            textBox3.TabIndex = 25;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(615, 45);
            label4.Name = "label4";
            label4.Size = new Size(137, 32);
            label4.TabIndex = 24;
            label4.Text = "メールアドレス";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(268, 49);
            label3.Name = "label3";
            label3.Size = new Size(62, 32);
            label3.TabIndex = 23;
            label3.Text = "名前";
            // 
            // button8
            // 
            button8.Location = new Point(1383, 27);
            button8.Name = "button8";
            button8.Size = new Size(150, 46);
            button8.TabIndex = 22;
            button8.Text = "更新";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // button7
            // 
            button7.Location = new Point(1208, 30);
            button7.Name = "button7";
            button7.Size = new Size(150, 46);
            button7.TabIndex = 21;
            button7.Text = "追加";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button6
            // 
            button6.Location = new Point(1034, 31);
            button6.Name = "button6";
            button6.Size = new Size(150, 46);
            button6.TabIndex = 20;
            button6.Text = "検索";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // dataGridView2
            // 
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Location = new Point(11, 98);
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 82;
            dataGridView2.Size = new Size(1555, 592);
            dataGridView2.TabIndex = 19;
            dataGridView2.CellDoubleClick += dataGridView2_DoubleClick;
            // 
            // UserControl1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label1);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(dataGridView2);
            Name = "UserControl1";
            Size = new Size(1577, 716);
            Load += UserControl1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox4;
        private TextBox textBox3;
        private Label label4;
        private Label label3;
        private Button button8;
        private Button button7;
        private Button button6;
        private DataGridView dataGridView2;
    }
}

namespace DBLecture
{
    partial class Form6
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            textBox2 = new TextBox();
            label3 = new Label();
            button1 = new Button();
            textBox1 = new TextBox();
            label2 = new Label();
            label1 = new Label();
            label4 = new Label();
            textBox3 = new TextBox();
            SuspendLayout();
            // 
            // textBox2
            // 
            textBox2.Location = new Point(324, 225);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(531, 39);
            textBox2.TabIndex = 11;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(108, 232);
            label3.Name = "label3";
            label3.Size = new Size(101, 32);
            label3.TabIndex = 10;
            label3.Text = "パスワード";
            // 
            // button1
            // 
            button1.Location = new Point(435, 383);
            button1.Name = "button1";
            button1.Size = new Size(150, 46);
            button1.TabIndex = 9;
            button1.Text = "登録";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(324, 159);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(531, 39);
            textBox1.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(93, 159);
            label2.Name = "label2";
            label2.Size = new Size(137, 32);
            label2.TabIndex = 7;
            label2.Text = "メールアドレス";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(446, 65);
            label1.Name = "label1";
            label1.Size = new Size(110, 32);
            label1.TabIndex = 6;
            label1.Text = "新規登録";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(81, 301);
            label4.Name = "label4";
            label4.Size = new Size(149, 32);
            label4.TabIndex = 12;
            label4.Text = "パスワード確認";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(324, 301);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(531, 39);
            textBox3.TabIndex = 13;
            // 
            // Form6
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(979, 450);
            Controls.Add(textBox3);
            Controls.Add(label4);
            Controls.Add(textBox2);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form6";
            Text = "Form6";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox2;
        private Label label3;
        private Button button1;
        private TextBox textBox1;
        private Label label2;
        private Label label1;
        private Label label4;
        private TextBox textBox3;
    }
}
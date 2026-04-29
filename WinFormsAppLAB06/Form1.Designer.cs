namespace WinFormsAppLAB06
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            tbX1 = new TextBox();
            tbX2 = new TextBox();
            tbY = new TextBox();
            tbMin = new TextBox();
            btnCalculate = new Button();
            btnClear = new Button();
            btnExit = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Location = new Point(30, 38);
            label1.Name = "label1";
            label1.Size = new Size(75, 23);
            label1.TabIndex = 7;
            label1.Text = "Змінна X1:";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.Location = new Point(0, 0);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 0;
            // 
            // tbX1
            // 
            tbX1.Location = new Point(189, 38);
            tbX1.Name = "tbX1";
            tbX1.Size = new Size(149, 23);
            tbX1.TabIndex = 6;
            tbX1.TextChanged += tbX1_TextChanged;
            // 
            // tbX2
            // 
            tbX2.Location = new Point(189, 67);
            tbX2.Name = "tbX2";
            tbX2.Size = new Size(149, 23);
            tbX2.TabIndex = 5;
            // 
            // tbY
            // 
            tbY.Location = new Point(189, 131);
            tbY.Name = "tbY";
            tbY.ReadOnly = true;
            tbY.Size = new Size(149, 23);
            tbY.TabIndex = 4;
            // 
            // tbMin
            // 
            tbMin.Location = new Point(189, 160);
            tbMin.Name = "tbMin";
            tbMin.ReadOnly = true;
            tbMin.Size = new Size(149, 23);
            tbMin.TabIndex = 3;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(30, 200);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(94, 23);
            btnCalculate.TabIndex = 2;
            btnCalculate.Text = "Обчислити";
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(130, 200);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 23);
            btnClear.TabIndex = 1;
            btnClear.Text = "Очистити";
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(230, 200);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(94, 23);
            btnExit.TabIndex = 0;
            btnExit.Text = "Вихід";
            btnExit.Click += btnExit_Click;
            // 
            // label3
            // 
            label3.Location = new Point(30, 67);
            label3.Name = "label3";
            label3.Size = new Size(75, 23);
            label3.TabIndex = 8;
            label3.Text = "Змінна X2:";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            label3.Click += label3_Click;
            // 
            // label4
            // 
            label4.Location = new Point(30, 131);
            label4.Name = "label4";
            label4.Size = new Size(152, 23);
            label4.TabIndex = 9;
            label4.Text = "Функція f(x1,x2)=x1*x2:";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.Location = new Point(30, 160);
            label5.Name = "label5";
            label5.Size = new Size(129, 23);
            label5.TabIndex = 10;
            label5.Text = "Менше з двох чисел:";
            // 
            // label6
            // 
            label6.Location = new Point(130, 100);
            label6.Name = "label6";
            label6.Size = new Size(103, 23);
            label6.TabIndex = 11;
            label6.Text = "Рішення даних";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            label6.Click += label6_Click;
            // 
            // label7
            // 
            label7.Location = new Point(130, 9);
            label7.Name = "label7";
            label7.Size = new Size(103, 23);
            label7.TabIndex = 11;
            label7.Text = "Введення даних";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            label7.Click += label6_Click;
            // 
            // Form1
            // 
            ClientSize = new Size(350, 260);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(btnExit);
            Controls.Add(btnClear);
            Controls.Add(btnCalculate);
            Controls.Add(tbMin);
            Controls.Add(tbY);
            Controls.Add(tbX2);
            Controls.Add(tbX1);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Лабораторна робота №6";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbX1;
        private System.Windows.Forms.TextBox tbX2;
        private System.Windows.Forms.TextBox tbY;
        private System.Windows.Forms.TextBox tbMin;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExit;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
    }
}
namespace MathQuiz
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
            components = new System.ComponentModel.Container();
            timeLabel = new Label();
            labelTimeLeft = new Label();
            plusLeftLabel = new Label();
            label2 = new Label();
            plusRightLabel = new Label();
            label4 = new Label();
            sum = new NumericUpDown();
            label1 = new Label();
            minusRightLabel = new Label();
            label5 = new Label();
            minusLeftLabel = new Label();
            difference = new NumericUpDown();
            product = new NumericUpDown();
            quotient = new NumericUpDown();
            label3 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            dividedRightLabel = new Label();
            timesRightLabel = new Label();
            timesLeftLabel = new Label();
            dividedLeftLabel = new Label();
            startButton = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            ((System.ComponentModel.ISupportInitialize)sum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)difference).BeginInit();
            ((System.ComponentModel.ISupportInitialize)product).BeginInit();
            ((System.ComponentModel.ISupportInitialize)quotient).BeginInit();
            SuspendLayout();
            // 
            // timeLabel
            // 
            timeLabel.BackColor = Color.SeaShell;
            timeLabel.BorderStyle = BorderStyle.FixedSingle;
            timeLabel.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            timeLabel.Location = new Point(287, 21);
            timeLabel.Name = "timeLabel";
            timeLabel.Size = new Size(185, 29);
            timeLabel.TabIndex = 0;
            timeLabel.TextAlign = ContentAlignment.MiddleCenter;
            timeLabel.Click += timeLabel_Click;
            // 
            // labelTimeLeft
            // 
            labelTimeLeft.AutoSize = true;
            labelTimeLeft.BackColor = Color.PeachPuff;
            labelTimeLeft.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            labelTimeLeft.Location = new Point(158, 21);
            labelTimeLeft.Name = "labelTimeLeft";
            labelTimeLeft.Size = new Size(123, 29);
            labelTimeLeft.TabIndex = 0;
            labelTimeLeft.Text = "Time Left";
            // 
            // plusLeftLabel
            // 
            plusLeftLabel.BackColor = Color.SeaShell;
            plusLeftLabel.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            plusLeftLabel.Location = new Point(50, 75);
            plusLeftLabel.Name = "plusLeftLabel";
            plusLeftLabel.Size = new Size(60, 50);
            plusLeftLabel.TabIndex = 1;
            plusLeftLabel.Text = "?";
            plusLeftLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.BackColor = Color.SeaShell;
            label2.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            label2.Location = new Point(116, 75);
            label2.Name = "label2";
            label2.Size = new Size(60, 50);
            label2.TabIndex = 2;
            label2.Text = "+";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // plusRightLabel
            // 
            plusRightLabel.BackColor = Color.SeaShell;
            plusRightLabel.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            plusRightLabel.Location = new Point(182, 75);
            plusRightLabel.Name = "plusRightLabel";
            plusRightLabel.Size = new Size(60, 50);
            plusRightLabel.TabIndex = 3;
            plusRightLabel.Text = "?";
            plusRightLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.BackColor = Color.SeaShell;
            label4.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            label4.Location = new Point(248, 75);
            label4.Name = "label4";
            label4.Size = new Size(60, 50);
            label4.TabIndex = 4;
            label4.Text = "=";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // sum
            // 
            sum.BackColor = Color.SeaShell;
            sum.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            sum.Location = new Point(314, 81);
            sum.Name = "sum";
            sum.Size = new Size(100, 35);
            sum.TabIndex = 1;
            sum.ValueChanged += sum_ValueChanged;
            // 
            // label1
            // 
            label1.BackColor = Color.SeaShell;
            label1.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            label1.Location = new Point(248, 125);
            label1.Name = "label1";
            label1.Size = new Size(60, 50);
            label1.TabIndex = 8;
            label1.Text = "=";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // minusRightLabel
            // 
            minusRightLabel.BackColor = Color.SeaShell;
            minusRightLabel.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            minusRightLabel.Location = new Point(182, 125);
            minusRightLabel.Name = "minusRightLabel";
            minusRightLabel.Size = new Size(60, 50);
            minusRightLabel.TabIndex = 7;
            minusRightLabel.Text = "?";
            minusRightLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.BackColor = Color.SeaShell;
            label5.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            label5.Location = new Point(116, 125);
            label5.Name = "label5";
            label5.Size = new Size(60, 50);
            label5.TabIndex = 6;
            label5.Text = "-";
            label5.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // minusLeftLabel
            // 
            minusLeftLabel.BackColor = Color.SeaShell;
            minusLeftLabel.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            minusLeftLabel.Location = new Point(50, 125);
            minusLeftLabel.Name = "minusLeftLabel";
            minusLeftLabel.Size = new Size(60, 50);
            minusLeftLabel.TabIndex = 5;
            minusLeftLabel.Text = "?";
            minusLeftLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // difference
            // 
            difference.BackColor = Color.SeaShell;
            difference.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            difference.Location = new Point(314, 131);
            difference.Name = "difference";
            difference.Size = new Size(100, 35);
            difference.TabIndex = 2;
            difference.ValueChanged += difference_ValueChanged;
            // 
            // product
            // 
            product.BackColor = Color.SeaShell;
            product.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            product.Location = new Point(314, 181);
            product.Name = "product";
            product.Size = new Size(100, 35);
            product.TabIndex = 3;
            product.ValueChanged += product_ValueChanged;
            // 
            // quotient
            // 
            quotient.BackColor = Color.SeaShell;
            quotient.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            quotient.Location = new Point(314, 231);
            quotient.Name = "quotient";
            quotient.Size = new Size(100, 35);
            quotient.TabIndex = 4;
            quotient.ValueChanged += quotient_ValueChanged;
            // 
            // label3
            // 
            label3.BackColor = Color.SeaShell;
            label3.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            label3.Location = new Point(248, 175);
            label3.Name = "label3";
            label3.Size = new Size(60, 50);
            label3.TabIndex = 12;
            label3.Text = "=";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.BackColor = Color.SeaShell;
            label6.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            label6.Location = new Point(248, 225);
            label6.Name = "label6";
            label6.Size = new Size(60, 50);
            label6.TabIndex = 16;
            label6.Text = "=";
            label6.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.BackColor = Color.SeaShell;
            label7.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            label7.Location = new Point(116, 175);
            label7.Name = "label7";
            label7.Size = new Size(60, 50);
            label7.TabIndex = 10;
            label7.Text = "×";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            label8.BackColor = Color.SeaShell;
            label8.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            label8.Location = new Point(116, 225);
            label8.Name = "label8";
            label8.Size = new Size(60, 50);
            label8.TabIndex = 14;
            label8.Text = "÷";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dividedRightLabel
            // 
            dividedRightLabel.BackColor = Color.SeaShell;
            dividedRightLabel.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            dividedRightLabel.Location = new Point(182, 225);
            dividedRightLabel.Name = "dividedRightLabel";
            dividedRightLabel.Size = new Size(60, 50);
            dividedRightLabel.TabIndex = 15;
            dividedRightLabel.Text = "?";
            dividedRightLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timesRightLabel
            // 
            timesRightLabel.BackColor = Color.SeaShell;
            timesRightLabel.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            timesRightLabel.Location = new Point(182, 175);
            timesRightLabel.Name = "timesRightLabel";
            timesRightLabel.Size = new Size(60, 50);
            timesRightLabel.TabIndex = 11;
            timesRightLabel.Text = "?";
            timesRightLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // timesLeftLabel
            // 
            timesLeftLabel.BackColor = Color.SeaShell;
            timesLeftLabel.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            timesLeftLabel.Location = new Point(50, 175);
            timesLeftLabel.Name = "timesLeftLabel";
            timesLeftLabel.Size = new Size(60, 50);
            timesLeftLabel.TabIndex = 9;
            timesLeftLabel.Text = "?";
            timesLeftLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dividedLeftLabel
            // 
            dividedLeftLabel.BackColor = Color.SeaShell;
            dividedLeftLabel.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            dividedLeftLabel.Location = new Point(50, 225);
            dividedLeftLabel.Name = "dividedLeftLabel";
            dividedLeftLabel.Size = new Size(60, 50);
            dividedLeftLabel.TabIndex = 13;
            dividedLeftLabel.Text = "?";
            dividedLeftLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // startButton
            // 
            startButton.AutoSize = true;
            startButton.BackColor = Color.PeachPuff;
            startButton.Font = new Font("Microsoft Sans Serif", 18F, FontStyle.Bold);
            startButton.Location = new Point(148, 300);
            startButton.Name = "startButton";
            startButton.Size = new Size(200, 45);
            startButton.TabIndex = 0;
            startButton.Text = "Start the Quiz";
            startButton.UseVisualStyleBackColor = false;
            startButton.Click += startButton_Click;
            // 
            // timer1
            // 
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(484, 361);
            Controls.Add(labelTimeLeft);
            Controls.Add(timeLabel);
            Controls.Add(plusLeftLabel);
            Controls.Add(label2);
            Controls.Add(plusRightLabel);
            Controls.Add(label4);
            Controls.Add(sum);
            Controls.Add(minusLeftLabel);
            Controls.Add(label5);
            Controls.Add(minusRightLabel);
            Controls.Add(label1);
            Controls.Add(difference);
            Controls.Add(timesLeftLabel);
            Controls.Add(label7);
            Controls.Add(timesRightLabel);
            Controls.Add(label3);
            Controls.Add(product);
            Controls.Add(dividedLeftLabel);
            Controls.Add(label8);
            Controls.Add(dividedRightLabel);
            Controls.Add(label6);
            Controls.Add(quotient);
            Controls.Add(startButton);
            FormBorderStyle = FormBorderStyle.Fixed3D;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Math Quiz";
            ((System.ComponentModel.ISupportInitialize)sum).EndInit();
            ((System.ComponentModel.ISupportInitialize)difference).EndInit();
            ((System.ComponentModel.ISupportInitialize)product).EndInit();
            ((System.ComponentModel.ISupportInitialize)quotient).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label timeLabel;
        private Label labelTimeLeft;
        private Label plusLeftLabel;
        private Label label2;
        private Label plusRightLabel;
        private Label label4;
        private NumericUpDown sum;
        private Label label1;
        private Label minusRightLabel;
        private Label label5;
        private Label minusLeftLabel;
        private NumericUpDown difference;
        private NumericUpDown product;
        private NumericUpDown quotient;
        private Label label3;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label dividedRightLabel;
        private Label timesRightLabel;
        private Label timesLeftLabel;
        private Label dividedLeftLabel;
        private Button startButton;
        private System.Windows.Forms.Timer timer1;
    }
}
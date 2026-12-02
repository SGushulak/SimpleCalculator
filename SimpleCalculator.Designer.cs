namespace SimpleCalculator
{
    partial class SimpleCalculator
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            calcBox = new TextBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            clearBtn = new Button();
            equalsBtn = new Button();
            addBtn = new Button();
            subtractBtn = new Button();
            multiBtn = new Button();
            divideBtn = new Button();
            SuspendLayout();
            // 
            // calcBox
            // 
            calcBox.Location = new Point(63, 49);
            calcBox.Name = "calcBox";
            calcBox.ReadOnly = true;
            calcBox.Size = new Size(251, 27);
            calcBox.TabIndex = 0;
            calcBox.Text = "0";
            calcBox.TextAlign = HorizontalAlignment.Right;
            // 
            // button1
            // 
            button1.Location = new Point(68, 82);
            button1.Name = "button1";
            button1.Size = new Size(57, 51);
            button1.TabIndex = 1;
            button1.Text = "1";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(131, 82);
            button2.Name = "button2";
            button2.Size = new Size(57, 51);
            button2.TabIndex = 2;
            button2.Text = "2";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(194, 82);
            button3.Name = "button3";
            button3.Size = new Size(57, 51);
            button3.TabIndex = 3;
            button3.Text = "3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(68, 139);
            button4.Name = "button4";
            button4.Size = new Size(57, 51);
            button4.TabIndex = 4;
            button4.Text = "4";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(131, 139);
            button5.Name = "button5";
            button5.Size = new Size(57, 51);
            button5.TabIndex = 5;
            button5.Text = "5";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Location = new Point(194, 139);
            button6.Name = "button6";
            button6.Size = new Size(57, 51);
            button6.TabIndex = 6;
            button6.Text = "6";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.Location = new Point(68, 196);
            button7.Name = "button7";
            button7.Size = new Size(57, 51);
            button7.TabIndex = 7;
            button7.Text = "7";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button8
            // 
            button8.Location = new Point(131, 196);
            button8.Name = "button8";
            button8.Size = new Size(57, 51);
            button8.TabIndex = 8;
            button8.Text = "8";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // button9
            // 
            button9.Location = new Point(194, 196);
            button9.Name = "button9";
            button9.Size = new Size(57, 51);
            button9.TabIndex = 9;
            button9.Text = "9";
            button9.UseVisualStyleBackColor = true;
            button9.Click += button9_Click;
            // 
            // button10
            // 
            button10.Location = new Point(131, 253);
            button10.Name = "button10";
            button10.Size = new Size(57, 51);
            button10.TabIndex = 10;
            button10.Text = "0";
            button10.UseVisualStyleBackColor = true;
            button10.Click += button10_Click;
            // 
            // clearBtn
            // 
            clearBtn.Location = new Point(68, 253);
            clearBtn.Name = "clearBtn";
            clearBtn.Size = new Size(57, 51);
            clearBtn.TabIndex = 11;
            clearBtn.Text = "C";
            clearBtn.UseVisualStyleBackColor = true;
            clearBtn.Click += clearBtn_Click;
            // 
            // equalsBtn
            // 
            equalsBtn.Location = new Point(194, 253);
            equalsBtn.Name = "equalsBtn";
            equalsBtn.Size = new Size(57, 51);
            equalsBtn.TabIndex = 12;
            equalsBtn.Text = "=";
            equalsBtn.UseVisualStyleBackColor = true;
            equalsBtn.Click += equalsBtn_Click;
            // 
            // addBtn
            // 
            addBtn.Location = new Point(257, 82);
            addBtn.Name = "addBtn";
            addBtn.Size = new Size(57, 51);
            addBtn.TabIndex = 13;
            addBtn.Text = "+";
            addBtn.UseVisualStyleBackColor = true;
            addBtn.Click += addBtn_Click;
            // 
            // subtractBtn
            // 
            subtractBtn.Location = new Point(257, 139);
            subtractBtn.Name = "subtractBtn";
            subtractBtn.Size = new Size(57, 51);
            subtractBtn.TabIndex = 14;
            subtractBtn.Text = "-";
            subtractBtn.UseVisualStyleBackColor = true;
            subtractBtn.Click += subtractBtn_Click;
            // 
            // multiBtn
            // 
            multiBtn.Location = new Point(257, 196);
            multiBtn.Name = "multiBtn";
            multiBtn.Size = new Size(57, 51);
            multiBtn.TabIndex = 15;
            multiBtn.Text = "x";
            multiBtn.UseVisualStyleBackColor = true;
            multiBtn.Click += multiBtn_Click;
            // 
            // divideBtn
            // 
            divideBtn.Location = new Point(257, 253);
            divideBtn.Name = "divideBtn";
            divideBtn.Size = new Size(57, 51);
            divideBtn.TabIndex = 16;
            divideBtn.Text = "÷";
            divideBtn.UseVisualStyleBackColor = true;
            divideBtn.Click += divideBtn_Click;
            // 
            // SimpleCalculator
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(373, 389);
            Controls.Add(divideBtn);
            Controls.Add(multiBtn);
            Controls.Add(subtractBtn);
            Controls.Add(addBtn);
            Controls.Add(equalsBtn);
            Controls.Add(clearBtn);
            Controls.Add(button10);
            Controls.Add(button9);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(calcBox);
            Name = "SimpleCalculator";
            Text = "Sky's Simple Calculator";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox calcBox;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button clearBtn;
        private Button equalsBtn;
        private Button addBtn;
        private Button subtractBtn;
        private Button multiBtn;
        private Button divideBtn;
    }
}

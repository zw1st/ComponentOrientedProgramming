namespace TestingOnPlace
{
    partial class Lab1Form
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
            selectComponent1 = new ComponentOrientedProgramming.SelectComponent();
            button1 = new Button();
            button2 = new Button();
            inputComponent1 = new ComponentOrientedProgramming.VisualComponents.InputComponent();
            button3 = new Button();
            button4 = new Button();
            label1 = new Label();
            listOutput1 = new ComponentOrientedProgramming.VisualComponents.ListOutput();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            label2 = new Label();
            SuspendLayout();
            // 
            // selectComponent1
            // 
            selectComponent1.Location = new Point(12, 12);
            selectComponent1.Name = "selectComponent1";
            selectComponent1.SelectedValue = "";
            selectComponent1.Size = new Size(212, 171);
            selectComponent1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Location = new Point(230, 12);
            button1.Name = "button1";
            button1.Size = new Size(153, 29);
            button1.TabIndex = 1;
            button1.Text = "Добавить данные";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(230, 47);
            button2.Name = "button2";
            button2.Size = new Size(153, 29);
            button2.TabIndex = 2;
            button2.Text = "Очистить";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // inputComponent1
            // 
            inputComponent1.BackColor = SystemColors.ActiveCaption;
            inputComponent1.Location = new Point(494, 12);
            inputComponent1.Name = "inputComponent1";
            inputComponent1.SelectedValue = null;
            inputComponent1.Size = new Size(258, 89);
            inputComponent1.TabIndex = 3;
            // 
            // button3
            // 
            button3.Location = new Point(494, 107);
            button3.Name = "button3";
            button3.Size = new Size(156, 29);
            button3.TabIndex = 4;
            button3.Text = "Установить null";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(494, 142);
            button4.Name = "button4";
            button4.Size = new Size(156, 29);
            button4.TabIndex = 5;
            button4.Text = "Получить значение";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(656, 146);
            label1.Name = "label1";
            label1.Size = new Size(0, 20);
            label1.TabIndex = 6;
            // 
            // listOutput1
            // 
            listOutput1.Location = new Point(12, 224);
            listOutput1.Name = "listOutput1";
            listOutput1.Size = new Size(390, 198);
            listOutput1.TabIndex = 7;
            // 
            // button5
            // 
            button5.Location = new Point(424, 285);
            button5.Name = "button5";
            button5.Size = new Size(162, 29);
            button5.TabIndex = 8;
            button5.Text = "Добавить данные";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Location = new Point(425, 322);
            button6.Name = "button6";
            button6.Size = new Size(161, 29);
            button6.TabIndex = 9;
            button6.Text = "Конфигурировать";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.Location = new Point(424, 357);
            button7.Name = "button7";
            button7.Size = new Size(161, 29);
            button7.TabIndex = 10;
            button7.Text = "Очистить";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button8
            // 
            button8.Location = new Point(425, 393);
            button8.Name = "button8";
            button8.Size = new Size(160, 29);
            button8.TabIndex = 11;
            button8.Text = "Получить значение";
            button8.UseVisualStyleBackColor = true;
            button8.Click += button8_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(600, 397);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 12;
            label2.Text = "label2";
            // 
            // Lab1Form
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1203, 521);
            Controls.Add(label2);
            Controls.Add(button8);
            Controls.Add(button7);
            Controls.Add(button6);
            Controls.Add(button5);
            Controls.Add(listOutput1);
            Controls.Add(label1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(inputComponent1);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(selectComponent1);
            Name = "Lab1Form";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComponentOrientedProgramming.SelectComponent selectComponent1;
        private Button button1;
        private Button button2;
        private ComponentOrientedProgramming.VisualComponents.InputComponent inputComponent1;
        private Button button3;
        private Button button4;
        private Label label1;
        private ComponentOrientedProgramming.VisualComponents.ListOutput listOutput1;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Label label2;
    }
}

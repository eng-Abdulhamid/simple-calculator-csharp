namespace MyFirst
{
    partial class Form1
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
            this.Number0 = new System.Windows.Forms.Button();
            this.AdditionOperator = new System.Windows.Forms.Button();
            this.Number3 = new System.Windows.Forms.Button();
            this.Number2 = new System.Windows.Forms.Button();
            this.Number1 = new System.Windows.Forms.Button();
            this.MultiplcationOperator = new System.Windows.Forms.Button();
            this.Number9 = new System.Windows.Forms.Button();
            this.Number8 = new System.Windows.Forms.Button();
            this.Number7 = new System.Windows.Forms.Button();
            this.SubtractOperator = new System.Windows.Forms.Button();
            this.Number6 = new System.Windows.Forms.Button();
            this.Number5 = new System.Windows.Forms.Button();
            this.Number4 = new System.Windows.Forms.Button();
            this.DeleteButton = new System.Windows.Forms.Button();
            this.DeleteAllButton = new System.Windows.Forms.Button();
            this.MoudulsOperator = new System.Windows.Forms.Button();
            this.DivisionOperator = new System.Windows.Forms.Button();
            this.SumationBox = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // Number0
            // 
            this.Number0.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.Number0.Location = new System.Drawing.Point(115, 472);
            this.Number0.Name = "Number0";
            this.Number0.Size = new System.Drawing.Size(99, 75);
            this.Number0.TabIndex = 4;
            this.Number0.Text = "0";
            this.Number0.UseVisualStyleBackColor = false;
            this.Number0.Click += new System.EventHandler(this.Number0);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Location = new System.Drawing.Point(220, 472);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(99, 75);
            this.button3.TabIndex = 5;
            this.button3.Text = ".";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.SystemColors.InactiveCaptionText;
            this.button4.Location = new System.Drawing.Point(325, 472);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(99, 75);
            this.button4.TabIndex = 6;
            this.button4.Text = "=";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // AdditionOperator
            // 
            this.AdditionOperator.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.AdditionOperator.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.AdditionOperator.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AdditionOperator.Location = new System.Drawing.Point(325, 391);
            this.AdditionOperator.Name = "AdditionOperator";
            this.AdditionOperator.Size = new System.Drawing.Size(99, 75);
            this.AdditionOperator.TabIndex = 10;
            this.AdditionOperator.Text = "+";
            this.AdditionOperator.UseVisualStyleBackColor = false;
            this.AdditionOperator.Click += new System.EventHandler(this.button5_Click);
            // 
            // Number3
            // 
            this.Number3.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.Number3.Location = new System.Drawing.Point(220, 391);
            this.Number3.Name = "Number3";
            this.Number3.Size = new System.Drawing.Size(99, 75);
            this.Number3.TabIndex = 9;
            this.Number3.Text = "3";
            this.Number3.UseVisualStyleBackColor = false;
            this.Number3.Click += new System.EventHandler(this.button6_Click);
            // 
            // Number2
            // 
            this.Number2.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.Number2.Location = new System.Drawing.Point(115, 391);
            this.Number2.Name = "Number2";
            this.Number2.Size = new System.Drawing.Size(99, 75);
            this.Number2.TabIndex = 8;
            this.Number2.Text = "2";
            this.Number2.UseVisualStyleBackColor = false;
            this.Number2.Click += new System.EventHandler(this.button7_Click);
            // 
            // Number1
            // 
            this.Number1.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.Number1.Location = new System.Drawing.Point(10, 391);
            this.Number1.Name = "Number1";
            this.Number1.Size = new System.Drawing.Size(99, 75);
            this.Number1.TabIndex = 7;
            this.Number1.Text = "1";
            this.Number1.UseVisualStyleBackColor = false;
            this.Number1.Click += new System.EventHandler(this.button8_Click);
            // 
            // MultiplcationOperator
            // 
            this.MultiplcationOperator.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.MultiplcationOperator.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MultiplcationOperator.Location = new System.Drawing.Point(325, 227);
            this.MultiplcationOperator.Name = "MultiplcationOperator";
            this.MultiplcationOperator.Size = new System.Drawing.Size(99, 75);
            this.MultiplcationOperator.TabIndex = 18;
            this.MultiplcationOperator.Text = "×";
            this.MultiplcationOperator.UseVisualStyleBackColor = false;
            this.MultiplcationOperator.Click += new System.EventHandler(this.button9_Click);
            // 
            // Number9
            // 
            this.Number9.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.Number9.Location = new System.Drawing.Point(220, 227);
            this.Number9.Name = "Number9";
            this.Number9.Size = new System.Drawing.Size(99, 75);
            this.Number9.TabIndex = 17;
            this.Number9.Text = "9";
            this.Number9.UseVisualStyleBackColor = false;
            this.Number9.Click += new System.EventHandler(this.button10_Click);
            // 
            // Number8
            // 
            this.Number8.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.Number8.Location = new System.Drawing.Point(115, 227);
            this.Number8.Name = "Number8";
            this.Number8.Size = new System.Drawing.Size(99, 75);
            this.Number8.TabIndex = 16;
            this.Number8.Text = "8";
            this.Number8.UseVisualStyleBackColor = false;
            this.Number8.Click += new System.EventHandler(this.button11_Click);
            // 
            // Number7
            // 
            this.Number7.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.Number7.Location = new System.Drawing.Point(10, 227);
            this.Number7.Name = "Number7";
            this.Number7.Size = new System.Drawing.Size(99, 75);
            this.Number7.TabIndex = 15;
            this.Number7.Text = "7";
            this.Number7.UseVisualStyleBackColor = false;
            this.Number7.Click += new System.EventHandler(this.button12_Click);
            // 
            // SubtractOperator
            // 
            this.SubtractOperator.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.SubtractOperator.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SubtractOperator.Location = new System.Drawing.Point(325, 308);
            this.SubtractOperator.Name = "SubtractOperator";
            this.SubtractOperator.Size = new System.Drawing.Size(99, 75);
            this.SubtractOperator.TabIndex = 14;
            this.SubtractOperator.Text = "-";
            this.SubtractOperator.UseVisualStyleBackColor = false;
            this.SubtractOperator.Click += new System.EventHandler(this.button13_Click);
            // 
            // Number6
            // 
            this.Number6.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.Number6.Location = new System.Drawing.Point(220, 308);
            this.Number6.Name = "Number6";
            this.Number6.Size = new System.Drawing.Size(99, 75);
            this.Number6.TabIndex = 13;
            this.Number6.Text = "6";
            this.Number6.UseVisualStyleBackColor = false;
            this.Number6.Click += new System.EventHandler(this.button14_Click);
            // 
            // Number5
            // 
            this.Number5.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.Number5.Location = new System.Drawing.Point(115, 308);
            this.Number5.Name = "Number5";
            this.Number5.Size = new System.Drawing.Size(99, 75);
            this.Number5.TabIndex = 12;
            this.Number5.Text = "5";
            this.Number5.UseVisualStyleBackColor = false;
            this.Number5.Click += new System.EventHandler(this.button15_Click);
            // 
            // Number4
            // 
            this.Number4.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.Number4.Location = new System.Drawing.Point(10, 308);
            this.Number4.Name = "Number4";
            this.Number4.Size = new System.Drawing.Size(99, 75);
            this.Number4.TabIndex = 11;
            this.Number4.Text = "4";
            this.Number4.UseVisualStyleBackColor = false;
            this.Number4.Click += new System.EventHandler(this.button16_Click);
            // 
            // DeleteButton
            // 
            this.DeleteButton.BackColor = System.Drawing.SystemColors.GradientInactiveCaption;
            this.DeleteButton.Location = new System.Drawing.Point(115, 146);
            this.DeleteButton.Name = "DeleteButton";
            this.DeleteButton.Size = new System.Drawing.Size(99, 75);
            this.DeleteButton.TabIndex = 26;
            this.DeleteButton.Text = "Delete";
            this.DeleteButton.UseVisualStyleBackColor = false;
            this.DeleteButton.Click += new System.EventHandler(this.button17_Click);
            // 
            // DeleteAllButton
            // 
            this.DeleteAllButton.BackColor = System.Drawing.Color.RosyBrown;
            this.DeleteAllButton.Location = new System.Drawing.Point(10, 146);
            this.DeleteAllButton.Name = "DeleteAllButton";
            this.DeleteAllButton.Size = new System.Drawing.Size(99, 75);
            this.DeleteAllButton.TabIndex = 25;
            this.DeleteAllButton.Text = "Delete all";
            this.DeleteAllButton.UseVisualStyleBackColor = false;
            // 
            // MoudulsOperator
            // 
            this.MoudulsOperator.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.MoudulsOperator.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MoudulsOperator.Location = new System.Drawing.Point(220, 146);
            this.MoudulsOperator.Name = "MoudulsOperator";
            this.MoudulsOperator.Size = new System.Drawing.Size(99, 75);
            this.MoudulsOperator.TabIndex = 23;
            this.MoudulsOperator.Text = "%";
            this.MoudulsOperator.UseVisualStyleBackColor = false;
            this.MoudulsOperator.Click += new System.EventHandler(this.button20_Click);
            // 
            // DivisionOperator
            // 
            this.DivisionOperator.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.DivisionOperator.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DivisionOperator.Location = new System.Drawing.Point(325, 146);
            this.DivisionOperator.Name = "DivisionOperator";
            this.DivisionOperator.Size = new System.Drawing.Size(99, 75);
            this.DivisionOperator.TabIndex = 22;
            this.DivisionOperator.Text = "÷";
            this.DivisionOperator.UseVisualStyleBackColor = false;
            this.DivisionOperator.Click += new System.EventHandler(this.button21_Click);
            // 
            // SumationBox
            // 
            this.SumationBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SumationBox.Location = new System.Drawing.Point(10, 73);
            this.SumationBox.Name = "SumationBox";
            this.SumationBox.Size = new System.Drawing.Size(414, 57);
            this.SumationBox.TabIndex = 30;
            this.SumationBox.Text = "999";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(436, 567);
            this.Controls.Add(this.SumationBox);
            this.Controls.Add(this.DeleteButton);
            this.Controls.Add(this.DeleteAllButton);
            this.Controls.Add(this.MoudulsOperator);
            this.Controls.Add(this.DivisionOperator);
            this.Controls.Add(this.MultiplcationOperator);
            this.Controls.Add(this.Number9);
            this.Controls.Add(this.Number8);
            this.Controls.Add(this.Number7);
            this.Controls.Add(this.SubtractOperator);
            this.Controls.Add(this.Number6);
            this.Controls.Add(this.Number5);
            this.Controls.Add(this.Number4);
            this.Controls.Add(this.AdditionOperator);
            this.Controls.Add(this.Number3);
            this.Controls.Add(this.Number2);
            this.Controls.Add(this.Number1);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.Number0);
            this.Name = "Form1";
            this.Text = "My First Desctop app";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button Number0;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button AdditionOperator;
        private System.Windows.Forms.Button Number3;
        private System.Windows.Forms.Button Number2;
        private System.Windows.Forms.Button Number1;
        private System.Windows.Forms.Button MultiplcationOperator;
        private System.Windows.Forms.Button Number9;
        private System.Windows.Forms.Button Number8;
        private System.Windows.Forms.Button Number7;
        private System.Windows.Forms.Button SubtractOperator;
        private System.Windows.Forms.Button Number6;
        private System.Windows.Forms.Button Number5;
        private System.Windows.Forms.Button Number4;
        private System.Windows.Forms.Button DeleteButton;
        private System.Windows.Forms.Button DeleteAllButton;
        private System.Windows.Forms.Button MoudulsOperator;
        private System.Windows.Forms.Button DivisionOperator;
        private System.Windows.Forms.RichTextBox SumationBox;
    }
}


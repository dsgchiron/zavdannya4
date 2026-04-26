namespace WinFormsApp2
{
    partial class Form1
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
            CountryBox = new TextBox();
            BronzeBox = new TextBox();
            SilverBox = new TextBox();
            GoldBox = new TextBox();
            AthletesBox = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            ResultBox = new TextBox();
            AddButton = new Button();
            SuspendLayout();
            // 
            // CountryBox
            // 
            CountryBox.Location = new Point(40, 83);
            CountryBox.Name = "CountryBox";
            CountryBox.Size = new Size(153, 23);
            CountryBox.TabIndex = 0;
            // 
            // BronzeBox
            // 
            BronzeBox.Location = new Point(40, 199);
            BronzeBox.Name = "BronzeBox";
            BronzeBox.Size = new Size(153, 23);
            BronzeBox.TabIndex = 1;
            // 
            // SilverBox
            // 
            SilverBox.Location = new Point(40, 170);
            SilverBox.Name = "SilverBox";
            SilverBox.Size = new Size(153, 23);
            SilverBox.TabIndex = 2;
            // 
            // GoldBox
            // 
            GoldBox.Location = new Point(40, 141);
            GoldBox.Name = "GoldBox";
            GoldBox.Size = new Size(153, 23);
            GoldBox.TabIndex = 3;
            // 
            // AthletesBox
            // 
            AthletesBox.Location = new Point(40, 112);
            AthletesBox.Name = "AthletesBox";
            AthletesBox.Size = new Size(153, 23);
            AthletesBox.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(210, 91);
            label1.Name = "label1";
            label1.Size = new Size(43, 15);
            label1.TabIndex = 5;
            label1.Text = "Країна";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(210, 120);
            label2.Name = "label2";
            label2.Size = new Size(78, 15);
            label2.TabIndex = 6;
            label2.Text = "Спортсменів";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(210, 149);
            label3.Name = "label3";
            label3.Size = new Size(47, 15);
            label3.TabIndex = 7;
            label3.Text = "Золото";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(210, 178);
            label4.Name = "label4";
            label4.Size = new Size(46, 15);
            label4.TabIndex = 8;
            label4.Text = "Срібло";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(210, 207);
            label5.Name = "label5";
            label5.Size = new Size(46, 15);
            label5.TabIndex = 9;
            label5.Text = "Бронза";
            // 
            // ResultBox
            // 
            ResultBox.Location = new Point(334, 57);
            ResultBox.Multiline = true;
            ResultBox.Name = "ResultBox";
            ResultBox.Size = new Size(353, 284);
            ResultBox.TabIndex = 10;
            // 
            // AddButton
            // 
            AddButton.Location = new Point(58, 253);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(117, 39);
            AddButton.TabIndex = 11;
            AddButton.Text = "Додати";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += AddButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(741, 411);
            Controls.Add(AddButton);
            Controls.Add(ResultBox);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(AthletesBox);
            Controls.Add(GoldBox);
            Controls.Add(SilverBox);
            Controls.Add(BronzeBox);
            Controls.Add(CountryBox);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox CountryBox;
        private TextBox BronzeBox;
        private TextBox SilverBox;
        private TextBox GoldBox;
        private TextBox AthletesBox;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox ResultBox;
        private Button AddButton;
    }
}

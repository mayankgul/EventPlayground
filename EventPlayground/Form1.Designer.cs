namespace EventPlayground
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
            labelDisplay = new Label();
            comboColors = new ComboBox();
            btnChangeColor = new Button();
            btnChangeText = new Button();
            SuspendLayout();
            // 
            // labelDisplay
            // 
            labelDisplay.AutoSize = true;
            labelDisplay.Font = new Font("Segoe UI", 20F);
            labelDisplay.Location = new Point(262, 9);
            labelDisplay.Name = "labelDisplay";
            labelDisplay.Size = new Size(292, 37);
            labelDisplay.TabIndex = 0;
            labelDisplay.Text = "Welcome to Events Lab";
            labelDisplay.TextAlign = ContentAlignment.TopCenter;
            labelDisplay.Click += label1_Click;
            // 
            // comboColors
            // 
            comboColors.Font = new Font("Segoe UI", 12F);
            comboColors.FormattingEnabled = true;
            comboColors.Items.AddRange(new object[] { "Red", "Green", "Blue" });
            comboColors.Location = new Point(262, 93);
            comboColors.Name = "comboColors";
            comboColors.Size = new Size(292, 29);
            comboColors.TabIndex = 1;
            comboColors.Text = "Select a Color";
            // 
            // btnChangeColor
            // 
            btnChangeColor.Font = new Font("Segoe UI", 12F);
            btnChangeColor.Location = new Point(262, 128);
            btnChangeColor.Name = "btnChangeColor";
            btnChangeColor.Size = new Size(143, 33);
            btnChangeColor.TabIndex = 2;
            btnChangeColor.Text = "Change Colour";
            btnChangeColor.UseVisualStyleBackColor = true;
            btnChangeColor.Click += btnChangeColor_Click;
            // 
            // btnChangeText
            // 
            btnChangeText.Font = new Font("Segoe UI", 12F);
            btnChangeText.Location = new Point(411, 128);
            btnChangeText.Name = "btnChangeText";
            btnChangeText.Size = new Size(143, 33);
            btnChangeText.TabIndex = 3;
            btnChangeText.Text = "Change Text";
            btnChangeText.UseVisualStyleBackColor = true;
            btnChangeText.Click += btnChangeText_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnChangeText);
            Controls.Add(btnChangeColor);
            Controls.Add(comboColors);
            Controls.Add(labelDisplay);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelDisplay;
        private ComboBox comboColors;
        private Button btnChangeColor;
        private Button btnChangeText;
    }
}

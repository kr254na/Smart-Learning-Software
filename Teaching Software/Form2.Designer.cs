namespace Teaching_Software
{
    partial class Form2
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
            button1 = new Button();
            richTextBox1 = new RichTextBox();
            comboBox1 = new ComboBox();
            pictureBox1 = new PictureBox();
            label1 = new Label();
            button2 = new Button();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            progressBar1 = new ProgressBar();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(438, 97);
            button1.Name = "button1";
            button1.Size = new Size(288, 29);
            button1.TabIndex = 0;
            button1.Text = "Select your File";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(438, 154);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(288, 120);
            richTextBox1.TabIndex = 1;
            richTextBox1.Text = "";
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(438, 425);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(288, 28);
            comboBox1.TabIndex = 2;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(438, 297);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(288, 131);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Perpetua", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(365, 20);
            label1.Name = "label1";
            label1.Size = new Size(238, 39);
            label1.TabIndex = 4;
            label1.Text = "Smart Learning";
            // 
            // button2
            // 
            button2.Location = new Point(438, 466);
            button2.Name = "button2";
            button2.Size = new Size(288, 29);
            button2.TabIndex = 5;
            button2.Text = "Generate the video";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Perpetua", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(308, 97);
            label2.Name = "label2";
            label2.Size = new Size(57, 32);
            label2.TabIndex = 6;
            label2.Text = "File ";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Perpetua", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(168, 154);
            label3.Name = "label3";
            label3.Size = new Size(0, 39);
            label3.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Perpetua", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(308, 151);
            label4.Name = "label4";
            label4.Size = new Size(62, 32);
            label4.TabIndex = 8;
            label4.Text = "Text";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Perpetua", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(308, 297);
            label5.Name = "label5";
            label5.Size = new Size(81, 32);
            label5.TabIndex = 9;
            label5.Text = "Avatar";
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(308, 509);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(418, 29);
            progressBar1.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(443, 101);
            label6.Name = "label6";
            label6.Size = new Size(30, 20);
            label6.TabIndex = 11;
            label6.Text = "📂";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(968, 567);
            Controls.Add(label6);
            Controls.Add(progressBar1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(button2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Controls.Add(comboBox1);
            Controls.Add(richTextBox1);
            Controls.Add(button1);
            Name = "Form2";
            Text = "Smart Learning Software";
            Load += Form2_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private RichTextBox richTextBox1;
        private ComboBox comboBox1;
        private PictureBox pictureBox1;
        private Label label1;
        private Button button2;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private ProgressBar progressBar1;
        private Label label6;
    }
}
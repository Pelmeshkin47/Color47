namespace Color47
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            pictureBox1 = new PictureBox();
            TitlePanel = new Panel();
            button2 = new Button();
            button1 = new Button();
            label1 = new Label();
            Rednum = new NumericUpDown();
            greennum = new NumericUpDown();
            blunum = new NumericUpDown();
            panel1 = new Panel();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            TitlePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)Rednum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)greennum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)blunum).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Transparent;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(44, 26);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // TitlePanel
            // 
            TitlePanel.BackColor = Color.FromArgb(33, 26, 50);
            TitlePanel.Controls.Add(button2);
            TitlePanel.Controls.Add(button1);
            TitlePanel.Controls.Add(label1);
            TitlePanel.Controls.Add(pictureBox1);
            TitlePanel.Location = new Point(-3, -2);
            TitlePanel.Name = "TitlePanel";
            TitlePanel.Size = new Size(447, 33);
            TitlePanel.TabIndex = 1;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(139, 92, 246);
            button2.FlatAppearance.BorderColor = Color.FromArgb(167, 139, 250);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button2.Location = new Point(253, 0);
            button2.Name = "button2";
            button2.Size = new Size(26, 30);
            button2.TabIndex = 4;
            button2.Text = "-";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(139, 92, 246);
            button1.FlatAppearance.BorderColor = Color.FromArgb(167, 139, 250);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Arial", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 204);
            button1.Location = new Point(285, 0);
            button1.Name = "button1";
            button1.Size = new Size(26, 30);
            button1.TabIndex = 3;
            button1.Text = "×";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.ForeColor = SystemColors.Control;
            label1.Location = new Point(41, 3);
            label1.Name = "label1";
            label1.Size = new Size(93, 27);
            label1.TabIndex = 2;
            label1.Text = "Color47";
            // 
            // Rednum
            // 
            Rednum.BackColor = Color.FromArgb(139, 92, 246);
            Rednum.Font = new Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            Rednum.ForeColor = SystemColors.Info;
            Rednum.Location = new Point(12, 69);
            Rednum.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            Rednum.Name = "Rednum";
            Rednum.Size = new Size(147, 25);
            Rednum.TabIndex = 3;
            Rednum.ValueChanged += Rednum_ValueChanged;
            // 
            // greennum
            // 
            greennum.BackColor = Color.FromArgb(139, 92, 246);
            greennum.Font = new Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            greennum.ForeColor = SystemColors.Info;
            greennum.Location = new Point(12, 135);
            greennum.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            greennum.Name = "greennum";
            greennum.Size = new Size(147, 25);
            greennum.TabIndex = 4;
            // 
            // blunum
            // 
            blunum.BackColor = Color.FromArgb(139, 92, 246);
            blunum.Font = new Font("Arial Narrow", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            blunum.ForeColor = SystemColors.Info;
            blunum.Location = new Point(12, 205);
            blunum.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            blunum.Name = "blunum";
            blunum.Size = new Size(147, 25);
            blunum.TabIndex = 5;
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(255, 128, 128);
            panel1.Location = new Point(175, 69);
            panel1.Name = "panel1";
            panel1.Size = new Size(133, 161);
            panel1.TabIndex = 7;
            // 
            // label2
            // 
            label2.Font = new Font("Arial Black", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label2.ForeColor = SystemColors.ButtonFace;
            label2.ImageAlign = ContentAlignment.MiddleLeft;
            label2.Location = new Point(94, 235);
            label2.Name = "label2";
            label2.Size = new Size(224, 38);
            label2.TabIndex = 8;
            label2.Text = "12; 47; 54";
            label2.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Black", 18F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(175, 34);
            label3.Name = "label3";
            label3.Size = new Size(114, 33);
            label3.TabIndex = 0;
            label3.Text = "#ff2c5e";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(12, 46);
            label4.Name = "label4";
            label4.Size = new Size(35, 17);
            label4.TabIndex = 9;
            label4.Text = "RED";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label5.ForeColor = SystemColors.ButtonFace;
            label5.Location = new Point(12, 115);
            label5.Name = "label5";
            label5.Size = new Size(55, 17);
            label5.TabIndex = 10;
            label5.Text = "GREEN";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial Black", 9F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label6.ForeColor = SystemColors.ButtonFace;
            label6.Location = new Point(12, 185);
            label6.Name = "label6";
            label6.Size = new Size(44, 17);
            label6.TabIndex = 11;
            label6.Text = "BLUE";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(13, 11, 20);
            ClientSize = new Size(315, 282);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel1);
            Controls.Add(blunum);
            Controls.Add(greennum);
            Controls.Add(Rednum);
            Controls.Add(TitlePanel);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            TitlePanel.ResumeLayout(false);
            TitlePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)Rednum).EndInit();
            ((System.ComponentModel.ISupportInitialize)greennum).EndInit();
            ((System.ComponentModel.ISupportInitialize)blunum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Panel TitlePanel;
        private Label label1;
        private Button button1;
        private Button button2;
        private NumericUpDown Rednum;
        private NumericUpDown greennum;
        private NumericUpDown blunum;
        private Panel panel1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
    }
}

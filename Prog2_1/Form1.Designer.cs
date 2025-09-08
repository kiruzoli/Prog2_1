namespace Prog2_1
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            button1 = new Button();
            button2 = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            comboBox1 = new ComboBox();
            maskedTextBox1 = new MaskedTextBox();
            trackBar1 = new TrackBar();
            labelAtlag = new Label();
            pictureBox1 = new PictureBox();
            button3 = new Button();
            button4 = new Button();
            dataGridView1 = new DataGridView();
            button5 = new Button();
            menuStrip1 = new MenuStrip();
            fájlToolStripMenuItem = new ToolStripMenuItem();
            betöltésToolStripMenuItem = new ToolStripMenuItem();
            aktuálisRekordTörléseToolStripMenuItem = new ToolStripMenuItem();
            mentToolStripMenuItem = new ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)trackBar1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(57, 60);
            label1.Name = "label1";
            label1.Size = new Size(31, 15);
            label1.TabIndex = 0;
            label1.Text = "Név:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(57, 95);
            label2.Name = "label2";
            label2.Size = new Size(73, 15);
            label2.TabIndex = 1;
            label2.Text = "Neptun kód:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(57, 134);
            label3.Name = "label3";
            label3.Size = new Size(33, 15);
            label3.TabIndex = 2;
            label3.Text = "Szak:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(57, 210);
            label4.Name = "label4";
            label4.Size = new Size(76, 15);
            label4.TabIndex = 3;
            label4.Text = "Telefonszám:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(57, 242);
            label5.Name = "label5";
            label5.Size = new Size(101, 15);
            label5.TabIndex = 4;
            label5.Text = "Tanulmányi átlag:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(57, 301);
            label6.Name = "label6";
            label6.Size = new Size(57, 15);
            label6.TabIndex = 5;
            label6.Text = "Profilkép:";
            // 
            // button1
            // 
            button1.Location = new Point(191, 388);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 6;
            button1.Text = "Hozzáad";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(360, 388);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 7;
            button2.Text = "Ment";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(191, 55);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(244, 23);
            textBox1.TabIndex = 8;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(188, 90);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(151, 23);
            textBox2.TabIndex = 9;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Anyagmérnök", "Gazdaságinformatikus", "Gazdász", "Gépész", "Mérnökinformatikus" });
            comboBox1.Location = new Point(188, 131);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 10;
            // 
            // maskedTextBox1
            // 
            maskedTextBox1.Location = new Point(174, 205);
            maskedTextBox1.Mask = "(99) 000-0000";
            maskedTextBox1.Name = "maskedTextBox1";
            maskedTextBox1.Size = new Size(279, 23);
            maskedTextBox1.TabIndex = 11;
            // 
            // trackBar1
            // 
            trackBar1.Location = new Point(180, 240);
            trackBar1.Name = "trackBar1";
            trackBar1.Size = new Size(104, 45);
            trackBar1.TabIndex = 12;
            trackBar1.Scroll += trackBar1_Scroll;
            // 
            // labelAtlag
            // 
            labelAtlag.AutoSize = true;
            labelAtlag.Location = new Point(321, 246);
            labelAtlag.Name = "labelAtlag";
            labelAtlag.Size = new Size(13, 15);
            labelAtlag.TabIndex = 13;
            labelAtlag.Text = "5";
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(186, 298);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(110, 75);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 14;
            pictureBox1.TabStop = false;
            // 
            // button3
            // 
            button3.Location = new Point(357, 315);
            button3.Name = "button3";
            button3.Size = new Size(96, 23);
            button3.TabIndex = 15;
            button3.Text = "Képfeltöltés";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(192, 429);
            button4.Name = "button4";
            button4.Size = new Size(75, 23);
            button4.TabIndex = 16;
            button4.Text = "Betöltés";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToOrderColumns = true;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(614, 61);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(552, 370);
            dataGridView1.TabIndex = 17;
            // 
            // button5
            // 
            button5.Location = new Point(359, 430);
            button5.Name = "button5";
            button5.Size = new Size(152, 22);
            button5.TabIndex = 18;
            button5.Text = "Az aktuális rekord törlése";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fájlToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1244, 24);
            menuStrip1.TabIndex = 19;
            menuStrip1.Text = "menuStrip1";
            // 
            // fájlToolStripMenuItem
            // 
            fájlToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { betöltésToolStripMenuItem, aktuálisRekordTörléseToolStripMenuItem, mentToolStripMenuItem });
            fájlToolStripMenuItem.Name = "fájlToolStripMenuItem";
            fájlToolStripMenuItem.Size = new Size(37, 20);
            fájlToolStripMenuItem.Text = "&Fájl";
            // 
            // betöltésToolStripMenuItem
            // 
            betöltésToolStripMenuItem.Name = "betöltésToolStripMenuItem";
            betöltésToolStripMenuItem.Size = new Size(194, 22);
            betöltésToolStripMenuItem.Text = "&Betöltés";
            betöltésToolStripMenuItem.Click += betöltésToolStripMenuItem_Click;
            // 
            // aktuálisRekordTörléseToolStripMenuItem
            // 
            aktuálisRekordTörléseToolStripMenuItem.Name = "aktuálisRekordTörléseToolStripMenuItem";
            aktuálisRekordTörléseToolStripMenuItem.Size = new Size(194, 22);
            aktuálisRekordTörléseToolStripMenuItem.Text = "Aktuális Rekord törlése";
            // 
            // mentToolStripMenuItem
            // 
            mentToolStripMenuItem.Name = "mentToolStripMenuItem";
            mentToolStripMenuItem.Size = new Size(194, 22);
            mentToolStripMenuItem.Text = "Ment";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1244, 481);
            Controls.Add(button5);
            Controls.Add(dataGridView1);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(pictureBox1);
            Controls.Add(labelAtlag);
            Controls.Add(trackBar1);
            Controls.Add(maskedTextBox1);
            Controls.Add(comboBox1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)trackBar1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Button button1;
        private Button button2;
        private TextBox textBox1;
        private TextBox textBox2;
        private ComboBox comboBox1;
        private MaskedTextBox maskedTextBox1;
        private TrackBar trackBar1;
        private Label labelAtlag;
        private PictureBox pictureBox1;
        private Button button3;
        private Button button4;
        private DataGridView dataGridView1;
        private Button button5;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fájlToolStripMenuItem;
        private ToolStripMenuItem betöltésToolStripMenuItem;
        private ToolStripMenuItem aktuálisRekordTörléseToolStripMenuItem;
        private ToolStripMenuItem mentToolStripMenuItem;
    }
}

namespace Laba_16
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.menyStrip1 = new System.Windows.Forms.MenuStrip();
            this.File = new System.Windows.Forms.ToolStripMenuItem();
            this.New = new System.Windows.Forms.ToolStripMenuItem();
            this.menyDrawing = new System.Windows.Forms.ToolStripMenuItem();
            this.menyColor = new System.Windows.Forms.ToolStripMenuItem();
            this.widthMeny = new System.Windows.Forms.ToolStripMenuItem();
            this.menyAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.Ochictka = new System.Windows.Forms.Button();
            this.Fon = new System.Windows.Forms.Button();
            this.trackBar1 = new System.Windows.Forms.TrackBar();
            this.Tolchina = new System.Windows.Forms.Label();
            this.Save = new System.Windows.Forms.Button();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.menyStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).BeginInit();
            this.SuspendLayout();
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.SystemColors.Window;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Location = new System.Drawing.Point(0, 24);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(690, 355);
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseDown);
            this.pictureBox1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseMove);
            this.pictureBox1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseUp);
            // 
            // menyStrip1
            // 
            this.menyStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.File,
            this.menyDrawing,
            this.menyAbout});
            this.menyStrip1.Location = new System.Drawing.Point(0, 0);
            this.menyStrip1.Name = "menyStrip1";
            this.menyStrip1.Size = new System.Drawing.Size(690, 24);
            this.menyStrip1.TabIndex = 1;
            this.menyStrip1.Text = "menuStrip1";
            this.menyStrip1.ItemClicked += new System.Windows.Forms.ToolStripItemClickedEventHandler(this.menuStrip1_ItemClicked);
            // 
            // File
            // 
            this.File.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.New});
            this.File.Name = "File";
            this.File.Size = new System.Drawing.Size(48, 20);
            this.File.Text = "Файл";
            // 
            // New
            // 
            this.New.Name = "New";
            this.New.Size = new System.Drawing.Size(161, 22);
            this.New.Text = "Новый рисунок";
            this.New.Click += new System.EventHandler(this.MenuNew_Click);
            // 
            // menyDrawing
            // 
            this.menyDrawing.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menyColor,
            this.widthMeny});
            this.menyDrawing.Name = "menyDrawing";
            this.menyDrawing.Size = new System.Drawing.Size(78, 20);
            this.menyDrawing.Text = "Рисование";
            // 
            // menyColor
            // 
            this.menyColor.Name = "menyColor";
            this.menyColor.Size = new System.Drawing.Size(163, 22);
            this.menyColor.Text = "Выбрать цвет";
            this.menyColor.Click += new System.EventHandler(this.MenuColor_Click);
            // 
            // widthMeny
            // 
            this.widthMeny.Name = "widthMeny";
            this.widthMeny.Size = new System.Drawing.Size(163, 22);
            this.widthMeny.Text = "Толщина линии";
            // 
            // menyAbout
            // 
            this.menyAbout.Name = "menyAbout";
            this.menyAbout.Size = new System.Drawing.Size(94, 20);
            this.menyAbout.Text = "О программе";
            this.menyAbout.Click += new System.EventHandler(this.MenuAbout_Click);
            // 
            // Ochictka
            // 
            this.Ochictka.Location = new System.Drawing.Point(12, 385);
            this.Ochictka.Name = "Ochictka";
            this.Ochictka.Size = new System.Drawing.Size(108, 23);
            this.Ochictka.TabIndex = 2;
            this.Ochictka.Text = "Очистить";
            this.Ochictka.UseVisualStyleBackColor = true;
            this.Ochictka.Click += new System.EventHandler(this.button1_Click);
            // 
            // Fon
            // 
            this.Fon.Location = new System.Drawing.Point(12, 424);
            this.Fon.Name = "Fon";
            this.Fon.Size = new System.Drawing.Size(108, 23);
            this.Fon.TabIndex = 3;
            this.Fon.Text = "Выбрать фон";
            this.Fon.UseVisualStyleBackColor = true;
            this.Fon.Click += new System.EventHandler(this.button2_Click);
            // 
            // trackBar1
            // 
            this.trackBar1.Location = new System.Drawing.Point(141, 402);
            this.trackBar1.Name = "trackBar1";
            this.trackBar1.Size = new System.Drawing.Size(177, 45);
            this.trackBar1.TabIndex = 4;
            this.trackBar1.Scroll += new System.EventHandler(this.trackBar1_Scroll);
            // 
            // Tolchina
            // 
            this.Tolchina.AutoSize = true;
            this.Tolchina.Location = new System.Drawing.Point(184, 387);
            this.Tolchina.Name = "Tolchina";
            this.Tolchina.Size = new System.Drawing.Size(89, 13);
            this.Tolchina.TabIndex = 5;
            this.Tolchina.Text = "Выбор толщины";
            // 
            // Save
            // 
            this.Save.Location = new System.Drawing.Point(338, 402);
            this.Save.Name = "Save";
            this.Save.Size = new System.Drawing.Size(108, 23);
            this.Save.TabIndex = 6;
            this.Save.Text = "Сохранить";
            this.Save.UseVisualStyleBackColor = true;
            this.Save.Click += new System.EventHandler(this.btrnsave_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(690, 450);
            this.Controls.Add(this.Save);
            this.Controls.Add(this.Tolchina);
            this.Controls.Add(this.trackBar1);
            this.Controls.Add(this.Fon);
            this.Controls.Add(this.Ochictka);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.menyStrip1);
            this.MainMenuStrip = this.menyStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.TopMost = true;
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.menyStrip1.ResumeLayout(false);
            this.menyStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.MenuStrip menyStrip1;
        private System.Windows.Forms.ToolStripMenuItem File;
        private System.Windows.Forms.ToolStripMenuItem menyDrawing;
        private System.Windows.Forms.ToolStripMenuItem menyAbout;
        private System.Windows.Forms.ToolStripMenuItem New;
        private System.Windows.Forms.ToolStripMenuItem menyColor;
        private System.Windows.Forms.Button Ochictka;
        private System.Windows.Forms.Button Fon;
        private System.Windows.Forms.ToolStripMenuItem widthMeny;
        private System.Windows.Forms.TrackBar trackBar1;
        private System.Windows.Forms.Label Tolchina;
        private System.Windows.Forms.Button Save;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
    }
}


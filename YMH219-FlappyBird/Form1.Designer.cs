namespace YMH219_FlappyBird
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
            components = new System.ComponentModel.Container();
            pbKus = new PictureBox();
            pbZemin = new PictureBox();
            lblSkor = new Label();
            tmrOyun = new System.Windows.Forms.Timer(components);
            pbUstBoru1 = new PictureBox();
            pbAltBoru1 = new PictureBox();
            pbUstBoru2 = new PictureBox();
            pbAltBoru2 = new PictureBox();
            lblOyunBitti = new Label();
            btnYenidenBaslat = new Button();
            ((System.ComponentModel.ISupportInitialize)pbKus).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbZemin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbUstBoru1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbAltBoru1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbUstBoru2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbAltBoru2).BeginInit();
            SuspendLayout();
            // 
            // pbKus
            // 
            pbKus.BackColor = Color.Gold;
            pbKus.Location = new Point(140, 220);
            pbKus.Name = "pbKus";
            pbKus.Size = new Size(36, 36);
            pbKus.TabIndex = 0;
            pbKus.TabStop = false;
            // 
            // pbZemin
            // 
            pbZemin.BackColor = Color.SaddleBrown;
            pbZemin.Location = new Point(0, 510);
            pbZemin.Name = "pbZemin";
            pbZemin.Size = new Size(800, 90);
            pbZemin.TabIndex = 1;
            pbZemin.TabStop = false;
            // 
            // lblSkor
            // 
            lblSkor.AutoSize = true;
            lblSkor.Font = new Font("Microsoft Sans Serif", 8.25F);
            lblSkor.Location = new Point(20, 15);
            lblSkor.Name = "lblSkor";
            lblSkor.Size = new Size(53, 17);
            lblSkor.TabIndex = 2;
            lblSkor.Text = "Skor: 0";
            // 
            // tmrOyun
            // 
            tmrOyun.Enabled = true;
            tmrOyun.Interval = 20;
            tmrOyun.Tick += tmrOyun_Tick;
            // 
            // pbUstBoru1
            // 
            pbUstBoru1.BackColor = Color.ForestGreen;
            pbUstBoru1.Location = new Point(520, 0);
            pbUstBoru1.Name = "pbUstBoru1";
            pbUstBoru1.Size = new Size(70, 180);
            pbUstBoru1.TabIndex = 3;
            pbUstBoru1.TabStop = false;
            // 
            // pbAltBoru1
            // 
            pbAltBoru1.BackColor = Color.ForestGreen;
            pbAltBoru1.Location = new Point(520, 330);
            pbAltBoru1.Name = "pbAltBoru1";
            pbAltBoru1.Size = new Size(70, 180);
            pbAltBoru1.TabIndex = 4;
            pbAltBoru1.TabStop = false;
            // 
            // pbUstBoru2
            // 
            pbUstBoru2.BackColor = Color.ForestGreen;
            pbUstBoru2.Location = new Point(840, 0);
            pbUstBoru2.Name = "pbUstBoru2";
            pbUstBoru2.Size = new Size(70, 140);
            pbUstBoru2.TabIndex = 5;
            pbUstBoru2.TabStop = false;
            // 
            // pbAltBoru2
            // 
            pbAltBoru2.BackColor = Color.ForestGreen;
            pbAltBoru2.Location = new Point(840, 290);
            pbAltBoru2.Name = "pbAltBoru2";
            pbAltBoru2.Size = new Size(70, 220);
            pbAltBoru2.TabIndex = 6;
            pbAltBoru2.TabStop = false;
            // 
            // lblOyunBitti
            // 
            lblOyunBitti.AutoSize = true;
            lblOyunBitti.Font = new Font("Microsoft Sans Serif", 8.25F);
            lblOyunBitti.ForeColor = Color.Crimson;
            lblOyunBitti.Location = new Point(275, 190);
            lblOyunBitti.Name = "lblOyunBitti";
            lblOyunBitti.Size = new Size(91, 17);
            lblOyunBitti.TabIndex = 7;
            lblOyunBitti.Text = "GAME OVER";
            lblOyunBitti.Visible = false;
            // 
            // btnYenidenBaslat
            // 
            btnYenidenBaslat.Font = new Font("Microsoft Sans Serif", 8.25F);
            btnYenidenBaslat.Location = new Point(295, 260);
            btnYenidenBaslat.Name = "btnYenidenBaslat";
            btnYenidenBaslat.Size = new Size(210, 45);
            btnYenidenBaslat.TabIndex = 8;
            btnYenidenBaslat.Text = "Yeniden Başlat (R)";
            btnYenidenBaslat.UseVisualStyleBackColor = true;
            btnYenidenBaslat.Visible = false;
            btnYenidenBaslat.Click += btnYenidenBaslat_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(782, 553);
            Controls.Add(btnYenidenBaslat);
            Controls.Add(lblOyunBitti);
            Controls.Add(pbAltBoru2);
            Controls.Add(pbUstBoru2);
            Controls.Add(pbAltBoru1);
            Controls.Add(pbUstBoru1);
            Controls.Add(lblSkor);
            Controls.Add(pbZemin);
            Controls.Add(pbKus);
            KeyPreview = true;
            Name = "Form1";
            Text = "YMH219 - Flappy Bird";
            Load += Form1_Load;
            KeyDown += Form1_KeyDown;
            ((System.ComponentModel.ISupportInitialize)pbKus).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbZemin).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbUstBoru1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbAltBoru1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbUstBoru2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbAltBoru2).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pbKus;
        private PictureBox pbZemin;
        private Label lblSkor;
        private System.Windows.Forms.Timer tmrOyun;
        private PictureBox pbUstBoru1;
        private PictureBox pbAltBoru1;
        private PictureBox pbUstBoru2;
        private PictureBox pbAltBoru2;
        private Label lblOyunBitti;
        private Button btnYenidenBaslat;
    }
}

namespace gioco_tavolo
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.lbl_tiro1 = new System.Windows.Forms.Label();
            this.lbl_tiro2 = new System.Windows.Forms.Label();
            this.lbl_tiro3 = new System.Windows.Forms.Label();
            this.lbl_tiro4 = new System.Windows.Forms.Label();
            this.pct_tabellone = new System.Windows.Forms.PictureBox();
            this.pct_pedina1 = new System.Windows.Forms.PictureBox();
            this.pct_pedina2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pct_tabellone)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_pedina1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_pedina2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(688, 406);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "numero uscito";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Red;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(691, 333);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 48);
            this.button1.TabIndex = 2;
            this.button1.Text = "lancia dado";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(702, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(46, 13);
            this.label2.TabIndex = 9;
            this.label2.Text = "TURNO";
            // 
            // lbl_tiro1
            // 
            this.lbl_tiro1.AutoSize = true;
            this.lbl_tiro1.Location = new System.Drawing.Point(589, 51);
            this.lbl_tiro1.Name = "lbl_tiro1";
            this.lbl_tiro1.Size = new System.Drawing.Size(0, 13);
            this.lbl_tiro1.TabIndex = 10;
            // 
            // lbl_tiro2
            // 
            this.lbl_tiro2.AutoSize = true;
            this.lbl_tiro2.Location = new System.Drawing.Point(589, 88);
            this.lbl_tiro2.Name = "lbl_tiro2";
            this.lbl_tiro2.Size = new System.Drawing.Size(0, 13);
            this.lbl_tiro2.TabIndex = 11;
            // 
            // lbl_tiro3
            // 
            this.lbl_tiro3.AutoSize = true;
            this.lbl_tiro3.Location = new System.Drawing.Point(713, 38);
            this.lbl_tiro3.Name = "lbl_tiro3";
            this.lbl_tiro3.Size = new System.Drawing.Size(35, 13);
            this.lbl_tiro3.TabIndex = 12;
            this.lbl_tiro3.Text = "label3";
            // 
            // lbl_tiro4
            // 
            this.lbl_tiro4.AutoSize = true;
            this.lbl_tiro4.Location = new System.Drawing.Point(713, 73);
            this.lbl_tiro4.Name = "lbl_tiro4";
            this.lbl_tiro4.Size = new System.Drawing.Size(35, 13);
            this.lbl_tiro4.TabIndex = 13;
            this.lbl_tiro4.Text = "label3";
            // 
            // pct_tabellone
            // 
            this.pct_tabellone.Image = global::gioco_tavolo.Properties.Resources.snake_and_ladders;
            this.pct_tabellone.Location = new System.Drawing.Point(74, -1);
            this.pct_tabellone.Name = "pct_tabellone";
            this.pct_tabellone.Size = new System.Drawing.Size(595, 439);
            this.pct_tabellone.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pct_tabellone.TabIndex = 14;
            this.pct_tabellone.TabStop = false;
            // 
            // pct_pedina1
            // 
            this.pct_pedina1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pct_pedina1.Image = global::gioco_tavolo.Properties.Resources.playerBlue;
            this.pct_pedina1.Location = new System.Drawing.Point(32, 395);
            this.pct_pedina1.Name = "pct_pedina1";
            this.pct_pedina1.Size = new System.Drawing.Size(36, 31);
            this.pct_pedina1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pct_pedina1.TabIndex = 4;
            this.pct_pedina1.TabStop = false;
            // 
            // pct_pedina2
            // 
            this.pct_pedina2.Image = global::gioco_tavolo.Properties.Resources.playerGreen;
            this.pct_pedina2.Location = new System.Drawing.Point(619, 395);
            this.pct_pedina2.Name = "pct_pedina2";
            this.pct_pedina2.Size = new System.Drawing.Size(39, 31);
            this.pct_pedina2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pct_pedina2.TabIndex = 7;
            this.pct_pedina2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::gioco_tavolo.Properties.Resources.dice6;
            this.pictureBox1.Location = new System.Drawing.Point(675, 230);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(113, 97);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 3;
            this.pictureBox1.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.pct_pedina2);
            this.Controls.Add(this.pct_pedina1);
            this.Controls.Add(this.pct_tabellone);
            this.Controls.Add(this.lbl_tiro4);
            this.Controls.Add(this.lbl_tiro3);
            this.Controls.Add(this.lbl_tiro2);
            this.Controls.Add(this.lbl_tiro1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pct_tabellone)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_pedina1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pct_pedina2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.PictureBox pct_pedina1;
        private System.Windows.Forms.PictureBox pct_pedina2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbl_tiro1;
        private System.Windows.Forms.Label lbl_tiro2;
        private System.Windows.Forms.Label lbl_tiro3;
        private System.Windows.Forms.Label lbl_tiro4;
        private System.Windows.Forms.PictureBox pct_tabellone;
    }
}


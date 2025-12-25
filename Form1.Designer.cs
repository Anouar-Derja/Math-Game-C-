namespace GAME_SCISSOR_WITH_C_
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.pbPicComputer = new System.Windows.Forms.PictureBox();
            this.pbPicPlayer = new System.Windows.Forms.PictureBox();
            this.button1 = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.RButtROCK = new System.Windows.Forms.RadioButton();
            this.rbuttpaper = new System.Windows.Forms.RadioButton();
            this.r = new System.Windows.Forms.RadioButton();
            this.rbuttScissor = new System.Windows.Forms.RadioButton();
            this.rbRock = new System.Windows.Forms.RadioButton();
            this.rbPAPER = new System.Windows.Forms.RadioButton();
            this.rbScissor = new System.Windows.Forms.RadioButton();
            this.ReadPlayerChoice = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblFinalWinner = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pbPicComputer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPicPlayer)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.ReadPlayerChoice.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Black;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Snow;
            this.label1.Location = new System.Drawing.Point(802, 58);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 36);
            this.label1.TabIndex = 3;
            this.label1.Text = "AI";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Black;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.Control;
            this.label2.Location = new System.Drawing.Point(92, 58);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 36);
            this.label2.TabIndex = 4;
            this.label2.Text = "Player";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(64)))));
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 25.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Beige;
            this.label3.Location = new System.Drawing.Point(397, 7);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 39);
            this.label3.TabIndex = 5;
            this.label3.Text = "GAME";
            // 
            // pbPicComputer
            // 
            this.pbPicComputer.BackColor = System.Drawing.Color.Black;
            this.pbPicComputer.Image = ((System.Drawing.Image)(resources.GetObject("pbPicComputer.Image")));
            this.pbPicComputer.Location = new System.Drawing.Point(728, 111);
            this.pbPicComputer.Margin = new System.Windows.Forms.Padding(2);
            this.pbPicComputer.Name = "pbPicComputer";
            this.pbPicComputer.Size = new System.Drawing.Size(183, 188);
            this.pbPicComputer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbPicComputer.TabIndex = 9;
            this.pbPicComputer.TabStop = false;
            // 
            // pbPicPlayer
            // 
            this.pbPicPlayer.BackColor = System.Drawing.Color.Black;
            this.pbPicPlayer.Image = ((System.Drawing.Image)(resources.GetObject("pbPicPlayer.Image")));
            this.pbPicPlayer.Location = new System.Drawing.Point(17, 111);
            this.pbPicPlayer.Margin = new System.Windows.Forms.Padding(2);
            this.pbPicPlayer.Name = "pbPicPlayer";
            this.pbPicPlayer.Size = new System.Drawing.Size(183, 188);
            this.pbPicPlayer.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pbPicPlayer.TabIndex = 8;
            this.pbPicPlayer.TabStop = false;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Indigo;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Lime;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Image = ((System.Drawing.Image)(resources.GetObject("button1.Image")));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(680, 419);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(238, 72);
            this.button1.TabIndex = 1;
            this.button1.Text = "Start Game";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(945, 572);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // RButtROCK
            // 
            this.RButtROCK.AutoSize = true;
            this.RButtROCK.BackColor = System.Drawing.Color.Black;
            this.RButtROCK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.RButtROCK.ForeColor = System.Drawing.Color.White;
            this.RButtROCK.Location = new System.Drawing.Point(129, 533);
            this.RButtROCK.Name = "RButtROCK";
            this.RButtROCK.Size = new System.Drawing.Size(82, 24);
            this.RButtROCK.TabIndex = 10;
            this.RButtROCK.TabStop = true;
            this.RButtROCK.Text = "ROCK";
            this.RButtROCK.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.RButtROCK.UseVisualStyleBackColor = false;
            // 
            // rbuttpaper
            // 
            this.rbuttpaper.AutoSize = true;
            this.rbuttpaper.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.rbuttpaper.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbuttpaper.ForeColor = System.Drawing.Color.White;
            this.rbuttpaper.Location = new System.Drawing.Point(129, 590);
            this.rbuttpaper.Name = "rbuttpaper";
            this.rbuttpaper.Size = new System.Drawing.Size(93, 24);
            this.rbuttpaper.TabIndex = 11;
            this.rbuttpaper.TabStop = true;
            this.rbuttpaper.Text = "PAPER";
            this.rbuttpaper.UseVisualStyleBackColor = false;
            // 
            // r
            // 
            this.r.AutoSize = true;
            this.r.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.r.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.r.ForeColor = System.Drawing.Color.White;
            this.r.Location = new System.Drawing.Point(129, 639);
            this.r.Name = "r";
            this.r.Size = new System.Drawing.Size(108, 24);
            this.r.TabIndex = 12;
            this.r.TabStop = true;
            this.r.Text = "SCISSOR";
            this.r.UseVisualStyleBackColor = false;
            // 
            // rbuttScissor
            // 
            this.rbuttScissor.AutoSize = true;
            this.rbuttScissor.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.rbuttScissor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbuttScissor.ForeColor = System.Drawing.Color.White;
            this.rbuttScissor.Location = new System.Drawing.Point(129, 639);
            this.rbuttScissor.Name = "rbuttScissor";
            this.rbuttScissor.Size = new System.Drawing.Size(108, 24);
            this.rbuttScissor.TabIndex = 12;
            this.rbuttScissor.TabStop = true;
            this.rbuttScissor.Text = "SCISSOR";
            this.rbuttScissor.UseVisualStyleBackColor = false;
            // 
            // rbRock
            // 
            this.rbRock.AutoSize = true;
            this.rbRock.BackColor = System.Drawing.Color.Black;
            this.rbRock.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbRock.ForeColor = System.Drawing.Color.White;
            this.rbRock.Location = new System.Drawing.Point(13, 17);
            this.rbRock.Margin = new System.Windows.Forms.Padding(2);
            this.rbRock.Name = "rbRock";
            this.rbRock.Size = new System.Drawing.Size(65, 21);
            this.rbRock.TabIndex = 10;
            this.rbRock.TabStop = true;
            this.rbRock.Text = "ROCK";
            this.rbRock.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rbRock.UseVisualStyleBackColor = false;
            // 
            // rbPAPER
            // 
            this.rbPAPER.AutoSize = true;
            this.rbPAPER.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.rbPAPER.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbPAPER.ForeColor = System.Drawing.Color.White;
            this.rbPAPER.Location = new System.Drawing.Point(13, 41);
            this.rbPAPER.Margin = new System.Windows.Forms.Padding(2);
            this.rbPAPER.Name = "rbPAPER";
            this.rbPAPER.Size = new System.Drawing.Size(72, 21);
            this.rbPAPER.TabIndex = 11;
            this.rbPAPER.TabStop = true;
            this.rbPAPER.Text = "PAPER";
            this.rbPAPER.UseVisualStyleBackColor = false;
            // 
            // rbScissor
            // 
            this.rbScissor.AutoSize = true;
            this.rbScissor.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.rbScissor.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbScissor.ForeColor = System.Drawing.Color.White;
            this.rbScissor.Location = new System.Drawing.Point(13, 65);
            this.rbScissor.Margin = new System.Windows.Forms.Padding(2);
            this.rbScissor.Name = "rbScissor";
            this.rbScissor.Size = new System.Drawing.Size(86, 21);
            this.rbScissor.TabIndex = 12;
            this.rbScissor.TabStop = true;
            this.rbScissor.Text = "SCISSOR";
            this.rbScissor.UseVisualStyleBackColor = false;
            // 
            // ReadPlayerChoice
            // 
            this.ReadPlayerChoice.BackColor = System.Drawing.Color.Black;
            this.ReadPlayerChoice.Controls.Add(this.rbScissor);
            this.ReadPlayerChoice.Controls.Add(this.rbPAPER);
            this.ReadPlayerChoice.Controls.Add(this.rbRock);
            this.ReadPlayerChoice.Location = new System.Drawing.Point(17, 304);
            this.ReadPlayerChoice.Margin = new System.Windows.Forms.Padding(2);
            this.ReadPlayerChoice.Name = "ReadPlayerChoice";
            this.ReadPlayerChoice.Padding = new System.Windows.Forms.Padding(2);
            this.ReadPlayerChoice.Size = new System.Drawing.Size(110, 110);
            this.ReadPlayerChoice.TabIndex = 13;
            this.ReadPlayerChoice.TabStop = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.SystemColors.Desktop;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(399, 111);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 29);
            this.label4.TabIndex = 14;
            this.label4.Text = "Status :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.SystemColors.Desktop;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.Location = new System.Drawing.Point(737, 458);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(0, 31);
            this.label5.TabIndex = 15;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.SystemColors.Desktop;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.Location = new System.Drawing.Point(12, 462);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(154, 29);
            this.label6.TabIndex = 16;
            this.label6.Text = "FinalWinner :";
            // 
            // lblFinalWinner
            // 
            this.lblFinalWinner.AutoSize = true;
            this.lblFinalWinner.BackColor = System.Drawing.SystemColors.Desktop;
            this.lblFinalWinner.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFinalWinner.ForeColor = System.Drawing.Color.Red;
            this.lblFinalWinner.Location = new System.Drawing.Point(12, 513);
            this.lblFinalWinner.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFinalWinner.Name = "lblFinalWinner";
            this.lblFinalWinner.Size = new System.Drawing.Size(145, 29);
            this.lblFinalWinner.TabIndex = 17;
            this.lblFinalWinner.Text = "???????????";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.SystemColors.Desktop;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.White;
            this.label8.Location = new System.Drawing.Point(398, 500);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(0, 31);
            this.label8.TabIndex = 18;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.BackColor = System.Drawing.Color.Indigo;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.White;
            this.lblStatus.Location = new System.Drawing.Point(251, 159);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(420, 26);
            this.lblStatus.TabIndex = 19;
            this.lblStatus.Text = "??????????????????????????????????";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(945, 572);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblFinalWinner);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.ReadPlayerChoice);
            this.Controls.Add(this.pbPicComputer);
            this.Controls.Add(this.pbPicPlayer);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.pictureBox1);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.Text = "GAME1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbPicComputer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbPicPlayer)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ReadPlayerChoice.ResumeLayout(false);
            this.ReadPlayerChoice.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.PictureBox pbPicPlayer;
        private System.Windows.Forms.PictureBox pbPicComputer;
        private System.Windows.Forms.RadioButton RButtROCK;
        private System.Windows.Forms.RadioButton rbuttpaper;
        private System.Windows.Forms.RadioButton r;
        private System.Windows.Forms.RadioButton rbuttScissor;
        private System.Windows.Forms.RadioButton rbRock;
        private System.Windows.Forms.RadioButton rbPAPER;
        private System.Windows.Forms.RadioButton rbScissor;
        private System.Windows.Forms.GroupBox ReadPlayerChoice;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lblFinalWinner;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblStatus;
    }
}


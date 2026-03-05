namespace FinalProject__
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
            this.FirstPanel = new System.Windows.Forms.Panel();
            this.buttonL = new System.Windows.Forms.Button();
            this.buttonR = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.loginControll1 = new FinalProject__.LoginControll();
            this.registerControll1 = new FinalProject__.RegisterControll();
            this.FirstPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // FirstPanel
            // 
            this.FirstPanel.BackColor = System.Drawing.Color.BlueViolet;
            this.FirstPanel.Controls.Add(this.buttonL);
            this.FirstPanel.Controls.Add(this.buttonR);
            this.FirstPanel.Controls.Add(this.pictureBox1);
            this.FirstPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.FirstPanel.Location = new System.Drawing.Point(0, 0);
            this.FirstPanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.FirstPanel.Name = "FirstPanel";
            this.FirstPanel.Size = new System.Drawing.Size(502, 866);
            this.FirstPanel.TabIndex = 1;
            // 
            // buttonL
            // 
            this.buttonL.BackColor = System.Drawing.Color.MediumPurple;
            this.buttonL.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.buttonL.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonL.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.buttonL.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.buttonL.Location = new System.Drawing.Point(160, 518);
            this.buttonL.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonL.Name = "buttonL";
            this.buttonL.Size = new System.Drawing.Size(160, 54);
            this.buttonL.TabIndex = 14;
            this.buttonL.Text = "LOGIN";
            this.buttonL.UseVisualStyleBackColor = false;
            this.buttonL.Click += new System.EventHandler(this.buttonL_Click);
            // 
            // buttonR
            // 
            this.buttonR.BackColor = System.Drawing.Color.MediumPurple;
            this.buttonR.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.buttonR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonR.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.buttonR.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.buttonR.Location = new System.Drawing.Point(160, 456);
            this.buttonR.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.buttonR.Name = "buttonR";
            this.buttonR.Size = new System.Drawing.Size(160, 54);
            this.buttonR.TabIndex = 13;
            this.buttonR.Text = "REGISTER";
            this.buttonR.UseVisualStyleBackColor = false;
            this.buttonR.Click += new System.EventHandler(this.buttonR_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(135, 132);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(220, 250);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // loginControll1
            // 
            this.loginControll1.Location = new System.Drawing.Point(497, 0);
            this.loginControll1.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.loginControll1.Name = "loginControll1";
            this.loginControll1.Size = new System.Drawing.Size(1059, 866);
            this.loginControll1.TabIndex = 3;
            this.loginControll1.Load += new System.EventHandler(this.loginControll1_Load);
            // 
            // registerControll1
            // 
            this.registerControll1.Location = new System.Drawing.Point(497, 0);
            this.registerControll1.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.registerControll1.Name = "registerControll1";
            this.registerControll1.Size = new System.Drawing.Size(1055, 866);
            this.registerControll1.TabIndex = 2;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1555, 866);
            this.Controls.Add(this.loginControll1);
            this.Controls.Add(this.registerControll1);
            this.Controls.Add(this.FirstPanel);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "   Account";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.FirstPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel FirstPanel;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button buttonL;
        private System.Windows.Forms.Button buttonR;
        private RegisterControll registerControll1;
        private LoginControll loginControll1;
    }
}


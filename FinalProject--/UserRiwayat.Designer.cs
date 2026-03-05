namespace FinalProject__
{
    partial class UserRiwayat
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.Nomor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.buku = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Penulis = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Kategori = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Penerbit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Rak = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tgl_pinjam = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tgl_kembali = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.denda = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.catatan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.status = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.MediumPurple;
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.txtSearch);
            this.groupBox1.Controls.Add(this.dataGridView1);
            this.groupBox1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupBox1.Location = new System.Drawing.Point(40, 36);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.groupBox1.Size = new System.Drawing.Size(1256, 681);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Century Gothic", 10F);
            this.label10.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label10.Location = new System.Drawing.Point(80, 31);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(78, 23);
            this.label10.TabIndex = 15;
            this.label10.Text = "Search";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(162, 31);
            this.txtSearch.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(344, 26);
            this.txtSearch.TabIndex = 14;
            this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
            // 
            // dataGridView1
            // 
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.White;
            this.dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Nomor,
            this.buku,
            this.Penulis,
            this.Kategori,
            this.Penerbit,
            this.Rak,
            this.tgl_pinjam,
            this.tgl_kembali,
            this.denda,
            this.catatan,
            this.status});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.Location = new System.Drawing.Point(37, 79);
            this.dataGridView1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            this.dataGridView1.RowsDefaultCellStyle = dataGridViewCellStyle3;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1186, 552);
            this.dataGridView1.TabIndex = 10;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // Nomor
            // 
            this.Nomor.HeaderText = "No.";
            this.Nomor.MaxInputLength = 100;
            this.Nomor.MinimumWidth = 6;
            this.Nomor.Name = "Nomor";
            this.Nomor.Width = 125;
            // 
            // buku
            // 
            this.buku.HeaderText = "Buku";
            this.buku.MinimumWidth = 6;
            this.buku.Name = "buku";
            this.buku.Width = 125;
            // 
            // Penulis
            // 
            this.Penulis.HeaderText = "Penulis";
            this.Penulis.MinimumWidth = 6;
            this.Penulis.Name = "Penulis";
            this.Penulis.Width = 125;
            // 
            // Kategori
            // 
            this.Kategori.HeaderText = "Kategori";
            this.Kategori.MinimumWidth = 6;
            this.Kategori.Name = "Kategori";
            this.Kategori.Width = 125;
            // 
            // Penerbit
            // 
            this.Penerbit.HeaderText = "Penerbit";
            this.Penerbit.MinimumWidth = 6;
            this.Penerbit.Name = "Penerbit";
            this.Penerbit.Width = 125;
            // 
            // Rak
            // 
            this.Rak.HeaderText = "Rak";
            this.Rak.MinimumWidth = 6;
            this.Rak.Name = "Rak";
            this.Rak.Width = 125;
            // 
            // tgl_pinjam
            // 
            this.tgl_pinjam.HeaderText = "Tanggal pinjam";
            this.tgl_pinjam.MinimumWidth = 6;
            this.tgl_pinjam.Name = "tgl_pinjam";
            this.tgl_pinjam.Width = 125;
            // 
            // tgl_kembali
            // 
            this.tgl_kembali.HeaderText = "Tanggal kembali";
            this.tgl_kembali.MinimumWidth = 6;
            this.tgl_kembali.Name = "tgl_kembali";
            this.tgl_kembali.Width = 125;
            // 
            // denda
            // 
            this.denda.HeaderText = "Denda";
            this.denda.MinimumWidth = 6;
            this.denda.Name = "denda";
            this.denda.Width = 125;
            // 
            // catatan
            // 
            this.catatan.HeaderText = "Catatan";
            this.catatan.MinimumWidth = 6;
            this.catatan.Name = "catatan";
            this.catatan.Width = 125;
            // 
            // status
            // 
            this.status.HeaderText = "Status";
            this.status.MinimumWidth = 6;
            this.status.Name = "status";
            this.status.Width = 125;
            // 
            // UserRiwayat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "UserRiwayat";
            this.Size = new System.Drawing.Size(1330, 741);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Nomor;
        private System.Windows.Forms.DataGridViewTextBoxColumn buku;
        private System.Windows.Forms.DataGridViewTextBoxColumn Penulis;
        private System.Windows.Forms.DataGridViewTextBoxColumn Kategori;
        private System.Windows.Forms.DataGridViewTextBoxColumn Penerbit;
        private System.Windows.Forms.DataGridViewTextBoxColumn Rak;
        private System.Windows.Forms.DataGridViewTextBoxColumn tgl_pinjam;
        private System.Windows.Forms.DataGridViewTextBoxColumn tgl_kembali;
        private System.Windows.Forms.DataGridViewTextBoxColumn denda;
        private System.Windows.Forms.DataGridViewTextBoxColumn catatan;
        private System.Windows.Forms.DataGridViewTextBoxColumn status;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtSearch;
    }
}

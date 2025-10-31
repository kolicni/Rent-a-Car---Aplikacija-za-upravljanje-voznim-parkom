namespace Projekat2
{
    partial class FormIzvestaji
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
            this.tabControlIzvestaji = new System.Windows.Forms.TabControl();
            this.tabPageRezervacije = new System.Windows.Forms.TabPage();
            this.tabPageStatistike = new System.Windows.Forms.TabPage();
            this.labelDatumOd = new System.Windows.Forms.Label();
            this.dateTimePickerOd = new System.Windows.Forms.DateTimePicker();
            this.labelDatumDo = new System.Windows.Forms.Label();
            this.dateTimePickerDo = new System.Windows.Forms.DateTimePicker();
            this.buttonGenerisjIzvestaj = new System.Windows.Forms.Button();
            this.dataGridViewIzvestaj = new System.Windows.Forms.DataGridView();
            this.labelUkupno = new System.Windows.Forms.Label();
            this.buttonGenerisiGrafik = new System.Windows.Forms.Button();
            this.listBoxStatistike = new System.Windows.Forms.ListBox();
            this.buttonZatvori = new System.Windows.Forms.Button();
            this.textBoxGrafik = new System.Windows.Forms.TextBox();
            this.tabControlIzvestaji.SuspendLayout();
            this.tabPageRezervacije.SuspendLayout();
            this.tabPageStatistike.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIzvestaj)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControlIzvestaji
            // 
            this.tabControlIzvestaji.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControlIzvestaji.Controls.Add(this.tabPageRezervacije);
            this.tabControlIzvestaji.Controls.Add(this.tabPageStatistike);
            this.tabControlIzvestaji.Location = new System.Drawing.Point(12, 12);
            this.tabControlIzvestaji.Name = "tabControlIzvestaji";
            this.tabControlIzvestaji.SelectedIndex = 0;
            this.tabControlIzvestaji.Size = new System.Drawing.Size(900, 500);
            this.tabControlIzvestaji.TabIndex = 0;
            // 
            // tabPageRezervacije
            // 
            this.tabPageRezervacije.Controls.Add(this.labelUkupno);
            this.tabPageRezervacije.Controls.Add(this.dataGridViewIzvestaj);
            this.tabPageRezervacije.Controls.Add(this.buttonGenerisjIzvestaj);
            this.tabPageRezervacije.Controls.Add(this.dateTimePickerDo);
            this.tabPageRezervacije.Controls.Add(this.labelDatumDo);
            this.tabPageRezervacije.Controls.Add(this.dateTimePickerOd);
            this.tabPageRezervacije.Controls.Add(this.labelDatumOd);
            this.tabPageRezervacije.Location = new System.Drawing.Point(4, 24);
            this.tabPageRezervacije.Name = "tabPageRezervacije";
            this.tabPageRezervacije.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageRezervacije.Size = new System.Drawing.Size(892, 472);
            this.tabPageRezervacije.TabIndex = 0;
            this.tabPageRezervacije.Text = "Izveštaj rezervacija";
            this.tabPageRezervacije.UseVisualStyleBackColor = true;
            // 
            // tabPageStatistike
            // 
            this.tabPageStatistike.Controls.Add(this.textBoxGrafik);
            this.tabPageStatistike.Controls.Add(this.listBoxStatistike);
            this.tabPageStatistike.Controls.Add(this.buttonGenerisiGrafik);
            this.tabPageStatistike.Location = new System.Drawing.Point(4, 24);
            this.tabPageStatistike.Name = "tabPageStatistike";
            this.tabPageStatistike.Padding = new System.Windows.Forms.Padding(3);
            this.tabPageStatistike.Size = new System.Drawing.Size(892, 472);
            this.tabPageStatistike.TabIndex = 1;
            this.tabPageStatistike.Text = "Statistike po kategorijama";
            this.tabPageStatistike.UseVisualStyleBackColor = true;
            // 
            // labelDatumOd
            // 
            this.labelDatumOd.AutoSize = true;
            this.labelDatumOd.Location = new System.Drawing.Point(15, 15);
            this.labelDatumOd.Name = "labelDatumOd";
            this.labelDatumOd.Size = new System.Drawing.Size(21, 15);
            this.labelDatumOd.TabIndex = 0;
            this.labelDatumOd.Text = "Od:";
            // 
            // dateTimePickerOd
            // 
            this.dateTimePickerOd.CustomFormat = "dd.MM.yyyy";
            this.dateTimePickerOd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerOd.Location = new System.Drawing.Point(42, 11);
            this.dateTimePickerOd.Name = "dateTimePickerOd";
            this.dateTimePickerOd.Size = new System.Drawing.Size(100, 23);
            this.dateTimePickerOd.TabIndex = 1;
            // 
            // labelDatumDo
            // 
            this.labelDatumDo.AutoSize = true;
            this.labelDatumDo.Location = new System.Drawing.Point(160, 15);
            this.labelDatumDo.Name = "labelDatumDo";
            this.labelDatumDo.Size = new System.Drawing.Size(21, 15);
            this.labelDatumDo.TabIndex = 2;
            this.labelDatumDo.Text = "Do:";
            // 
            // dateTimePickerDo
            // 
            this.dateTimePickerDo.CustomFormat = "dd.MM.yyyy";
            this.dateTimePickerDo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerDo.Location = new System.Drawing.Point(187, 11);
            this.dateTimePickerDo.Name = "dateTimePickerDo";
            this.dateTimePickerDo.Size = new System.Drawing.Size(100, 23);
            this.dateTimePickerDo.TabIndex = 3;
            // 
            // buttonGenerisjIzvestaj
            // 
            this.buttonGenerisjIzvestaj.BackColor = System.Drawing.Color.LightBlue;
            this.buttonGenerisjIzvestaj.Location = new System.Drawing.Point(305, 10);
            this.buttonGenerisjIzvestaj.Name = "buttonGenerisjIzvestaj";
            this.buttonGenerisjIzvestaj.Size = new System.Drawing.Size(120, 25);
            this.buttonGenerisjIzvestaj.TabIndex = 4;
            this.buttonGenerisjIzvestaj.Text = "Generiši izveštaj";
            this.buttonGenerisjIzvestaj.UseVisualStyleBackColor = false;
            this.buttonGenerisjIzvestaj.Click += new System.EventHandler(this.buttonGenerisjIzvestaj_Click);
            // 
            // dataGridViewIzvestaj
            // 
            this.dataGridViewIzvestaj.AllowUserToAddRows = false;
            this.dataGridViewIzvestaj.AllowUserToDeleteRows = false;
            this.dataGridViewIzvestaj.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridViewIzvestaj.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewIzvestaj.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewIzvestaj.Location = new System.Drawing.Point(6, 50);
            this.dataGridViewIzvestaj.Name = "dataGridViewIzvestaj";
            this.dataGridViewIzvestaj.ReadOnly = true;
            this.dataGridViewIzvestaj.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewIzvestaj.Size = new System.Drawing.Size(880, 380);
            this.dataGridViewIzvestaj.TabIndex = 5;
            // 
            // labelUkupno
            // 
            this.labelUkupno.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.labelUkupno.AutoSize = true;
            this.labelUkupno.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.labelUkupno.Location = new System.Drawing.Point(6, 440);
            this.labelUkupno.Name = "labelUkupno";
            this.labelUkupno.Size = new System.Drawing.Size(108, 19);
            this.labelUkupno.TabIndex = 6;
            this.labelUkupno.Text = "Ukupna zarada:";
            // 
            // buttonGenerisiGrafik
            // 
            this.buttonGenerisiGrafik.BackColor = System.Drawing.Color.LightGreen;
            this.buttonGenerisiGrafik.Location = new System.Drawing.Point(15, 15);
            this.buttonGenerisiGrafik.Name = "buttonGenerisiGrafik";
            this.buttonGenerisiGrafik.Size = new System.Drawing.Size(120, 30);
            this.buttonGenerisiGrafik.TabIndex = 0;
            this.buttonGenerisiGrafik.Text = "Generiši statistike";
            this.buttonGenerisiGrafik.UseVisualStyleBackColor = false;
            this.buttonGenerisiGrafik.Click += new System.EventHandler(this.buttonGenerisiGrafik_Click);
            // 
            // listBoxStatistike
            // 
            this.listBoxStatistike.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.listBoxStatistike.FormattingEnabled = true;
            this.listBoxStatistike.ItemHeight = 15;
            this.listBoxStatistike.Location = new System.Drawing.Point(15, 55);
            this.listBoxStatistike.Name = "listBoxStatistike";
            this.listBoxStatistike.Size = new System.Drawing.Size(300, 379);
            this.listBoxStatistike.TabIndex = 1;
            // 
            // textBoxGrafik
            // 
            this.textBoxGrafik.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.textBoxGrafik.Font = new System.Drawing.Font("Courier New", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.textBoxGrafik.Location = new System.Drawing.Point(330, 55);
            this.textBoxGrafik.Multiline = true;
            this.textBoxGrafik.Name = "textBoxGrafik";
            this.textBoxGrafik.ReadOnly = true;
            this.textBoxGrafik.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.textBoxGrafik.Size = new System.Drawing.Size(540, 379);
            this.textBoxGrafik.TabIndex = 2;
            // 
            // buttonZatvori
            // 
            this.buttonZatvori.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonZatvori.Location = new System.Drawing.Point(825, 530);
            this.buttonZatvori.Name = "buttonZatvori";
            this.buttonZatvori.Size = new System.Drawing.Size(100, 30);
            this.buttonZatvori.TabIndex = 1;
            this.buttonZatvori.Text = "Zatvori";
            this.buttonZatvori.UseVisualStyleBackColor = true;
            this.buttonZatvori.Click += new System.EventHandler(this.buttonZatvori_Click);
            // 
            // FormIzvestaji
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(937, 572);
            this.Controls.Add(this.buttonZatvori);
            this.Controls.Add(this.tabControlIzvestaji);
            this.MinimumSize = new System.Drawing.Size(800, 600);
            this.Name = "FormIzvestaji";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Izveštaji";
            this.Load += new System.EventHandler(this.FormIzvestaji_Load);
            this.tabControlIzvestaji.ResumeLayout(false);
            this.tabPageRezervacije.ResumeLayout(false);
            this.tabPageRezervacije.PerformLayout();
            this.tabPageStatistike.ResumeLayout(false);
            this.tabPageStatistike.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewIzvestaj)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private TabControl tabControlIzvestaji;
        private TabPage tabPageRezervacije;
        private TabPage tabPageStatistike;
        private Label labelDatumOd;
        private DateTimePicker dateTimePickerOd;
        private Label labelDatumDo;
        private DateTimePicker dateTimePickerDo;
        private Button buttonGenerisjIzvestaj;
        private DataGridView dataGridViewIzvestaj;
        private Label labelUkupno;
        private Button buttonGenerisiGrafik;
        private ListBox listBoxStatistike;
        private Button buttonZatvori;
        private TextBox textBoxGrafik;
    }
}
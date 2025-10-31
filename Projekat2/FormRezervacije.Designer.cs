namespace Projekat2
{
    partial class FormRezervacije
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
            this.dataGridViewRezervacije = new System.Windows.Forms.DataGridView();
            this.buttonIzmeni = new System.Windows.Forms.Button();
            this.buttonObrisi = new System.Windows.Forms.Button();
            this.buttonOsvezi = new System.Windows.Forms.Button();
            this.buttonZatvori = new System.Windows.Forms.Button();
            this.labelFilter = new System.Windows.Forms.Label();
            this.dateTimePickerOd = new System.Windows.Forms.DateTimePicker();
            this.dateTimePickerDo = new System.Windows.Forms.DateTimePicker();
            this.labelOd = new System.Windows.Forms.Label();
            this.labelDo = new System.Windows.Forms.Label();
            this.checkBoxDatumFilter = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRezervacije)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewRezervacije
            // 
            this.dataGridViewRezervacije.AllowUserToAddRows = false;
            this.dataGridViewRezervacije.AllowUserToDeleteRows = false;
            this.dataGridViewRezervacije.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewRezervacije.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewRezervacije.Location = new System.Drawing.Point(12, 80);
            this.dataGridViewRezervacije.MultiSelect = false;
            this.dataGridViewRezervacije.Name = "dataGridViewRezervacije";
            this.dataGridViewRezervacije.ReadOnly = true;
            this.dataGridViewRezervacije.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridViewRezervacije.Size = new System.Drawing.Size(960, 400);
            this.dataGridViewRezervacije.TabIndex = 0;
            // 
            // checkBoxDatumFilter
            // 
            this.checkBoxDatumFilter.AutoSize = true;
            this.checkBoxDatumFilter.Location = new System.Drawing.Point(12, 15);
            this.checkBoxDatumFilter.Name = "checkBoxDatumFilter";
            this.checkBoxDatumFilter.Size = new System.Drawing.Size(115, 19);
            this.checkBoxDatumFilter.TabIndex = 1;
            this.checkBoxDatumFilter.Text = "Filtriraj po datumu";
            this.checkBoxDatumFilter.UseVisualStyleBackColor = true;
            this.checkBoxDatumFilter.CheckedChanged += new System.EventHandler(this.checkBoxDatumFilter_CheckedChanged);
            // 
            // labelOd
            // 
            this.labelOd.AutoSize = true;
            this.labelOd.Location = new System.Drawing.Point(150, 16);
            this.labelOd.Name = "labelOd";
            this.labelOd.Size = new System.Drawing.Size(21, 15);
            this.labelOd.TabIndex = 2;
            this.labelOd.Text = "Od:";
            // 
            // dateTimePickerOd
            // 
            this.dateTimePickerOd.CustomFormat = "dd.MM.yyyy";
            this.dateTimePickerOd.Enabled = false;
            this.dateTimePickerOd.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerOd.Location = new System.Drawing.Point(177, 12);
            this.dateTimePickerOd.Name = "dateTimePickerOd";
            this.dateTimePickerOd.Size = new System.Drawing.Size(100, 23);
            this.dateTimePickerOd.TabIndex = 3;
            this.dateTimePickerOd.ValueChanged += new System.EventHandler(this.dateTimePickerOd_ValueChanged);
            // 
            // labelDo
            // 
            this.labelDo.AutoSize = true;
            this.labelDo.Location = new System.Drawing.Point(290, 16);
            this.labelDo.Name = "labelDo";
            this.labelDo.Size = new System.Drawing.Size(21, 15);
            this.labelDo.TabIndex = 4;
            this.labelDo.Text = "Do:";
            // 
            // dateTimePickerDo
            // 
            this.dateTimePickerDo.CustomFormat = "dd.MM.yyyy";
            this.dateTimePickerDo.Enabled = false;
            this.dateTimePickerDo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePickerDo.Location = new System.Drawing.Point(317, 12);
            this.dateTimePickerDo.Name = "dateTimePickerDo";
            this.dateTimePickerDo.Size = new System.Drawing.Size(100, 23);
            this.dateTimePickerDo.TabIndex = 5;
            this.dateTimePickerDo.ValueChanged += new System.EventHandler(this.dateTimePickerDo_ValueChanged);
            // 
            // buttonIzmeni
            // 
            this.buttonIzmeni.BackColor = System.Drawing.Color.LightBlue;
            this.buttonIzmeni.Location = new System.Drawing.Point(12, 500);
            this.buttonIzmeni.Name = "buttonIzmeni";
            this.buttonIzmeni.Size = new System.Drawing.Size(100, 30);
            this.buttonIzmeni.TabIndex = 6;
            this.buttonIzmeni.Text = "Izmeni";
            this.buttonIzmeni.UseVisualStyleBackColor = false;
            this.buttonIzmeni.Click += new System.EventHandler(this.buttonIzmeni_Click);
            // 
            // buttonObrisi
            // 
            this.buttonObrisi.BackColor = System.Drawing.Color.LightCoral;
            this.buttonObrisi.Location = new System.Drawing.Point(130, 500);
            this.buttonObrisi.Name = "buttonObrisi";
            this.buttonObrisi.Size = new System.Drawing.Size(100, 30);
            this.buttonObrisi.TabIndex = 7;
            this.buttonObrisi.Text = "Obriši";
            this.buttonObrisi.UseVisualStyleBackColor = false;
            this.buttonObrisi.Click += new System.EventHandler(this.buttonObrisi_Click);
            // 
            // buttonOsvezi
            // 
            this.buttonOsvezi.Location = new System.Drawing.Point(760, 500);
            this.buttonOsvezi.Name = "buttonOsvezi";
            this.buttonOsvezi.Size = new System.Drawing.Size(100, 30);
            this.buttonOsvezi.TabIndex = 8;
            this.buttonOsvezi.Text = "Osveži";
            this.buttonOsvezi.UseVisualStyleBackColor = true;
            this.buttonOsvezi.Click += new System.EventHandler(this.buttonOsvezi_Click);
            // 
            // buttonZatvori
            // 
            this.buttonZatvori.Location = new System.Drawing.Point(872, 500);
            this.buttonZatvori.Name = "buttonZatvori";
            this.buttonZatvori.Size = new System.Drawing.Size(100, 30);
            this.buttonZatvori.TabIndex = 9;
            this.buttonZatvori.Text = "Zatvori";
            this.buttonZatvori.UseVisualStyleBackColor = true;
            this.buttonZatvori.Click += new System.EventHandler(this.buttonZatvori_Click);
            // 
            // FormRezervacije
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 561);
            this.Controls.Add(this.buttonZatvori);
            this.Controls.Add(this.buttonOsvezi);
            this.Controls.Add(this.buttonObrisi);
            this.Controls.Add(this.buttonIzmeni);
            this.Controls.Add(this.dateTimePickerDo);
            this.Controls.Add(this.labelDo);
            this.Controls.Add(this.dateTimePickerOd);
            this.Controls.Add(this.labelOd);
            this.Controls.Add(this.checkBoxDatumFilter);
            this.Controls.Add(this.dataGridViewRezervacije);
            this.Name = "FormRezervacije";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rezervacije";
            this.Load += new System.EventHandler(this.FormRezervacije_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewRezervacije)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DataGridView dataGridViewRezervacije;
        private Button buttonIzmeni;
        private Button buttonObrisi;
        private Button buttonOsvezi;
        private Button buttonZatvori;
        private Label labelFilter;
        private DateTimePicker dateTimePickerOd;
        private DateTimePicker dateTimePickerDo;
        private Label labelOd;
        private Label labelDo;
        private CheckBox checkBoxDatumFilter;
    }
}
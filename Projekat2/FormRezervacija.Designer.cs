namespace Projekat2
{
    partial class FormRezervacija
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
            labelVozilo = new Label();
            labelCena = new Label();
            labelKlijent = new Label();
            comboBoxKlijent = new ComboBox();
            labelPocetak = new Label();
            dateTimePickerPocetak = new DateTimePicker();
            labelKraj = new Label();
            dateTimePickerKraj = new DateTimePicker();
            labelUkupnaCena = new Label();
            buttonSacuvaj = new Button();
            buttonOtkazi = new Button();
            buttonNoviKlijent = new Button();
            SuspendLayout();
            // 
            // labelVozilo
            // 
            labelVozilo.AutoSize = true;
            labelVozilo.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold);
            labelVozilo.Location = new Point(14, 20);
            labelVozilo.Name = "labelVozilo";
            labelVozilo.Size = new Size(67, 25);
            labelVozilo.TabIndex = 0;
            labelVozilo.Text = "Vozilo";
            // 
            // labelCena
            // 
            labelCena.AutoSize = true;
            labelCena.Location = new Point(14, 60);
            labelCena.Name = "labelCena";
            labelCena.Size = new Size(102, 20);
            labelCena.TabIndex = 1;
            labelCena.Text = "Cena po satu: ";
            // 
            // labelKlijent
            // 
            labelKlijent.AutoSize = true;
            labelKlijent.Location = new Point(14, 113);
            labelKlijent.Name = "labelKlijent";
            labelKlijent.Size = new Size(54, 20);
            labelKlijent.TabIndex = 2;
            labelKlijent.Text = "Klijent:";
            // 
            // comboBoxKlijent
            // 
            comboBoxKlijent.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxKlijent.FormattingEnabled = true;
            comboBoxKlijent.Location = new Point(14, 137);
            comboBoxKlijent.Margin = new Padding(3, 4, 3, 4);
            comboBoxKlijent.Name = "comboBoxKlijent";
            comboBoxKlijent.Size = new Size(285, 28);
            comboBoxKlijent.TabIndex = 3;
            // 
            // labelPocetak
            // 
            labelPocetak.AutoSize = true;
            labelPocetak.Location = new Point(14, 193);
            labelPocetak.Name = "labelPocetak";
            labelPocetak.Size = new Size(119, 20);
            labelPocetak.TabIndex = 4;
            labelPocetak.Text = "Pocetak iznajme:";
            // 
            // dateTimePickerPocetak
            // 
            dateTimePickerPocetak.CustomFormat = "dd.MM.yyyy HH:mm";
            dateTimePickerPocetak.Format = DateTimePickerFormat.Custom;
            dateTimePickerPocetak.Location = new Point(14, 217);
            dateTimePickerPocetak.Margin = new Padding(3, 4, 3, 4);
            dateTimePickerPocetak.Name = "dateTimePickerPocetak";
            dateTimePickerPocetak.Size = new Size(171, 27);
            dateTimePickerPocetak.TabIndex = 5;
            dateTimePickerPocetak.ValueChanged += dateTimePickerPocetak_ValueChanged;
            // 
            // labelKraj
            // 
            labelKraj.AutoSize = true;
            labelKraj.Location = new Point(14, 273);
            labelKraj.Name = "labelKraj";
            labelKraj.Size = new Size(94, 20);
            labelKraj.TabIndex = 6;
            labelKraj.Text = "Kraj iznajme:";
            // 
            // dateTimePickerKraj
            // 
            dateTimePickerKraj.CustomFormat = "dd.MM.yyyy HH:mm";
            dateTimePickerKraj.Format = DateTimePickerFormat.Custom;
            dateTimePickerKraj.Location = new Point(14, 297);
            dateTimePickerKraj.Margin = new Padding(3, 4, 3, 4);
            dateTimePickerKraj.Name = "dateTimePickerKraj";
            dateTimePickerKraj.Size = new Size(171, 27);
            dateTimePickerKraj.TabIndex = 7;
            dateTimePickerKraj.ValueChanged += dateTimePickerKraj_ValueChanged;
            // 
            // labelUkupnaCena
            // 
            labelUkupnaCena.AutoSize = true;
            labelUkupnaCena.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelUkupnaCena.ForeColor = Color.DarkGreen;
            labelUkupnaCena.Location = new Point(14, 353);
            labelUkupnaCena.Name = "labelUkupnaCena";
            labelUkupnaCena.Size = new Size(134, 28);
            labelUkupnaCena.TabIndex = 8;
            labelUkupnaCena.Text = "Ukupna cena";
            // 
            // buttonSacuvaj
            // 
            buttonSacuvaj.BackColor = Color.LightGreen;
            buttonSacuvaj.Location = new Point(14, 413);
            buttonSacuvaj.Margin = new Padding(3, 4, 3, 4);
            buttonSacuvaj.Name = "buttonSacuvaj";
            buttonSacuvaj.Size = new Size(114, 40);
            buttonSacuvaj.TabIndex = 9;
            buttonSacuvaj.Text = "Sacuvaj";
            buttonSacuvaj.UseVisualStyleBackColor = false;
            buttonSacuvaj.Click += buttonSacuvaj_Click;
            // 
            // buttonOtkazi
            // 
            buttonOtkazi.BackColor = Color.LightCoral;
            buttonOtkazi.Location = new Point(149, 413);
            buttonOtkazi.Margin = new Padding(3, 4, 3, 4);
            buttonOtkazi.Name = "buttonOtkazi";
            buttonOtkazi.Size = new Size(114, 40);
            buttonOtkazi.TabIndex = 10;
            buttonOtkazi.Text = "Otkaži";
            buttonOtkazi.UseVisualStyleBackColor = false;
            buttonOtkazi.Click += buttonOtkazi_Click;
            // 
            // buttonNoviKlijent
            // 
            buttonNoviKlijent.Location = new Point(306, 137);
            buttonNoviKlijent.Margin = new Padding(3, 4, 3, 4);
            buttonNoviKlijent.Name = "buttonNoviKlijent";
            buttonNoviKlijent.Size = new Size(91, 31);
            buttonNoviKlijent.TabIndex = 11;
            buttonNoviKlijent.Text = "Novi klijent";
            buttonNoviKlijent.UseVisualStyleBackColor = true;
            buttonNoviKlijent.Click += buttonNoviKlijent_Click;
            // 
            // FormRezervacija
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(439, 481);
            Controls.Add(buttonNoviKlijent);
            Controls.Add(buttonOtkazi);
            Controls.Add(buttonSacuvaj);
            Controls.Add(labelUkupnaCena);
            Controls.Add(dateTimePickerKraj);
            Controls.Add(labelKraj);
            Controls.Add(dateTimePickerPocetak);
            Controls.Add(labelPocetak);
            Controls.Add(comboBoxKlijent);
            Controls.Add(labelKlijent);
            Controls.Add(labelCena);
            Controls.Add(labelVozilo);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormRezervacija";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Nova rezervacija";
            Load += FormRezervacija_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label labelVozilo;
        private Label labelCena;
        private Label labelKlijent;
        private ComboBox comboBoxKlijent;
        private Label labelPocetak;
        private DateTimePicker dateTimePickerPocetak;
        private Label labelKraj;
        private DateTimePicker dateTimePickerKraj;
        private Label labelUkupnaCena;
        private Button buttonSacuvaj;
        private Button buttonOtkazi;
        private Button buttonNoviKlijent;
    }
}
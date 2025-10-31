namespace Projekat2
{
    partial class FormKlijent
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
            labelIme = new Label();
            textBoxIme = new TextBox();
            labelPrezime = new Label();
            textBoxPrezime = new TextBox();
            labelAdresa = new Label();
            textBoxAdresa = new TextBox();
            labelTelefon = new Label();
            textBoxTelefon = new TextBox();
            labelVozackaKategorija = new Label();
            comboBoxVozackaKategorija = new ComboBox();
            buttonSacuvaj = new Button();
            buttonOtkazi = new Button();
            SuspendLayout();
            // 
            // labelIme
            // 
            labelIme.AutoSize = true;
            labelIme.Location = new Point(14, 20);
            labelIme.Name = "labelIme";
            labelIme.Size = new Size(37, 20);
            labelIme.TabIndex = 0;
            labelIme.Text = "Ime:";
            // 
            // textBoxIme
            // 
            textBoxIme.Location = new Point(14, 44);
            textBoxIme.Margin = new Padding(3, 4, 3, 4);
            textBoxIme.Name = "textBoxIme";
            textBoxIme.Size = new Size(228, 27);
            textBoxIme.TabIndex = 1;
            // 
            // labelPrezime
            // 
            labelPrezime.AutoSize = true;
            labelPrezime.Location = new Point(14, 87);
            labelPrezime.Name = "labelPrezime";
            labelPrezime.Size = new Size(65, 20);
            labelPrezime.TabIndex = 2;
            labelPrezime.Text = "Prezime:";
            // 
            // textBoxPrezime
            // 
            textBoxPrezime.Location = new Point(14, 111);
            textBoxPrezime.Margin = new Padding(3, 4, 3, 4);
            textBoxPrezime.Name = "textBoxPrezime";
            textBoxPrezime.Size = new Size(228, 27);
            textBoxPrezime.TabIndex = 3;
            // 
            // labelAdresa
            // 
            labelAdresa.AutoSize = true;
            labelAdresa.Location = new Point(14, 153);
            labelAdresa.Name = "labelAdresa";
            labelAdresa.Size = new Size(58, 20);
            labelAdresa.TabIndex = 4;
            labelAdresa.Text = "Adresa:";
            // 
            // textBoxAdresa
            // 
            textBoxAdresa.Location = new Point(14, 177);
            textBoxAdresa.Margin = new Padding(3, 4, 3, 4);
            textBoxAdresa.Name = "textBoxAdresa";
            textBoxAdresa.Size = new Size(342, 27);
            textBoxAdresa.TabIndex = 5;
            // 
            // labelTelefon
            // 
            labelTelefon.AutoSize = true;
            labelTelefon.Location = new Point(14, 220);
            labelTelefon.Name = "labelTelefon";
            labelTelefon.Size = new Size(61, 20);
            labelTelefon.TabIndex = 6;
            labelTelefon.Text = "Telefon:";
            // 
            // textBoxTelefon
            // 
            textBoxTelefon.Location = new Point(14, 244);
            textBoxTelefon.Margin = new Padding(3, 4, 3, 4);
            textBoxTelefon.Name = "textBoxTelefon";
            textBoxTelefon.Size = new Size(171, 27);
            textBoxTelefon.TabIndex = 7;
            // 
            // labelVozackaKategorija
            // 
            labelVozackaKategorija.AutoSize = true;
            labelVozackaKategorija.Location = new Point(14, 287);
            labelVozackaKategorija.Name = "labelVozackaKategorija";
            labelVozackaKategorija.Size = new Size(137, 20);
            labelVozackaKategorija.TabIndex = 8;
            labelVozackaKategorija.Text = "Vozacka kategorija:";
            // 
            // comboBoxVozackaKategorija
            // 
            comboBoxVozackaKategorija.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxVozackaKategorija.FormattingEnabled = true;
            comboBoxVozackaKategorija.Items.AddRange(new object[] { "A", "B", "C", "D", "AM", "A1", "A2", "B1", "BE", "C1", "C1E", "CE", "D1", "D1E", "DE" });
            comboBoxVozackaKategorija.Location = new Point(14, 311);
            comboBoxVozackaKategorija.Margin = new Padding(3, 4, 3, 4);
            comboBoxVozackaKategorija.Name = "comboBoxVozackaKategorija";
            comboBoxVozackaKategorija.Size = new Size(114, 28);
            comboBoxVozackaKategorija.TabIndex = 9;
            // 
            // buttonSacuvaj
            // 
            buttonSacuvaj.BackColor = Color.LightGreen;
            buttonSacuvaj.Location = new Point(14, 373);
            buttonSacuvaj.Margin = new Padding(3, 4, 3, 4);
            buttonSacuvaj.Name = "buttonSacuvaj";
            buttonSacuvaj.Size = new Size(114, 40);
            buttonSacuvaj.TabIndex = 10;
            buttonSacuvaj.Text = "Sacuvaj";
            buttonSacuvaj.UseVisualStyleBackColor = false;
            buttonSacuvaj.Click += buttonSacuvaj_Click;
            // 
            // buttonOtkazi
            // 
            buttonOtkazi.BackColor = Color.LightCoral;
            buttonOtkazi.Location = new Point(149, 373);
            buttonOtkazi.Margin = new Padding(3, 4, 3, 4);
            buttonOtkazi.Name = "buttonOtkazi";
            buttonOtkazi.Size = new Size(114, 40);
            buttonOtkazi.TabIndex = 11;
            buttonOtkazi.Text = "Otkaži";
            buttonOtkazi.UseVisualStyleBackColor = false;
            buttonOtkazi.Click += buttonOtkazi_Click;
            // 
            // FormKlijent
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 441);
            Controls.Add(buttonOtkazi);
            Controls.Add(buttonSacuvaj);
            Controls.Add(comboBoxVozackaKategorija);
            Controls.Add(labelVozackaKategorija);
            Controls.Add(textBoxTelefon);
            Controls.Add(labelTelefon);
            Controls.Add(textBoxAdresa);
            Controls.Add(labelAdresa);
            Controls.Add(textBoxPrezime);
            Controls.Add(labelPrezime);
            Controls.Add(textBoxIme);
            Controls.Add(labelIme);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormKlijent";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Novi klijent";
            Load += FormKlijent_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label labelIme;
        private TextBox textBoxIme;
        private Label labelPrezime;
        private TextBox textBoxPrezime;
        private Label labelAdresa;
        private TextBox textBoxAdresa;
        private Label labelTelefon;
        private TextBox textBoxTelefon;
        private Label labelVozackaKategorija;
        private ComboBox comboBoxVozackaKategorija;
        private Button buttonSacuvaj;
        private Button buttonOtkazi;
    }
}
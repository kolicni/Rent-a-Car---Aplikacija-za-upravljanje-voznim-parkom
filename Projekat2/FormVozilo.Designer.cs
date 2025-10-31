namespace Projekat2
{
    partial class FormVozilo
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
            labelNaziv = new Label();
            textBoxNaziv = new TextBox();
            labelMarka = new Label();
            textBoxMarka = new TextBox();
            labelModel = new Label();
            textBoxModel = new TextBox();
            labelGodina = new Label();
            textBoxGodina = new TextBox();
            labelCena = new Label();
            textBoxCena = new TextBox();
            labelKategorija = new Label();
            comboBoxKategorija = new ComboBox();
            buttonSacuvaj = new Button();
            buttonOtkazi = new Button();
            SuspendLayout();
            // 
            // labelNaziv
            // 
            labelNaziv.AutoSize = true;
            labelNaziv.Location = new Point(14, 20);
            labelNaziv.Name = "labelNaziv";
            labelNaziv.Size = new Size(46, 20);
            labelNaziv.TabIndex = 0;
            labelNaziv.Text = "Naziv";
            // 
            // textBoxNaziv
            // 
            textBoxNaziv.Location = new Point(14, 44);
            textBoxNaziv.Margin = new Padding(3, 4, 3, 4);
            textBoxNaziv.Name = "textBoxNaziv";
            textBoxNaziv.Size = new Size(285, 27);
            textBoxNaziv.TabIndex = 1;
            // 
            // labelMarka
            // 
            labelMarka.AutoSize = true;
            labelMarka.Location = new Point(14, 87);
            labelMarka.Name = "labelMarka";
            labelMarka.Size = new Size(50, 20);
            labelMarka.TabIndex = 2;
            labelMarka.Text = "Marka";
            // 
            // textBoxMarka
            // 
            textBoxMarka.Location = new Point(14, 111);
            textBoxMarka.Margin = new Padding(3, 4, 3, 4);
            textBoxMarka.Name = "textBoxMarka";
            textBoxMarka.Size = new Size(171, 27);
            textBoxMarka.TabIndex = 3;
            // 
            // labelModel
            // 
            labelModel.AutoSize = true;
            labelModel.Location = new Point(206, 87);
            labelModel.Name = "labelModel";
            labelModel.Size = new Size(52, 20);
            labelModel.TabIndex = 4;
            labelModel.Text = "Model";
            // 
            // textBoxModel
            // 
            textBoxModel.Location = new Point(206, 111);
            textBoxModel.Margin = new Padding(3, 4, 3, 4);
            textBoxModel.Name = "textBoxModel";
            textBoxModel.Size = new Size(171, 27);
            textBoxModel.TabIndex = 5;
            // 
            // labelGodina
            // 
            labelGodina.AutoSize = true;
            labelGodina.Location = new Point(14, 153);
            labelGodina.Name = "labelGodina";
            labelGodina.Size = new Size(140, 20);
            labelGodina.TabIndex = 6;
            labelGodina.Text = "Godina proizvodnje";
            // 
            // textBoxGodina
            // 
            textBoxGodina.Location = new Point(14, 177);
            textBoxGodina.Margin = new Padding(3, 4, 3, 4);
            textBoxGodina.Name = "textBoxGodina";
            textBoxGodina.Size = new Size(91, 27);
            textBoxGodina.TabIndex = 7;
            // 
            // labelCena
            // 
            labelCena.AutoSize = true;
            labelCena.Location = new Point(126, 153);
            labelCena.Name = "labelCena";
            labelCena.Size = new Size(95, 20);
            labelCena.TabIndex = 8;
            labelCena.Text = "Cena po satu";
            // 
            // textBoxCena
            // 
            textBoxCena.Location = new Point(126, 177);
            textBoxCena.Margin = new Padding(3, 4, 3, 4);
            textBoxCena.Name = "textBoxCena";
            textBoxCena.Size = new Size(114, 27);
            textBoxCena.TabIndex = 9;
            // 
            // labelKategorija
            // 
            labelKategorija.AutoSize = true;
            labelKategorija.Location = new Point(14, 220);
            labelKategorija.Name = "labelKategorija";
            labelKategorija.Size = new Size(78, 20);
            labelKategorija.TabIndex = 10;
            labelKategorija.Text = "Kategorija";
            // 
            // comboBoxKategorija
            // 
            comboBoxKategorija.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxKategorija.FormattingEnabled = true;
            comboBoxKategorija.Location = new Point(14, 244);
            comboBoxKategorija.Margin = new Padding(3, 4, 3, 4);
            comboBoxKategorija.Name = "comboBoxKategorija";
            comboBoxKategorija.Size = new Size(228, 28);
            comboBoxKategorija.TabIndex = 11;
            // 
            // buttonSacuvaj
            // 
            buttonSacuvaj.BackColor = Color.LightGreen;
            buttonSacuvaj.Location = new Point(14, 307);
            buttonSacuvaj.Margin = new Padding(3, 4, 3, 4);
            buttonSacuvaj.Name = "buttonSacuvaj";
            buttonSacuvaj.Size = new Size(114, 40);
            buttonSacuvaj.TabIndex = 12;
            buttonSacuvaj.Text = "Sacuvaj";
            buttonSacuvaj.UseVisualStyleBackColor = false;
            buttonSacuvaj.Click += buttonSacuvaj_Click;
            // 
            // buttonOtkazi
            // 
            buttonOtkazi.BackColor = Color.LightCoral;
            buttonOtkazi.Location = new Point(149, 307);
            buttonOtkazi.Margin = new Padding(3, 4, 3, 4);
            buttonOtkazi.Name = "buttonOtkazi";
            buttonOtkazi.Size = new Size(114, 40);
            buttonOtkazi.TabIndex = 13;
            buttonOtkazi.Text = "Otkaži";
            buttonOtkazi.UseVisualStyleBackColor = false;
            buttonOtkazi.Click += buttonOtkazi_Click;
            // 
            // FormVozilo
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(405, 375);
            Controls.Add(buttonOtkazi);
            Controls.Add(buttonSacuvaj);
            Controls.Add(comboBoxKategorija);
            Controls.Add(labelKategorija);
            Controls.Add(textBoxCena);
            Controls.Add(labelCena);
            Controls.Add(textBoxGodina);
            Controls.Add(labelGodina);
            Controls.Add(textBoxModel);
            Controls.Add(labelModel);
            Controls.Add(textBoxMarka);
            Controls.Add(labelMarka);
            Controls.Add(textBoxNaziv);
            Controls.Add(labelNaziv);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormVozilo";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Novo vozilo";
            Load += FormVozilo_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label labelNaziv;
        private TextBox textBoxNaziv;
        private Label labelMarka;
        private TextBox textBoxMarka;
        private Label labelModel;
        private TextBox textBoxModel;
        private Label labelGodina;
        private TextBox textBoxGodina;
        private Label labelCena;
        private TextBox textBoxCena;
        private Label labelKategorija;
        private ComboBox comboBoxKategorija;
        private Button buttonSacuvaj;
        private Button buttonOtkazi;
    }
}
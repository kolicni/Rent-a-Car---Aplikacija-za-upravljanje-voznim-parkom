namespace Projekat2
{
    partial class FormKategorija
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
            labelOpis = new Label();
            textBoxOpis = new TextBox();
            buttonSacuvaj = new Button();
            buttonOtkazi = new Button();
            SuspendLayout();
            // 
            // labelNaziv
            // 
            labelNaziv.AutoSize = true;
            labelNaziv.Location = new Point(14, 20);
            labelNaziv.Name = "labelNaziv";
            labelNaziv.Size = new Size(49, 20);
            labelNaziv.TabIndex = 0;
            labelNaziv.Text = "Naziv:";
            // 
            // textBoxNaziv
            // 
            textBoxNaziv.Location = new Point(14, 44);
            textBoxNaziv.Margin = new Padding(3, 4, 3, 4);
            textBoxNaziv.Name = "textBoxNaziv";
            textBoxNaziv.Size = new Size(342, 27);
            textBoxNaziv.TabIndex = 1;
            // 
            // labelOpis
            // 
            labelOpis.AutoSize = true;
            labelOpis.Location = new Point(14, 93);
            labelOpis.Name = "labelOpis";
            labelOpis.Size = new Size(42, 20);
            labelOpis.TabIndex = 2;
            labelOpis.Text = "Opis:";
            // 
            // textBoxOpis
            // 
            textBoxOpis.Location = new Point(14, 117);
            textBoxOpis.Margin = new Padding(3, 4, 3, 4);
            textBoxOpis.Multiline = true;
            textBoxOpis.Name = "textBoxOpis";
            textBoxOpis.ScrollBars = ScrollBars.Vertical;
            textBoxOpis.Size = new Size(342, 132);
            textBoxOpis.TabIndex = 3;
            // 
            // buttonSacuvaj
            // 
            buttonSacuvaj.BackColor = Color.LightGreen;
            buttonSacuvaj.Location = new Point(14, 280);
            buttonSacuvaj.Margin = new Padding(3, 4, 3, 4);
            buttonSacuvaj.Name = "buttonSacuvaj";
            buttonSacuvaj.Size = new Size(114, 40);
            buttonSacuvaj.TabIndex = 4;
            buttonSacuvaj.Text = "Sacuvaj";
            buttonSacuvaj.UseVisualStyleBackColor = false;
            buttonSacuvaj.Click += buttonSacuvaj_Click;
            // 
            // buttonOtkazi
            // 
            buttonOtkazi.BackColor = Color.LightCoral;
            buttonOtkazi.Location = new Point(149, 280);
            buttonOtkazi.Margin = new Padding(3, 4, 3, 4);
            buttonOtkazi.Name = "buttonOtkazi";
            buttonOtkazi.Size = new Size(114, 40);
            buttonOtkazi.TabIndex = 5;
            buttonOtkazi.Text = "Otkaži";
            buttonOtkazi.UseVisualStyleBackColor = false;
            buttonOtkazi.Click += buttonOtkazi_Click;
            // 
            // FormKategorija
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(382, 348);
            Controls.Add(buttonOtkazi);
            Controls.Add(buttonSacuvaj);
            Controls.Add(textBoxOpis);
            Controls.Add(labelOpis);
            Controls.Add(textBoxNaziv);
            Controls.Add(labelNaziv);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormKategorija";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Nova kategorija";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label labelNaziv;
        private TextBox textBoxNaziv;
        private Label labelOpis;
        private TextBox textBoxOpis;
        private Button buttonSacuvaj;
        private Button buttonOtkazi;
    }
}
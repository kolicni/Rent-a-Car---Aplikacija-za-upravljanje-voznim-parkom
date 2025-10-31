using Projekat2.Data;
using Projekat2.Models;

namespace Projekat2
{
    public partial class FormKategorija : Form
    {
        public FormKategorija()
        {
            InitializeComponent();
        }

        private void buttonSacuvaj_Click(object sender, EventArgs e)
        {
            // Validacija unosa
            if (string.IsNullOrWhiteSpace(textBoxNaziv.Text))
            {
                MessageBox.Show("Molim unesite naziv kategorije.", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxNaziv.Focus();
                return;
            }

            // Kreiranje nove kategorije
            var kategorija = new Kategorija
            {
                Naziv = textBoxNaziv.Text.Trim(),
                Opis = textBoxOpis.Text.Trim()
            };

            if (Baza.DodajKategoriju(kategorija))
            {
                MessageBox.Show("Kategorija je uspešno dodana!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void buttonOtkazi_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
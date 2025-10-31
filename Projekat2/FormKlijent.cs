using Projekat2.Data;
using Projekat2.Models;

namespace Projekat2
{
    public partial class FormKlijent : Form
    {
        public FormKlijent()
        {
            InitializeComponent();
        }

        private void FormKlijent_Load(object sender, EventArgs e)
        {
            // Postavi default voza?ku kategoriju
            comboBoxVozackaKategorija.SelectedIndex = 1; // B kategorija
        }

        private void buttonSacuvaj_Click(object sender, EventArgs e)
        {
            // Validacija unosa
            if (string.IsNullOrWhiteSpace(textBoxIme.Text))
            {
                MessageBox.Show("Molim unesite ime klijenta.", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxIme.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxPrezime.Text))
            {
                MessageBox.Show("Molim unesite prezime klijenta.", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxPrezime.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxTelefon.Text))
            {
                MessageBox.Show("Molim unesite telefon klijenta.", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxTelefon.Focus();
                return;
            }

            if (comboBoxVozackaKategorija.SelectedItem == null)
            {
                MessageBox.Show("Molim izaberite voza?ku kategoriju.", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kreiranje novog klijenta
            var klijent = new Klijent
            {
                Ime = textBoxIme.Text.Trim(),
                Prezime = textBoxPrezime.Text.Trim(),
                Adresa = textBoxAdresa.Text.Trim(),
                Telefon = textBoxTelefon.Text.Trim(),
                VozackaKategorija = comboBoxVozackaKategorija.SelectedItem.ToString() ?? ""
            };

            if (Baza.DodajKlijenta(klijent))
            {
                MessageBox.Show("Klijent je uspešno dodat!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Greška pri dodavanju klijenta.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonOtkazi_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
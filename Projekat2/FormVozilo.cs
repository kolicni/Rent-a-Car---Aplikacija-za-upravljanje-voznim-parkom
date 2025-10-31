using Projekat2.Data;
using Projekat2.Models;

namespace Projekat2
{
    public partial class FormVozilo : Form
    {
        private List<Kategorija> kategorije;

        public FormVozilo()
        {
            InitializeComponent();
            kategorije = new List<Kategorija>();
        }

        private void FormVozilo_Load(object sender, EventArgs e)
        {
            UcitajKategorije();
        }

        private void UcitajKategorije()
        {
            kategorije = Baza.UcitajKategorije();
            comboBoxKategorija.DataSource = kategorije;
            comboBoxKategorija.DisplayMember = "Naziv";
            comboBoxKategorija.ValueMember = "IdKategorije";

            if (kategorije.Count == 0)
            {
                MessageBox.Show("Nema dostupnih kategorija. Molim dodajte kategoriju pre dodavanja vozila.",
                    "Informacija", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonSacuvaj_Click(object sender, EventArgs e)
        {
            // Validacija unosa
            if (comboBoxKategorija.SelectedItem == null)
            {
                MessageBox.Show("Molim izaberite kategoriju vozila.", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxNaziv.Text))
            {
                MessageBox.Show("Molim unesite naziv vozila.", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxNaziv.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxMarka.Text))
            {
                MessageBox.Show("Molim unesite marku vozila.", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxMarka.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBoxModel.Text))
            {
                MessageBox.Show("Molim unesite model vozila.", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxModel.Focus();
                return;
            }

            if (!int.TryParse(textBoxGodina.Text, out int godina) || godina < 1980 || godina > DateTime.Now.Year + 1)
            {
                MessageBox.Show("Molim unesite validnu godinu proizvodnje.", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxGodina.Focus();
                return;
            }

            if (!decimal.TryParse(textBoxCena.Text, out decimal cena) || cena <= 0)
            {
                MessageBox.Show("Molim unesite validnu cenu po satu.", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxCena.Focus();
                return;
            }

            // Kreiranje novog vozila
            var vozilo = new Vozilo
            {
                IdKategorije = ((Kategorija)comboBoxKategorija.SelectedItem).IdKategorije,
                Naziv = textBoxNaziv.Text.Trim(),
                Marka = textBoxMarka.Text.Trim(),
                Model = textBoxModel.Text.Trim(),
                GodinaProizvodnje = godina,
                CenaPoSatu = cena
            };

            if (Baza.DodajVozilo(vozilo))
            {
                MessageBox.Show("Vozilo je uspešno dodato!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
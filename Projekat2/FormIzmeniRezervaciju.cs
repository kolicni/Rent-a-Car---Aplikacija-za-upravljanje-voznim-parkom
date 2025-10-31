using Projekat2.Data;
using Projekat2.Models;

namespace Projekat2
{
    public partial class FormIzmeniRezervaciju : Form
    {
        private Rezervacija rezervacija;
        private List<Klijent> klijenti;
        private List<Vozilo> vozila;

        public FormIzmeniRezervaciju(Rezervacija rezervacijaZaIzmenu)
        {
            InitializeComponent();
            rezervacija = rezervacijaZaIzmenu;
            klijenti = new List<Klijent>();
            vozila = new List<Vozilo>();
        }

        private void FormIzmeniRezervaciju_Load(object sender, EventArgs e)
        {
            UcitajVozila();
            UcitajKlijente();
            UcitajPodatke();
            IzracunajCenu();
        }

        private void UcitajVozila()
        {
            vozila = Baza.UcitajVozila();
            comboBoxVozilo.DataSource = vozila;
            comboBoxVozilo.DisplayMember = "ToString";
            comboBoxVozilo.ValueMember = "IdVozila";
        }

        private void UcitajKlijente()
        {
            klijenti = Baza.UcitajKlijente();
            comboBoxKlijent.DataSource = klijenti;
            comboBoxKlijent.DisplayMember = "ToString";
            comboBoxKlijent.ValueMember = "IdKlijenta";
        }

        private void UcitajPodatke()
        {
            // Postavi trenutne vrednosti
            comboBoxVozilo.SelectedValue = rezervacija.IdVozila;
            comboBoxKlijent.SelectedValue = rezervacija.IdKlijenta;
            dateTimePickerPocetak.Value = rezervacija.DatumVremePocetka;
            dateTimePickerKraj.Value = rezervacija.DatumVremeKraja;
        }

        private void IzracunajCenu()
        {
            if (comboBoxVozilo.SelectedItem is Vozilo selectedVozilo)
            {
                if (dateTimePickerKraj.Value <= dateTimePickerPocetak.Value)
                {
                    labelUkupnaCena.Text = "Ukupna cena: Neispravno vreme";
                    labelUkupnaCena.ForeColor = Color.Red;
                    return;
                }

                TimeSpan razlika = dateTimePickerKraj.Value - dateTimePickerPocetak.Value;
                double sati = razlika.TotalHours;
                decimal ukupnaCena = (decimal)sati * selectedVozilo.CenaPoSatu;

                labelUkupnaCena.Text = $"Ukupna cena: {ukupnaCena:C2} ({sati:F1}h)";
                labelUkupnaCena.ForeColor = Color.DarkGreen;
            }
        }

        private void comboBoxVozilo_SelectedIndexChanged(object sender, EventArgs e)
        {
            IzracunajCenu();
        }

        private void dateTimePickerPocetak_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePickerKraj.Value <= dateTimePickerPocetak.Value)
            {
                dateTimePickerKraj.Value = dateTimePickerPocetak.Value.AddHours(1);
            }
            IzracunajCenu();
        }

        private void dateTimePickerKraj_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePickerKraj.Value <= dateTimePickerPocetak.Value)
            {
                dateTimePickerKraj.Value = dateTimePickerPocetak.Value.AddHours(1);
            }
            IzracunajCenu();
        }

        private void buttonSacuvaj_Click(object sender, EventArgs e)
        {
            if (comboBoxVozilo.SelectedItem == null || comboBoxKlijent.SelectedItem == null)
            {
                MessageBox.Show("Molim izaberite vozilo i klijenta.", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dateTimePickerKraj.Value <= dateTimePickerPocetak.Value)
            {
                MessageBox.Show("Kraj rezervacije mora biti posle po?etka.", "Validacija", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedVozilo = (Vozilo)comboBoxVozilo.SelectedItem;
            
            // Proveri dostupnost vozila (ignoriši trenutnu rezervaciju)
            bool voziloSlobodno = Baza.DaLiJeVoziloSlojbodno(
                selectedVozilo.IdVozila, 
                dateTimePickerPocetak.Value, 
                dateTimePickerKraj.Value, 
                rezervacija.IdRezervacije
            );

            if (!voziloSlobodno)
            {
                // Prikaži postoje?e rezervacije za to vozilo
                var postojeceRezervacije = Baza.UcitajRezervacijeZaVozilo(selectedVozilo.IdVozila);
                var konfliktneRezervacije = postojeceRezervacije.Where(r => 
                    !(r.DatumVremeKraja <= dateTimePickerPocetak.Value || 
                      r.DatumVremePocetka >= dateTimePickerKraj.Value) &&
                    r.IdRezervacije != rezervacija.IdRezervacije) // Ignoriši trenutnu rezervaciju
                    .ToList();

                var message = "Vozilo nije dostupno u izabranom vremenskom periodu!\n\n";
                message += "Konfliktne rezervacije:\n";
                
                foreach (var rez in konfliktneRezervacije.Take(3)) // Prikaži maksimalno 3 konflikta
                {
                    message += $"• {rez.DatumVremePocetka:dd.MM.yyyy HH:mm} - {rez.DatumVremeKraja:dd.MM.yyyy HH:mm} ({rez.KlijentImePrezime})\n";
                }
                
                if (konfliktneRezervacije.Count > 3)
                {
                    message += $"... i još {konfliktneRezervacije.Count - 3} rezervacija";
                }

                MessageBox.Show(message, "Vozilo nije dostupno", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            TimeSpan razlika = dateTimePickerKraj.Value - dateTimePickerPocetak.Value;
            decimal ukupnaCena = (decimal)razlika.TotalHours * selectedVozilo.CenaPoSatu;

            // Ažuriraj podatke rezervacije
            rezervacija.IdVozila = selectedVozilo.IdVozila;
            rezervacija.IdKlijenta = ((Klijent)comboBoxKlijent.SelectedItem).IdKlijenta;
            rezervacija.DatumVremePocetka = dateTimePickerPocetak.Value;
            rezervacija.DatumVremeKraja = dateTimePickerKraj.Value;
            rezervacija.Cena = ukupnaCena;

            if (Baza.AzurirajRezervaciju(rezervacija))
            {
                MessageBox.Show("Rezervacija je uspešno izmenjena!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Greška pri izmeni rezervacije.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonOtkazi_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
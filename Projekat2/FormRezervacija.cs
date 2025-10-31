using Projekat2.Data;
using Projekat2.Models;

namespace Projekat2
{
    public partial class FormRezervacija : Form
    {
        private Vozilo selectedVozilo;
        private Rezervacija? existingRezervacija;

        public FormRezervacija(Vozilo vozilo, Rezervacija? rezervacija = null)
        {
            InitializeComponent();
            selectedVozilo = vozilo;
            existingRezervacija = rezervacija;
        }

        private void FormRezervacija_Load(object sender, EventArgs e)
        {
            try
            {
                // Postavi informacije o vozilu
                labelVozilo.Text = $"Vozilo: {selectedVozilo}";
                labelCena.Text = $"Cena po satu: {selectedVozilo.CenaPoSatu:C}";

                // U?itaj klijente
                UcitajKlijente();

                // Postavi default datume
                dateTimePickerPocetak.Value = DateTime.Now.AddHours(1);
                dateTimePickerKraj.Value = DateTime.Now.AddDays(1);

                // Ako ure?ujemo postoje?u rezervaciju
                if (existingRezervacija != null)
                {
                    Text = "Izmeni rezervaciju";
                    dateTimePickerPocetak.Value = existingRezervacija.DatumVremePocetka;
                    dateTimePickerKraj.Value = existingRezervacija.DatumVremeKraja;
                    
                    // Izaberi klijenta - kod za ru?no dodane stavke
                    for (int i = 0; i < comboBoxKlijent.Items.Count; i++)
                    {
                        if (comboBoxKlijent.Items[i] is Klijent klijent && klijent.IdKlijenta == existingRezervacija.IdKlijenta)
                        {
                            comboBoxKlijent.SelectedIndex = i;
                            break;
                        }
                    }
                }

                IzracunajUkupnuCenu();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri u?itavanju forme: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UcitajKlijente()
        {
            try
            {
                // Reset ComboBox-a
                comboBoxKlijent.DataSource = null;
                comboBoxKlijent.Items.Clear();
                
                var klijenti = Baza.UcitajKlijente();
                
                // Ru?no dodavanje stavki (ovo ?e koristiti ToString() metodu za prikaz)
                foreach (var klijent in klijenti)
                {
                    comboBoxKlijent.Items.Add(klijent);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri u?itavanju klijenata: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dateTimePickerPocetak_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                // Osiguraj da je datum kraja posle datuma po?etka
                if (dateTimePickerKraj.Value <= dateTimePickerPocetak.Value)
                {
                    dateTimePickerKraj.Value = dateTimePickerPocetak.Value.AddHours(1);
                }
                IzracunajUkupnuCenu();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri promeni datuma po?etka: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dateTimePickerKraj_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                // Osiguraj da je datum kraja posle datuma po?etka
                if (dateTimePickerKraj.Value <= dateTimePickerPocetak.Value)
                {
                    dateTimePickerKraj.Value = dateTimePickerPocetak.Value.AddHours(1);
                }
                IzracunajUkupnuCenu();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri promeni datuma kraja: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void IzracunajUkupnuCenu()
        {
            try
            {
                if (dateTimePickerKraj.Value > dateTimePickerPocetak.Value)
                {
                    var trajanje = dateTimePickerKraj.Value - dateTimePickerPocetak.Value;
                    var sati = (decimal)trajanje.TotalHours;
                    var ukupnaCena = Math.Ceiling(sati) * selectedVozilo.CenaPoSatu;
                    labelUkupnaCena.Text = $"Ukupna cena: {ukupnaCena:C} ({Math.Ceiling(sati)} sati)";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri ra?unanju cene: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonSacuvaj_Click(object sender, EventArgs e)
        {
            try
            {
                if (comboBoxKlijent.SelectedItem == null)
                {
                    MessageBox.Show("Molim izaberite klijenta.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dateTimePickerPocetak.Value < DateTime.Now)
                {
                    MessageBox.Show("Po?etak rezervacije ne može biti u prošlosti.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (dateTimePickerKraj.Value <= dateTimePickerPocetak.Value)
                {
                    MessageBox.Show("Kraj rezervacije mora biti nakon po?etka.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Proveri dostupnost vozila u zadatom periodu
                int? ignorisiRezervaciju = existingRezervacija?.IdRezervacije;
                bool voziloSlobodno;
                
                try
                {
                    voziloSlobodno = Baza.DaLiJeVoziloSlojbodno(
                        selectedVozilo.IdVozila, 
                        dateTimePickerPocetak.Value, 
                        dateTimePickerKraj.Value, 
                        ignorisiRezervaciju
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Greška pri proveri dostupnosti vozila: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!voziloSlobodno)
                {
                    try
                    {
                        // Prikaži postoje?e rezervacije za to vozilo
                        var postojeceRezervacije = Baza.UcitajRezervacijeZaVozilo(selectedVozilo.IdVozila);
                        var konfliktneRezervacije = postojeceRezervacije.Where(r => 
                            !(r.DatumVremeKraja <= dateTimePickerPocetak.Value || 
                              r.DatumVremePocetka >= dateTimePickerKraj.Value) &&
                            (ignorisiRezervaciju == null || r.IdRezervacije != ignorisiRezervaciju.Value))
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
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Vozilo nije dostupno u izabranom vremenskom periodu!\nGreška pri u?itavanju detalja: {ex.Message}", "Vozilo nije dostupno", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    return;
                }

                var selectedKlijent = (Klijent)comboBoxKlijent.SelectedItem;
                var trajanje = dateTimePickerKraj.Value - dateTimePickerPocetak.Value;
                var sati = (decimal)trajanje.TotalHours;
                var ukupnaCena = Math.Ceiling(sati) * selectedVozilo.CenaPoSatu;

                var rezervacija = new Rezervacija
                {
                    IdRezervacije = existingRezervacija?.IdRezervacije ?? 0,
                    IdVozila = selectedVozilo.IdVozila,
                    IdKlijenta = selectedKlijent.IdKlijenta,
                    DatumVremePocetka = dateTimePickerPocetak.Value,
                    DatumVremeKraja = dateTimePickerKraj.Value,
                    Cena = ukupnaCena
                };

                bool success;
                try
                {
                    if (existingRezervacija != null)
                    {
                        success = Baza.AzurirajRezervaciju(rezervacija);
                    }
                    else
                    {
                        success = Baza.DodajRezervaciju(rezervacija);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Greška pri ?uvanju rezervacije u bazu: {ex.Message}\n\nDetalji: {ex.StackTrace}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (success)
                {
                    MessageBox.Show("Rezervacija je uspešno sa?uvana!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Greška pri ?uvanju rezervacije. Operacija nije uspešno završena.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Neo?ekivana greška: {ex.Message}\n\nDetalji: {ex.StackTrace}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonOtkazi_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void buttonNoviKlijent_Click(object sender, EventArgs e)
        {
            try
            {
                var formKlijent = new FormKlijent();
                if (formKlijent.ShowDialog() == DialogResult.OK)
                {
                    UcitajKlijente();
                    // Izaberi novododatog klijenta (trebalo bi da bude poslednji)
                    if (comboBoxKlijent.Items.Count > 0)
                    {
                        comboBoxKlijent.SelectedIndex = comboBoxKlijent.Items.Count - 1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri dodavanju novog klijenta: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
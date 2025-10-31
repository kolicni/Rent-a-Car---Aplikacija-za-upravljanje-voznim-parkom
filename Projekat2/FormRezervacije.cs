using Projekat2.Data;
using Projekat2.Models;

namespace Projekat2
{
    public partial class FormRezervacije : Form
    {
        private List<Rezervacija> rezervacije;

        public FormRezervacije()
        {
            InitializeComponent();
            rezervacije = new List<Rezervacija>();
        }

        private void FormRezervacije_Load(object sender, EventArgs e)
        {
            try
            {
                // Prvo testiranje konekcije sa bazom podataka
                try
                {
                    Baza.UcitajKategorije(); // Jednostavan test
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Nije mogu?e povezati se sa bazom podataka. Molimo proverite da li je instaliran Microsoft Access Database Engine.\n\nGreška: {ex.Message}",
                        "Greška baze podataka", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    this.Close();
                    return;
                }

                // Postavi default opseg datuma (trenutni mesec)
                dateTimePickerOd.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
                dateTimePickerDo.Value = dateTimePickerOd.Value.AddMonths(1).AddDays(-1);
                
                UcitajRezervacije();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri u?itavanju forme: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UcitajRezervacije()
        {
            try
            {
                rezervacije = Baza.UcitajRezervacije();
                
                // Filtriraj po datumu ako je omogu?eno
                if (checkBoxDatumFilter.Checked)
                {
                    var datumOd = dateTimePickerOd.Value.Date;
                    var datumDo = dateTimePickerDo.Value.Date.AddDays(1);
                    
                    rezervacije = rezervacije.Where(r => 
                        r.DatumVremePocetka >= datumOd && r.DatumVremePocetka < datumDo).ToList();
                }
                
                dataGridViewRezervacije.DataSource = null;
                dataGridViewRezervacije.DataSource = rezervacije;

                if (dataGridViewRezervacije.Columns.Count > 0)
                {
                    dataGridViewRezervacije.Columns["IdRezervacije"].Visible = false;
                    dataGridViewRezervacije.Columns["IdVozila"].Visible = false;
                    dataGridViewRezervacije.Columns["IdKlijenta"].Visible = false;
                    dataGridViewRezervacije.Columns["DatumVremePocetka"].HeaderText = "Po?etak";
                    dataGridViewRezervacije.Columns["DatumVremeKraja"].HeaderText = "Kraj";
                    dataGridViewRezervacije.Columns["Cena"].HeaderText = "Cena";
                    
                    // Formatiranje kolona datuma
                    dataGridViewRezervacije.Columns["DatumVremePocetka"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                    dataGridViewRezervacije.Columns["DatumVremeKraja"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                    dataGridViewRezervacije.Columns["Cena"].DefaultCellStyle.Format = "C2";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri u?itavanju rezervacija: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void checkBoxDatumFilter_CheckedChanged(object sender, EventArgs e)
        {
            dateTimePickerOd.Enabled = checkBoxDatumFilter.Checked;
            dateTimePickerDo.Enabled = checkBoxDatumFilter.Checked;
            UcitajRezervacije();
        }

        private void dateTimePickerOd_ValueChanged(object sender, EventArgs e)
        {
            if (checkBoxDatumFilter.Checked)
                UcitajRezervacije();
        }

        private void dateTimePickerDo_ValueChanged(object sender, EventArgs e)
        {
            if (checkBoxDatumFilter.Checked)
                UcitajRezervacije();
        }

        private void buttonOsvezi_Click(object sender, EventArgs e)
        {
            UcitajRezervacije();
        }

        private void buttonIzmeni_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewRezervacije.CurrentRow?.DataBoundItem is Rezervacija selectedRezervacija)
                {
                    var formIzmeniRezervaciju = new FormIzmeniRezervaciju(selectedRezervacija);
                    if (formIzmeniRezervaciju.ShowDialog() == DialogResult.OK)
                    {
                        UcitajRezervacije();
                    }
                }
                else
                {
                    MessageBox.Show("Molim izaberite rezervaciju za izmenu.", "Informacija", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri izmeni rezervacije: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonObrisi_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewRezervacije.CurrentRow?.DataBoundItem is Rezervacija selectedRezervacija)
                {
                    var result = MessageBox.Show($"Da li ste sigurni da želite da obrišete rezervaciju?",
                        "Potvrda brisanja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        try
                        {
                            if (Baza.ObrisiRezervaciju(selectedRezervacija.IdRezervacije))
                            {
                                MessageBox.Show("Rezervacija je uspešno obrisana!", "Uspeh", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                UcitajRezervacije();
                            }
                            else
                            {
                                MessageBox.Show("Greška pri brisanju rezervacije.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show($"Greška pri brisanju rezervacije: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Molim izaberite rezervaciju za brisanje.", "Informacija", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Neo?ekivana greška: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonZatvori_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
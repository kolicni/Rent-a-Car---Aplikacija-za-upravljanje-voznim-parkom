using Projekat2.Data;
using Projekat2.Models;

namespace Projekat2
{
    public partial class Form1 : Form
    {
        private List<Vozilo> svaVozila;
        private Vozilo? trenutnoNajpopularnijeVozilo;
        private bool animationDirection = true;
        private bool databaseConnected = false;

        public Form1()
        {
            InitializeComponent();
            svaVozila = new List<Vozilo>();
            
            // Inicijalizacija tajmera za animaciju
            animationTimer = new System.Windows.Forms.Timer();
            animationTimer.Interval = 2000; // 2 sekunde
            animationTimer.Tick += AnimationTimer_Tick;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Prikaži poruku tokom u?itavanja
            this.Text = "Rent a Car - U?itavanje...";
            
            // Testiranje konekcije sa bazom podataka
            databaseConnected = TestConnection();
            
            if (!databaseConnected)
            {
                var dbPath = Path.Combine(Application.StartupPath, "..\\..\\RentACarDB.accdb");
                var fileExists = File.Exists(dbPath);
                
                var message = "Ne mogu da se povežem sa bazom podataka.\n\n";
                
                if (!fileExists)
                {
                    message += "Datoteka RentACarDB.accdb NIJE PRONA?ENA!\n\n";
                    message += "REŠENJE:\n";
                    message += "1. Kopirajte RentACarDB.accdb u folder:\n";
                    message += $"   {Path.GetDirectoryName(dbPath)}\n";
                    message += "2. Proverite da li je ime datoteke ta?no 'RentACarDB.accdb'\n\n";
                }
                else
                {
                    message += "Datoteka RentACarDB.accdb je prona?ena\n";
                    message += "Ali ne mogu da se povežem sa njom\n\n";
                    message += "MOGU?I UZROCI:\n";
                    message += "1. Microsoft Access Database Engine NIJE INSTALIRAN\n";
                    message += "   Downloadujte: https://www.microsoft.com/en-us/download/details.aspx?id=54920\n";
                    message += "2. Problem sa 32-bit/64-bit kompatibilnoš?u\n";
                    message += "3. Datoteka je ošte?ena ili zaklju?ana\n";
                    message += "4. Nedovoljna prava pristupa\n\n";
                }
                
                message += "Aplikacija ?e se pokrenuti sa ograni?enim funkcijama.";

                MessageBox.Show(message, "Problem sa bazom podataka", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    
                // Postavi default poruku
                labelNajpopularnije.Text = "Baza podataka nije dostupna";
                labelNajpopularnije.ForeColor = Color.Red;
                this.Text = "Rent a Car - OFFLINE MODE";
                return;
            }

            try 
            {
                // U?itavanje po?etnih podataka
                UcitajKategorije();
                UcitajVozila();
                StartNajpopularnijeVoziloTask();
                animationTimer.Start();
                
                this.Text = "Rent a Car - Povezano sa bazom";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri inicijalizaciji: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Text = "Rent a Car - Greška";
            }
        }

        private bool TestConnection()
        {
            try
            {
                var kategorije = Baza.UcitajKategorije();
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void UcitajKategorije()
        {
            if (!databaseConnected) return;
            
            try
            {
                var kategorije = Baza.UcitajKategorije();
                comboBoxKategorija.Items.Clear();
                comboBoxKategorija.Items.Add("Sve kategorije");
                foreach (var kategorija in kategorije)
                {
                    comboBoxKategorija.Items.Add(kategorija);
                }
                comboBoxKategorija.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri u?itavanju kategorija: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UcitajVozila()
        {
            if (!databaseConnected) 
            {
                // Prikaži prazan grid sa porukom
                dataGridViewVozila.DataSource = new List<object> { new { Message = "Baza podataka nije dostupna" } };
                return;
            }

            try
            {
                // Uzmi vrednosti filtera
                int? kategorijaId = null;
                if (comboBoxKategorija.SelectedItem is Kategorija selectedKategorija)
                {
                    kategorijaId = selectedKategorija.IdKategorije;
                }
                else if (comboBoxKategorija.SelectedIndex > 0) // Nije "Sve kategorije"
                {
                    // Ako je selektovani element Kategorija objekat ali cast nije uspeo, pokušaj alternativni pristup
                    var selectedItem = comboBoxKategorija.SelectedItem;
                    if (selectedItem is Kategorija kat)
                    {
                        kategorijaId = kat.IdKategorije;
                    }
                }

                decimal? minCena = null;
                decimal? maxCena = null;
                if (!string.IsNullOrWhiteSpace(textBoxMinCena.Text) && decimal.TryParse(textBoxMinCena.Text, out decimal min))
                    minCena = min;
                if (!string.IsNullOrWhiteSpace(textBoxMaxCena.Text) && decimal.TryParse(textBoxMaxCena.Text, out decimal max))
                    maxCena = max;

                DateTime? datumOd = checkBoxDatumFilter.Checked ? dateTimePickerOd.Value : null;
                DateTime? datumDo = checkBoxDatumFilter.Checked ? dateTimePickerDo.Value : null;

                var dataTable = Baza.UcitajVozila(kategorijaId, minCena, maxCena, datumOd, datumDo);
                svaVozila = Baza.UcitajVozila(); // Za ostale operacije kojima treba kompletan spis
                
                // Ažuriraj DataGridView
                dataGridViewVozila.DataSource = dataTable;

                // Sakrij ID kolone i formatiranje prikaza
                if (dataGridViewVozila.Columns.Count > 0)
                {
                    if (dataGridViewVozila.Columns["id_vozila"] != null)
                        dataGridViewVozila.Columns["id_vozila"].Visible = false;
                    if (dataGridViewVozila.Columns["naziv"] != null)
                        dataGridViewVozila.Columns["naziv"].HeaderText = "Naziv";
                    if (dataGridViewVozila.Columns["marka"] != null)
                        dataGridViewVozila.Columns["marka"].HeaderText = "Marka";
                    if (dataGridViewVozila.Columns["model"] != null)
                        dataGridViewVozila.Columns["model"].HeaderText = "Model";
                    if (dataGridViewVozila.Columns["godina_proizvodnje"] != null)
                        dataGridViewVozila.Columns["godina_proizvodnje"].HeaderText = "Godina";
                    if (dataGridViewVozila.Columns["cena_po_satu"] != null)
                    {
                        dataGridViewVozila.Columns["cena_po_satu"].HeaderText = "Cena po satu";
                        dataGridViewVozila.Columns["cena_po_satu"].DefaultCellStyle.Format = "C2"; // Format valute
                    }
                    if (dataGridViewVozila.Columns["kategorija"] != null)
                        dataGridViewVozila.Columns["kategorija"].HeaderText = "Kategorija";
                }
                
                // Ažuriraj prikaz broja vozila u naslovu - uklju?i informacije o dostupnosti ako je vremenski filter aktivan
                string titleText = $"Rent a Car - Prikazano {dataTable.Rows.Count} vozila";
                if (checkBoxDatumFilter.Checked)
                {
                    titleText += $" (dostupno od {dateTimePickerOd.Value:dd.MM.yyyy} do {dateTimePickerDo.Value:dd.MM.yyyy})";
                }
                this.Text = titleText;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Greška pri u?itavanju vozila: {ex.Message}", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Text = "Rent a Car - Greška pri u?itavanju vozila";
            }
        }

        private void StartNajpopularnijeVoziloTask()
        {
            if (!databaseConnected) return;
            
            Task.Run(async () =>
            {
                while (databaseConnected)
                {
                    try
                    {
                        var vozilo = Baza.NajpopularnijeVozilo();
                        if (vozilo != null)
                        {
                            trenutnoNajpopularnijeVozilo = vozilo;
                            this.Invoke(() => UpdateNajpopularnijeVoziloDisplay());
                        }
                        await Task.Delay(5000); // Ažuriraj svakih 5 sekundi
                    }
                    catch (Exception ex)
                    {
                        // Zabeleži grešku ali nastavi sa izvršavanjem
                        Console.WriteLine($"Greška pri ažuriranju najpopularnijeg vozila: {ex.Message}");
                        await Task.Delay(5000);
                    }
                }
            });
        }

        private void UpdateNajpopularnijeVoziloDisplay()
        {
            if (trenutnoNajpopularnijeVozilo != null)
            {
                labelNajpopularnije.Text = $"Najpopularnije: {trenutnoNajpopularnijeVozilo.Marka} {trenutnoNajpopularnijeVozilo.Model}";
                labelNajpopularnije.ForeColor = Color.DarkBlue;
            }
            else
            {
                labelNajpopularnije.Text = "U?itavam najpopularnije vozilo...";
                labelNajpopularnije.ForeColor = Color.Gray;
            }
        }

        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            if (!databaseConnected) return;
                
            if (labelNajpopularnije.ForeColor == Color.DarkBlue)
            {
                labelNajpopularnije.ForeColor = Color.Red;
            }
            else
            {
                labelNajpopularnije.ForeColor = Color.DarkBlue;
            }
        }

        private void buttonFilter_Click(object sender, EventArgs e)
        {
            UcitajVozila();
        }

        private void buttonNovaRezervacija_Click(object sender, EventArgs e)
        {
            if (!databaseConnected)
            {
                MessageBox.Show("Baza podataka nije dostupna.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            if (dataGridViewVozila.CurrentRow != null)
            {
                // Uzmi ID vozila iz selektovanog reda
                var voziloId = Convert.ToInt32(dataGridViewVozila.CurrentRow.Cells["id_vozila"].Value);
                var selectedVozilo = svaVozila.FirstOrDefault(v => v.IdVozila == voziloId);
                
                if (selectedVozilo != null)
                {
                    var formRezervacija = new FormRezervacija(selectedVozilo);
                    if (formRezervacija.ShowDialog() == DialogResult.OK)
                    {
                        UcitajVozila(); // Osveži listu
                    }
                }
            }
            else
            {
                MessageBox.Show("Molim izaberite vozilo za rezervaciju.", "Informacija", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void buttonRezervacije_Click(object sender, EventArgs e)
        {
            if (!databaseConnected)
            {
                MessageBox.Show("Baza podataka nije dostupna.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            var formRezervacije = new FormRezervacije();
            formRezervacije.ShowDialog();
        }

        private void buttonNovoVozilo_Click(object sender, EventArgs e)
        {
            if (!databaseConnected)
            {
                MessageBox.Show("Baza podataka nije dostupna.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            var formVozilo = new FormVozilo();
            if (formVozilo.ShowDialog() == DialogResult.OK)
            {
                UcitajVozila(); // Osveži listu
            }
        }

        private void buttonNovaKategorija_Click(object sender, EventArgs e)
        {
            if (!databaseConnected)
            {
                MessageBox.Show("Baza podataka nije dostupna.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            var formKategorija = new FormKategorija();
            if (formKategorija.ShowDialog() == DialogResult.OK)
            {
                UcitajKategorije(); // Osveži kategorije
            }
        }

        private void buttonIzvestaji_Click(object sender, EventArgs e)
        {
            if (!databaseConnected)
            {
                MessageBox.Show("Baza podataka nije dostupna.", "Greška", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            var formIzvestaji = new FormIzvestaji();
            formIzvestaji.ShowDialog();
        }

        private void checkBoxDatumFilter_CheckedChanged(object sender, EventArgs e)
        {
            dateTimePickerOd.Enabled = checkBoxDatumFilter.Checked;
            dateTimePickerDo.Enabled = checkBoxDatumFilter.Checked;
            
            if (checkBoxDatumFilter.Checked)
            {
                // Podesi default vrednosti
                dateTimePickerOd.Value = DateTime.Now.Date;
                dateTimePickerDo.Value = DateTime.Now.Date.AddDays(7); // Default 7 dana od danas
            }
            
            UcitajVozila();
        }

        private void dateTimePickerOd_ValueChanged(object sender, EventArgs e)
        {
            if (checkBoxDatumFilter.Checked)
            {
                // Osiguraj da je krajnji datum posle po?etnog
                if (dateTimePickerDo.Value <= dateTimePickerOd.Value)
                {
                    dateTimePickerDo.Value = dateTimePickerOd.Value.AddDays(1);
                }
                UcitajVozila();
            }
        }

        private void dateTimePickerDo_ValueChanged(object sender, EventArgs e)
        {
            if (checkBoxDatumFilter.Checked)
            {
                // Osiguraj da je krajnji datum posle po?etnog
                if (dateTimePickerDo.Value <= dateTimePickerOd.Value)
                {
                    dateTimePickerDo.Value = dateTimePickerOd.Value.AddDays(1);
                }
                UcitajVozila();
            }
        }
    }
}

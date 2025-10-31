using Projekat2.Data;
using Projekat2.Models;

namespace Projekat2
{
    public partial class FormIzvestaji : Form
    {
        public FormIzvestaji()
        {
            InitializeComponent();
        }

        private void FormIzvestaji_Load(object sender, EventArgs e)
        {
            // Postavi default opseg datuma (trenutni mesec)
            dateTimePickerOd.Value = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);
            dateTimePickerDo.Value = dateTimePickerOd.Value.AddMonths(1).AddDays(-1);
        }

        private void buttonGenerisjIzvestaj_Click(object sender, EventArgs e)
        {
            var rezervacije = Baza.UcitajRezervacije();
            
            // Filtriraj po opsegu datuma
            var datumOd = dateTimePickerOd.Value.Date;
            var datumDo = dateTimePickerDo.Value.Date.AddDays(1);
            
            rezervacije = rezervacije.Where(r => 
                r.DatumVremePocetka >= datumOd && r.DatumVremePocetka < datumDo).ToList();
            
            dataGridViewIzvestaj.DataSource = null;
            dataGridViewIzvestaj.DataSource = rezervacije;

            if (dataGridViewIzvestaj.Columns.Count > 0)
            {
                dataGridViewIzvestaj.Columns["IdRezervacije"].Visible = false;
                dataGridViewIzvestaj.Columns["IdVozila"].Visible = false;
                dataGridViewIzvestaj.Columns["IdKlijenta"].Visible = false;
                dataGridViewIzvestaj.Columns["DatumVremePocetka"].HeaderText = "Po?etak";
                dataGridViewIzvestaj.Columns["DatumVremeKraja"].HeaderText = "Kraj";
                dataGridViewIzvestaj.Columns["Cena"].HeaderText = "Cena";
                
                // Formatiranje kolona
                dataGridViewIzvestaj.Columns["DatumVremePocetka"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                dataGridViewIzvestaj.Columns["DatumVremeKraja"].DefaultCellStyle.Format = "dd.MM.yyyy HH:mm";
                dataGridViewIzvestaj.Columns["Cena"].DefaultCellStyle.Format = "C2";
            }

            // Izra?unaj ukupno
            decimal ukupnaCena = rezervacije.Sum(r => r.Cena);
            labelUkupno.Text = $"Ukupna zarada: {ukupnaCena:C2} ({rezervacije.Count} rezervacija)";
        }

        private void buttonGenerisiGrafik_Click(object sender, EventArgs e)
        {
            // Dobij statistike po kategorijama
            var kategorije = Baza.UcitajKategorije();
            var vozila = Baza.UcitajVozila();
            var rezervacije = Baza.UcitajRezervacije();
            
            var statistike = new Dictionary<string, int>();
            
            foreach (var kategorija in kategorije)
            {
                var vozilaUKategoriji = vozila.Where(v => v.IdKategorije == kategorija.IdKategorije);
                var brojRezervacija = rezervacije.Count(r => vozilaUKategoriji.Any(v => v.IdVozila == r.IdVozila));
                statistike[kategorija.Naziv] = brojRezervacija;
            }
            
            listBoxStatistike.Items.Clear();
            textBoxGrafik.Clear();

            int ukupno = statistike.Values.Sum();
            var grafik = new System.Text.StringBuilder();
            grafik.AppendLine("STATISTIKA REZERVACIJA PO KATEGORIJAMA");
            grafik.AppendLine("==========================================");
            grafik.AppendLine();

            foreach (var kvp in statistike.OrderByDescending(x => x.Value))
            {
                double procenat = ukupno > 0 ? (double)kvp.Value / ukupno * 100 : 0;
                string barChart = new string('?', Math.Max(1, (int)(procenat / 5))); // Skala za vizuelni prikaz
                
                listBoxStatistike.Items.Add($"{kvp.Key}: {kvp.Value} ({procenat:F1}%)");
                
                grafik.AppendLine($"{kvp.Key,-20} {kvp.Value,3} ({procenat,5:F1}%) {barChart}");
            }

            grafik.AppendLine();
            grafik.AppendLine($"UKUPNO: {ukupno} rezervacija");
            
            textBoxGrafik.Text = grafik.ToString();
        }

        private void buttonZatvori_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
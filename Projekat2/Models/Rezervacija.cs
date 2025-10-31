namespace Projekat2.Models
{
    public class Rezervacija
    {
        public int IdRezervacije { get; set; }
        public int IdVozila { get; set; }
        public int IdKlijenta { get; set; }
        public DateTime DatumVremePocetka { get; set; }
        public DateTime DatumVremeKraja { get; set; }
        public decimal Cena { get; set; }

        // Navigacijska svojstva
        public string VoziloNaziv { get; set; } = string.Empty;
        public string KlijentImePrezime { get; set; } = string.Empty;
        public string KategorijaNaziv { get; set; } = string.Empty;
    }
}
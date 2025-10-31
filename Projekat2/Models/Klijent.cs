namespace Projekat2.Models
{
    public class Klijent
    {
        public int IdKlijenta { get; set; }
        public string Ime { get; set; } = string.Empty;
        public string Prezime { get; set; } = string.Empty;
        public string Adresa { get; set; } = string.Empty;
        public string Telefon { get; set; } = string.Empty;
        public string VozackaKategorija { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{IdKlijenta} - {Ime} {Prezime}";
        }
    }
}
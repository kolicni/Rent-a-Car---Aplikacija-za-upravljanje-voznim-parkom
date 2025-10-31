namespace Projekat2.Models
{
    public class Kategorija
    {
        public int IdKategorije { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public string Opis { get; set; } = string.Empty;

        public override string ToString()
        {
            return Naziv;
        }
    }
}
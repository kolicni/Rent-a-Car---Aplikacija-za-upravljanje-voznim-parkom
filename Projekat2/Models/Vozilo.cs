namespace Projekat2.Models
{
    public class Vozilo
    {
        public int IdVozila { get; set; }
        public int IdKategorije { get; set; }
        public string Naziv { get; set; } = string.Empty;
        public string Marka { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int GodinaProizvodnje { get; set; }
        public decimal CenaPoSatu { get; set; }

        // Navigacijska svojstva
        public string KategorijaNaziv { get; set; } = string.Empty;

        public override string ToString()
        {
            return $"{Marka} {Model} ({GodinaProizvodnje})";
        }
    }
}
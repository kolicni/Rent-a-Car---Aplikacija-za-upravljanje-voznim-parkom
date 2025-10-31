using System;
using System.Collections.Generic;
using System.Linq;
using System.Data.OleDb;
using System.Data;
using System.IO;
using System.Windows.Forms;
using Projekat2.Models;

namespace Projekat2.Data
{
    internal class Baza
    {
        private static string putanjaBaze;
        private static string connectionString;

        // Stati?ki konstruktor za pronalaženje datoteke baze podataka
        static Baza()
        {
            // Pokušaj više mogu?ih putanja za bazu podataka
            string[] possiblePaths = {
                Path.Combine(Application.StartupPath, "..\\..\\..\\RentACarDB.accdb"),
                Path.Combine(Application.StartupPath, "RentACarDB.accdb"),
                Path.Combine(Directory.GetCurrentDirectory(), "RentACarDB.accdb"),
                Path.Combine(Directory.GetCurrentDirectory(), "..\\..\\..\\RentACarDB.accdb"),
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "TVP Projekti", "Projekat2", "RentACarDB.accdb")
            };

            foreach (string path in possiblePaths)
            {
                System.Diagnostics.Debug.WriteLine($"Checking path: {path}");
                if (File.Exists(path))
                {
                    putanjaBaze = path;
                    System.Diagnostics.Debug.WriteLine($"Database found at: {putanjaBaze}");
                    break;
                }
            }

            if (string.IsNullOrEmpty(putanjaBaze))
            {
                putanjaBaze = possiblePaths[0]; // rezervna putanja
                System.Diagnostics.Debug.WriteLine($"Database NOT FOUND! Using fallback path: {putanjaBaze}");
            }

            connectionString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={putanjaBaze};Persist Security Info=False;";
            
            System.Diagnostics.Debug.WriteLine($"Final database path: {putanjaBaze}");
            System.Diagnostics.Debug.WriteLine($"Database file exists: {File.Exists(putanjaBaze)}");
            System.Diagnostics.Debug.WriteLine($"Application.StartupPath: {Application.StartupPath}");
            System.Diagnostics.Debug.WriteLine($"Current Directory: {Directory.GetCurrentDirectory()}");
            
            // Testiranje šeme baze podataka
            if (File.Exists(putanjaBaze))
            {
                TestDatabaseSchema();
            }
        }
        
        public static void TestDatabaseSchema()
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    System.Diagnostics.Debug.WriteLine("=== TESTING DATABASE SCHEMA ===");
                    
                    // Dobijanje šeme tabela
                    DataTable schema = con.GetSchema("Tables");
                    System.Diagnostics.Debug.WriteLine("Tables in database:");
                    foreach (DataRow row in schema.Rows)
                    {
                        System.Diagnostics.Debug.WriteLine($"Table: {row["TABLE_NAME"]}");
                    }
                    
                    // Dobijanje kolona tabele Rezervacija
                    string query = "SELECT TOP 1 * FROM Rezervacija WHERE 1=0";
                    using (OleDbCommand cmd = new OleDbCommand(query, con))
                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        System.Diagnostics.Debug.WriteLine("\nRezervacija table columns:");
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            System.Diagnostics.Debug.WriteLine($"Column {i}: {reader.GetName(i)} ({reader.GetFieldType(i).Name})");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error testing schema: {ex.Message}");
            }
        }
        
        /// <summary>
        /// Formatira DateTime za kompatibilnost sa Microsoft Access Date/Time tipom
        /// Access Date/Time format uklanja mikrosekunde i osigurava ispravan format
        /// </summary>
        private static DateTime FormatForAccess(DateTime dateTime)
        {
            // Access Date/Time format: Uklanja mikrosekunde i osigurava kompatibilnost
            // Access ?uva datume od 1. januara 100. do 31. decembra 9999.
            // i vremena sa preciznoš?u do sekunde
            return new DateTime(dateTime.Year, dateTime.Month, dateTime.Day, 
                               dateTime.Hour, dateTime.Minute, dateTime.Second);
        }
        
        public static List<Kategorija> UcitajKategorije()
        {
            List<Kategorija> lista = new List<Kategorija>();

            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    string upit = "SELECT id_kategorije, naziv, opis FROM Kategorija";
                    using (OleDbCommand cmd = new OleDbCommand(upit, con))
                    {
                        using (OleDbDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                lista.Add(new Kategorija
                                {
                                    IdKategorije = reader.GetInt32(0),
                                    Naziv = reader.GetString(1),
                                    Opis = reader.GetString(2)
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Greška pri u?itavanju kategorija: {ex.Message}");
            }

            return lista;
        }
        
        public static bool DodajKategoriju(Kategorija kategorija)
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    string query = "INSERT INTO Kategorija (naziv, opis) VALUES (?, ?)";
                    using (OleDbCommand cmd = new OleDbCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("?", kategorija.Naziv);
                        cmd.Parameters.AddWithValue("?", kategorija.Opis);

                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static DataTable UcitajVozila(int? idKategorije, decimal? cenaMin, decimal? cenaMax, DateTime? datumOd, DateTime? datumDo)
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();

                    string upit = @"SELECT DISTINCT V.id_vozila, V.naziv, V.marka, V.model, V.godina_proizvodnje, 
                                   V.cena_po_satu, K.naziv AS kategorija
                            FROM Vozilo V
                            INNER JOIN Kategorija K ON V.id_kategorije = K.id_kategorije
                            WHERE 1=1";

                    List<object> parameters = new List<object>();

                    // Filtriranje po kategoriji
                    if (idKategorije != null)
                    {
                        upit += " AND V.id_kategorije = ?";
                        parameters.Add(idKategorije);
                    }

                    // Filtriranje po cenovnom opsegu
                    if (cenaMin != null)
                    {
                        upit += " AND V.cena_po_satu >= ?";
                        parameters.Add(cenaMin);
                    }

                    if (cenaMax != null)
                    {
                        upit += " AND V.cena_po_satu <= ?";
                        parameters.Add(cenaMax);
                    }

                    // Filtriranje po dostupnosti u vremenskom periodu
                    if (datumOd != null && datumDo != null)
                    {
                        upit += @" AND V.id_vozila NOT IN (
                            SELECT R.id_vozila 
                            FROM Rezervacija R 
                            WHERE NOT (R.datumVreme_kraja <= ? OR R.datumVreme_pocetka >= ?)
                        )";
                        parameters.Add(FormatForAccess(datumOd.Value));
                        parameters.Add(FormatForAccess(datumDo.Value));
                    }

                    OleDbCommand cmd = new OleDbCommand(upit, con);

                    foreach (var param in parameters)
                    {
                        cmd.Parameters.AddWithValue("?", param);
                    }

                    DataTable dt = new DataTable();
                    dt.Load(cmd.ExecuteReader());

                    return dt;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Greška pri u?itavanju vozila: {ex.Message}");
                return new DataTable();
            }
        }

        /// <summary>
        /// Proverava da li je vozilo dostupno u zadatom vremenskom periodu
        /// </summary>
        public static bool DaLiJeVoziloSlojbodno(int idVozila, DateTime datumOd, DateTime datumDo, int? ignorisiRezervacijuId = null)
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    
                    string upit = @"SELECT COUNT(*) FROM Rezervacija 
                            WHERE id_vozila = ? 
                            AND NOT (datumVreme_kraja <= ? OR datumVreme_pocetka >= ?)";
                    
                    List<object> parameters = new List<object> { 
                        idVozila, 
                        FormatForAccess(datumOd), 
                        FormatForAccess(datumDo) 
                    };
                    
                    // Ako ure?ujemo postoje?u rezervaciju, ignoriši je u proveri dostupnosti
                    if (ignorisiRezervacijuId != null)
                    {
                        upit += " AND id_rezervacija <> ?";
                        parameters.Add(ignorisiRezervacijuId);
                    }

                    using (OleDbCommand cmd = new OleDbCommand(upit, con))
                    {
                        foreach (var param in parameters)
                        {
                            cmd.Parameters.AddWithValue("?", param);
                        }

                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        return count == 0; // Vozilo je slobodno ako nema konflikata
                    }
                }
            }
            catch (Exception ex)
            {
                // Zabeleži grešku ili rukuj njom na odgovaraju?i na?in
                System.Diagnostics.Debug.WriteLine($"Greška pri proveri dostupnosti vozila: {ex.Message}");
                // U slu?aju greške, pretpostavi da vozilo nije dostupno zbog sigurnosti
                return false;
            }
        }

        /// <summary>
        /// Vra?a listu svih rezervacija za odre?eno vozilo
        /// </summary>
        public static List<Rezervacija> UcitajRezervacijeZaVozilo(int idVozila)
        {
            List<Rezervacija> lista = new List<Rezervacija>();

            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();

                    string query = @"SELECT R.*, V.marka + ' ' + V.model AS voziloNaziv,
                            K.ime + ' ' + K.prezime AS klijentImePrezime,
                            Kat.naziv AS kategorijaNaziv
                            FROM (((Rezervacija R
                            INNER JOIN Vozilo V ON R.id_vozila = V.id_vozila)
                            INNER JOIN Klijent K ON R.id_klijenta = K.id_klijenta)
                            INNER JOIN Kategorija Kat ON V.id_kategorija = Kat.id_kategorije)
                            WHERE R.id_vozila = ?
                            ORDER BY R.datumVreme_pocetka";

                    using (OleDbCommand cmd = new OleDbCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("?", idVozila);
                        
                        using (OleDbDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                Rezervacija r = new Rezervacija
                                {
                                    IdRezervacije = Convert.ToInt32(reader["id_rezervacija"]),
                                    IdVozila = Convert.ToInt32(reader["id_vozila"]),
                                    IdKlijenta = Convert.ToInt32(reader["id_klijenta"]),
                                    DatumVremePocetka = Convert.ToDateTime(reader["datumVreme_pocetka"]),
                                    DatumVremeKraja = Convert.ToDateTime(reader["datumVreme_kraja"]),
                                    // Konvertuj Int32 iz baze podataka u decimal za C# model
                                    Cena = Convert.ToDecimal(Convert.ToInt32(reader["cena"])),
                                    VoziloNaziv = reader["voziloNaziv"]?.ToString() ?? "",
                                    KlijentImePrezime = reader["klijentImePrezime"]?.ToString() ?? "",
                                    KategorijaNaziv = reader["kategorijaNaziv"]?.ToString() ?? ""
                                };

                                lista.Add(r);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Zabeleži grešku ili rukuj njom na odgovaraju?i na?in
                System.Diagnostics.Debug.WriteLine($"Greška pri u?itavanju rezervacija za vozilo: {ex.Message}");
            }

            return lista;
        }

        public static List<Vozilo> UcitajVozila()
        {
            List<Vozilo> lista = new List<Vozilo>();

            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    string upit = "SELECT * FROM Vozilo";
                    OleDbCommand cmd = new OleDbCommand(upit, con);
                    con.Open();
                    OleDbDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        Vozilo v = new Vozilo
                        {
                            IdVozila = Convert.ToInt32(reader["id_vozila"]),
                            IdKategorije = Convert.ToInt32(reader["id_kategorije"]),
                            Naziv = reader["naziv"].ToString(),
                            Marka = reader["marka"].ToString(),
                            Model = reader["model"].ToString(),
                            GodinaProizvodnje = Convert.ToInt32(reader["godina_proizvodnje"]),
                            CenaPoSatu = Convert.ToDecimal(reader["cena_po_satu"])
                        };

                        lista.Add(v);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Greška pri u?itavanju vozila: {ex.Message}");
            }

            return lista;
        }
        
        public static bool DodajVozilo(Vozilo vozilo)
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    string query = "INSERT INTO Vozilo (id_kategorije, naziv, marka, model, godina_proizvodnje, cena_po_satu) " +
                                   "VALUES (?, ?, ?, ?, ?, ?)";
                    using (OleDbCommand cmd = new OleDbCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("?", vozilo.IdKategorije);
                        cmd.Parameters.AddWithValue("?", vozilo.Naziv);
                        cmd.Parameters.AddWithValue("?", vozilo.Marka);
                        cmd.Parameters.AddWithValue("?", vozilo.Model);
                        cmd.Parameters.AddWithValue("?", vozilo.GodinaProizvodnje);
                        cmd.Parameters.AddWithValue("?", vozilo.CenaPoSatu);

                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }
        
        public static Vozilo NajpopularnijeVozilo()
        {
            var rezervacije = UcitajRezervacije();
            if (rezervacije.Count == 0)
                return null;

            var vozila = UcitajVozila();

            var najpopularnijeId = rezervacije
                .GroupBy(r => r.IdVozila)
                .OrderByDescending(g => g.Count())
                .Select(g => g.Key)
                .FirstOrDefault();

            return vozila.FirstOrDefault(v => v.IdVozila == najpopularnijeId);
        }
        
        public static List<Klijent> UcitajKlijente()
        {
            List<Klijent> lista = new List<Klijent>();

            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT * FROM Klijent";

                    using (OleDbCommand cmd = new OleDbCommand(query, con))
                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Klijent k = new Klijent
                            {
                                IdKlijenta = reader.GetInt32(reader.GetOrdinal("id_klijenta")),
                                Ime = reader["ime"].ToString(),
                                Prezime = reader["prezime"].ToString(),
                                Adresa = reader["adresa"].ToString(),
                                Telefon = reader["telefon"].ToString(),
                                VozackaKategorija = reader["vozacka_kategorija"].ToString()
                            };
                            lista.Add(k);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Greška pri u?itavanju klijenata: {ex.Message}");
            }

            return lista;
        }
        
        public static bool DodajKlijenta(Klijent klijent)
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    string query = "INSERT INTO Klijent (ime, prezime, adresa, telefon, vozacka_kategorija) VALUES (?, ?, ?, ?, ?)";
                    using (OleDbCommand cmd = new OleDbCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("?", klijent.Ime);
                        cmd.Parameters.AddWithValue("?", klijent.Prezime);
                        cmd.Parameters.AddWithValue("?", klijent.Adresa);
                        cmd.Parameters.AddWithValue("?", klijent.Telefon);
                        cmd.Parameters.AddWithValue("?", klijent.VozackaKategorija);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch
            {
                return false;
            }
        }
        
        public static List<Rezervacija> UcitajRezervacije()
        {
            List<Rezervacija> lista = new List<Rezervacija>();

            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();

                    // Ažuriran upit sa JOIN-ovima za dobijanje svih povezanih informacija
                    string query = @"SELECT R.*, V.marka + ' ' + V.model AS voziloNaziv,
                            K.ime + ' ' + K.prezime AS klijentImePrezime,
                            Kat.naziv AS kategorijaNaziv
                            FROM (((Rezervacija R
                            INNER JOIN Vozilo V ON R.id_vozila = V.id_vozila)
                            INNER JOIN Klijent K ON R.id_klijenta = K.id_klijenta)
                            INNER JOIN Kategorija Kat ON V.id_kategorije = Kat.id_kategorije)
                            WHERE R.id_rezervacija > 0
                            ORDER BY R.datumVreme_pocetka DESC";

                    using (OleDbCommand cmd = new OleDbCommand(query, con))
                    using (OleDbDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Rezervacija r = new Rezervacija
                            {
                                IdRezervacije = reader["id_rezervacija"] == DBNull.Value ? 0 : Convert.ToInt32(reader["id_rezervacija"]),
                                IdVozila = reader["id_vozila"] == DBNull.Value ? 0 : Convert.ToInt32(reader["id_vozila"]),
                                IdKlijenta = reader["id_klijenta"] == DBNull.Value ? 0 : Convert.ToInt32(reader["id_klijenta"]),
                                DatumVremePocetka = reader["datumVreme_pocetka"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["datumVreme_pocetka"]),
                                DatumVremeKraja = reader["datumVreme_kraja"] == DBNull.Value ? DateTime.MinValue : Convert.ToDateTime(reader["datumVreme_kraja"]),
                                // Konvertuj Int32 iz baze podataka u decimal za C# model
                                Cena = reader["cena"] == DBNull.Value ? 0m : Convert.ToDecimal(Convert.ToInt32(reader["cena"])),
                                // Dodatna polja iz JOIN-ova
                                VoziloNaziv = reader["voziloNaziv"]?.ToString() ?? "",
                                KlijentImePrezime = reader["klijentImePrezime"]?.ToString() ?? "",
                                KategorijaNaziv = reader["kategorijaNaziv"]?.ToString() ?? ""
                            };

                            lista.Add(r);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Greška pri u?itavanju rezervacija: {ex.Message}");
            }

            return lista;
        }
        
        public static bool DodajRezervaciju(Rezervacija r)
        {
            try
            {
                // Zabeleži ulazne parametre za debug
                System.Diagnostics.Debug.WriteLine($"Dodavanje rezervacije - IdVozila: {r.IdVozila}, IdKlijenta: {r.IdKlijenta}, Pocetak: {r.DatumVremePocetka}, Kraj: {r.DatumVremeKraja}, Cena: {r.Cena}");
                
                // Testiranje postojanja datoteke baze podataka
                if (!File.Exists(putanjaBaze))
                {
                    System.Diagnostics.Debug.WriteLine($"GREŠKA: Baza podataka ne postoji na putanji: {putanjaBaze}");
                    return false;
                }
                
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    string upit = @"INSERT INTO Rezervacija 
                            (id_vozila, id_klijenta, datumVreme_pocetka, datumVreme_kraja, cena)
                            VALUES (?, ?, ?, ?, ?)";

                    using (OleDbCommand cmd = new OleDbCommand(upit, con))
                    {
                        var accessStart = FormatForAccess(r.DatumVremePocetka);
                        var accessEnd = FormatForAccess(r.DatumVremeKraja);
                        
                        // Koristi AddWithValue sa ? za OleDB kompatibilnost - isto kao u radnom kodu
                        cmd.Parameters.AddWithValue("?", r.IdVozila);
                        cmd.Parameters.AddWithValue("?", r.IdKlijenta);
                        cmd.Parameters.AddWithValue("?", accessStart);
                        cmd.Parameters.AddWithValue("?", accessEnd);
                        // KONVERTUJ DECIMAL U INT32 da odgovara šemi baze podataka (cena je Int32 u bazi)
                        cmd.Parameters.AddWithValue("?", Convert.ToInt32(r.Cena));

                        System.Diagnostics.Debug.WriteLine($"SQL Query: {upit}");
                        System.Diagnostics.Debug.WriteLine($"Parameters: IdVozila={r.IdVozila}, IdKlijenta={r.IdKlijenta}, Start={accessStart}, End={accessEnd}, Cena={Convert.ToInt32(r.Cena)} (converted to Int32)");
                        
                        try
                        {
                            con.Open();
                            System.Diagnostics.Debug.WriteLine("Connection opened successfully");
                        }
                        catch (Exception conEx)
                        {
                            System.Diagnostics.Debug.WriteLine($"GREŠKA pri otvaranju konekcije: {conEx.Message}");
                            throw;
                        }
                        
                        int result = cmd.ExecuteNonQuery();
                        System.Diagnostics.Debug.WriteLine($"ExecuteNonQuery result: {result}");
                        
                        return result > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                // Detaljno beleženje grešaka
                System.Diagnostics.Debug.WriteLine($"GREŠKA pri dodavanju rezervacije: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    System.Diagnostics.Debug.WriteLine($"Inner exception: {ex.InnerException.Message}");
                }
                return false;
            }
        }
        
        public static bool AzurirajRezervaciju(Rezervacija r)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"Ažuriranje rezervacije - IdRezervacija: {r.IdRezervacije}, IdVozila: {r.IdVozila}, IdKlijenta: {r.IdKlijenta}");
                
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    string upit = @"UPDATE Rezervacija SET 
                            id_vozila = ?, 
                            id_klijenta = ?, 
                            datumVreme_pocetka = ?, 
                            datumVreme_kraja = ?, 
                            cena = ?
                            WHERE id_rezervacija = ?";

                    using (OleDbCommand cmd = new OleDbCommand(upit, con))
                    {
                        var accessStart = FormatForAccess(r.DatumVremePocetka);
                        var accessEnd = FormatForAccess(r.DatumVremeKraja);
                        
                        // Koristi AddWithValue sa ? za OleDB kompatibilnost - isto kao u radnom kodu
                        cmd.Parameters.AddWithValue("?", r.IdVozila);
                        cmd.Parameters.AddWithValue("?", r.IdKlijenta);
                        cmd.Parameters.AddWithValue("?", accessStart);
                        cmd.Parameters.AddWithValue("?", accessEnd);
                        // KONVERTUJ DECIMAL U INT32 da odgovara šemi baze podataka (cena je Int32 u bazi)
                        cmd.Parameters.AddWithValue("?", Convert.ToInt32(r.Cena));
                        cmd.Parameters.AddWithValue("?", r.IdRezervacije);

                        con.Open();
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                // Zabeleži grešku ili rukuj njom na odgovaraju?i na?in
                System.Diagnostics.Debug.WriteLine($"Greška pri ažuriranju rezervacije: {ex.Message}");
                return false;
            }
        }
        
        public static bool ObrisiRezervaciju(int idRezervacije)
        {
            try
            {
                using (OleDbConnection con = new OleDbConnection(connectionString))
                {
                    con.Open();
                    string query = "DELETE FROM Rezervacija WHERE id_rezervacija = ?";
                    using (OleDbCommand cmd = new OleDbCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("?", idRezervacije);
                        return cmd.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                // Zabeleži grešku ili rukuj njom na odgovaraju?i na?in
                System.Diagnostics.Debug.WriteLine($"Greška pri brisanju rezervacije: {ex.Message}");
                return false;
            }
        }
    }
}
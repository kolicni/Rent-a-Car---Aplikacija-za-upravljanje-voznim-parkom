# Rent a Car - Aplikacija za upravljanje voznim parkom

## Opis projekta

Rent a Car je desktop aplikacija razvijena u C# .NET 8 pomoću Windows Forms tehnologije. Aplikacija služi za upravljanje voznim parkom kompanije za iznajmljivanje vozila, omogućavajući kompletno upravljanje vozilima, klijentima, rezervacijama i izveštajima.

## Funkcionalnosti

### Osnovno upravljanje
- **Upravljanje vozilima**: Pregled, dodavanje i upravljanje vozilima po kategorijama
- **Upravljanje klijentima**: Dodavanje novih klijenata sa osnovnim informacijama
- **Upravljanje rezervacijama**: Kreiranje, izmena i brisanje rezervacija
- **Filtriranje vozila**: Pretraga vozila po kategoriji, cenovnom opsegu i dostupnosti

### Rezervacije
- Kreiranje novih rezervacija sa proverom dostupnosti vozila
- Automatsko računanje cene na osnovu trajanja iznajmljivanja
- Prikaz konfliktnih rezervacija u slučaju nedostupnosti vozila
- Izmena postojećih rezervacija
- Brisanje rezervacija

### Izveštaji i statistike
- Pregled svih rezervacija sa mogućnostima filtriranja
- Generisanje statističkih izveštaja po kategorijama vozila
- Tekstualni grafički prikaz statistika rezervacija
- Prikaz najpopularnijih vozila

### Dodatne funkcionalnosti
- Animacija za prikaz najpopularnijeg vozila na glavnoj formi
- Intuitivni korisnički interfejs sa jasnim navigacionim opcijama
- Robust error handling sa informaticnim porukama

## Tehnički zahtevi

### Sistemski zahtevi
- **Operativni sistem**: Windows 10 ili noviji
- **.NET Framework**: .NET 8.0
- **Baza podataka**: Microsoft Access Database Engine

### Zavisnosti
- System.Data.OleDb (verzija 8.0.0)
- Windows Forms (.NET 8)

## Instalacija

### Korak 1: Instaliranje Microsoft Access Database Engine
Preuzimite i instalirajte Microsoft Access Database Engine sa:
https://www.microsoft.com/en-us/download/details.aspx?id=54920


### Korak 2: Postavljanje baze podataka
1. Proverite da li se datoteka `RentACarDB.accdb` nalazi u root folderu projekta
2. Aplikacija će automatski pokušati da pronađe bazu na sledećim lokacijama:
   - `{ApplicationStartupPath}/../../../RentACarDB.accdb`
   - `{ApplicationStartupPath}/RentACarDB.accdb`
   - `{CurrentDirectory}/RentACarDB.accdb`


## Struktura projekta

```
Projekat2/
├── Data/
│   └── DatabaseHelper.cs      # Klasa za rad sa bazom podataka
├── Models/
│   ├── Kategorija.cs         # Model za kategorije vozila
│   ├── Klijent.cs           # Model za klijente
│   ├── Rezervacija.cs       # Model za rezervacije
│   └── Vozilo.cs            # Model za vozila
├── Forms/
│   ├── Form1.cs             # Glavna forma aplikacije
│   ├── FormRezervacija.cs   # Forma za kreiranje/izmenu rezervacija
│   ├── FormKlijent.cs       # Forma za dodavanje klijenata
│   ├── FormRezervacije.cs   # Forma za pregled rezervacija
│   └── FormIzvestaji.cs     # Forma za izveštaje
├── RentACarDB.accdb         # Access baza podataka
└── Program.cs               # Ulazna tačka aplikacije
```

## Baza podataka

Aplikacija koristi Microsoft Access bazu podataka sa sledećim tabelama:

- **Kategorija**: Kategorije vozila (Ekonomska, Srednja, Luksuzna, SUV)
- **Vozilo**: Informacije o vozilima (marka, model, godina, cena po satu)
- **Klijent**: Podaci o klijentima (ime, prezime, adresa, telefon, vozačka kategorija)
- **Rezervacija**: Rezervacije vozila (datumi, klijent, vozilo, cena)

## Korišćenje aplikacije

### Glavna forma
- Pregled dostupnih vozila sa mogućnostima filtriranja
- Kreiranje novih rezervacija klikom na "Rezerviši" dugme
- Pristup ostalim formama preko navigacijskih dugmića

### Kreiranje rezervacije
1. Izaberite vozilo iz liste
2. Odaberite klijenta ili dodajte novog
3. Postavite datum i vreme početka i kraja iznajmljivanja
4. Proverite automatski izračunatu cenu
5. Sačuvajte rezervaciju

### Upravljanje rezervacijama
- Pregled svih rezervacija u tabeli
- Izmena postojećih rezervacija
- Brisanje rezervacija sa potvrdom

### Izveštaji
- Filtriranje rezervacija po datumu
- Generisanje statistika po kategorijama vozila
- Prikaz ukupne zarade i broja rezervacija

## Rešavanje problema

### Problem sa bazom podataka
Ako se pojavljuje greška pri povezivanju sa bazom:
1. Proverite da li je Microsoft Access Database Engine instaliran
2. Proverite da li se datoteka RentACarDB.accdb nalazi na očekivanoj lokaciji
3. Proverite prava pristupa datoteci
4. U slučaju 32-bit/64-bit problema, instalirajte odgovarajuću verziju Database Engine-a

### Greške pri radu sa rezervacijama
- Proverite da li su svi potrebni podaci uneti
- Proverite da li je vozilo dostupno u izabranom vremenskom periodu
- Proverite da li je datum početka rezervacije u budućnosti

using System;

class PracownikFirmy
{
    // Pola
    public string imie;
    public string nazwisko;
    public string stanowisko;
    public DateTime dataUrodzenia;
    public string adres;
    public string numerTelefonu;
    public string email;
    public DateTime dataZatrudnienia;
    public double wynagrodzenie;
    public string dzial;
    private int dniUrlopu; // liczba dni urlopu dostępna dla pracownika
    private bool zatrudniony;

    // Konstruktor
    public PracownikFirmy(string imie, string nazwisko, string stanowisko, DateTime dataUrodzenia, string adres,
                           string numerTelefonu, string email, DateTime dataZatrudnienia, double wynagrodzenie,
                           string dzial, int dniUrlopu)
    {
        this.imie = imie;
        this.nazwisko = nazwisko;
        this.stanowisko = stanowisko;
        this.dataUrodzenia = dataUrodzenia;
        this.adres = adres;
        this.numerTelefonu = numerTelefonu;
        this.email = email;
        this.dataZatrudnienia = dataZatrudnienia;
        this.wynagrodzenie = wynagrodzenie;
        this.dzial = dzial;
        this.dniUrlopu = dniUrlopu;
        this.zatrudniony = true;
    }

    // Metody

    public void ZlozWniosekUrlopowy(int liczbaDni)
    {
        if (!zatrudniony)
        {
            Console.WriteLine("Pracownik nie jest zatrudniony.");
            return;
        }

        if (liczbaDni <= dniUrlopu)
        {
            dniUrlopu -= liczbaDni;
            Console.WriteLine("Wniosek urlopowy zaakceptowany. Pozostale dni urlopu: " + dniUrlopu);
        }
        else
        {
            Console.WriteLine("Brak wystarczajacej liczby dni urlopu.");
        }
    }

    public void WygenerujUmowe()
    {
        if (!zatrudniony)
        {
            Console.WriteLine("Pracownik nie jest zatrudniony. Nie mozna wygenerowac umowy.");
            return;
        }

        Console.WriteLine("Wygenerowano umowe dla " + imie + " " + nazwisko + " na stanowisko: " + stanowisko);
    }

    public void Podwyzka(double kwota)
    {
        if (!zatrudniony)
        {
            Console.WriteLine("Pracownik nie jest zatrudniony. Podwyzka niemozliwa.");
            return;
        }

        wynagrodzenie += kwota;
        Console.WriteLine("Wynagrodzenie zostalo zwiekszone o " + kwota + ". Nowe wynagrodzenie: " + wynagrodzenie);
    }

    public void Zwolnij()
    {
        zatrudniony = false;
        Console.WriteLine("Pracownik " + imie + " " + nazwisko + " zostal zwolniony.");
    }
}
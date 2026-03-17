class Program
{
    static void Main(string[] args)
    {
        PracownikFirmy pracownik1 = new PracownikFirmy(
            "Anna",
            "Nowak",
            "Programista",
            new DateTime(1992, 3, 15),
            "ul. Zielona 12, Krakow",
            "987654321",
            "anna.nowak@example.com",
            new DateTime(2020, 6, 1),
            8000.0,
            "IT",
            20
        );

        pracownik1.WygenerujUmowe();
        pracownik1.ZlozWniosekUrlopowy(5);
        pracownik1.Podwyzka(500);
        pracownik1.Zwolnij();
        pracownik1.ZlozWniosekUrlopowy(3); // pokazanie reakcji po zwolnieniu
    }
}
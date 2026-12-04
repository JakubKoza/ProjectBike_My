namespace ProjectBike.Desktop.Blazor.Models;

public record ClientItem(
    int Id,
    string Initials,
    string FirstName,
    string LastName,
    string Email,
    string Phone,
    string City,
    int ActiveRentals,
    DateOnly Joined)
{
    public string FullName => $"{FirstName} {LastName}";
}

public record BikeItem(
    int Id,
    string Number,
    string Brand,
    string Model,
    string Type,
    string Warehouse,
    bool IsAvailable);

public record RentalItem(
    int Id,
    string Number,
    string ClientName,
    string BikeName,
    DateOnly StartDate,
    DateOnly EndDate)
{
    public int Days => EndDate.DayNumber - StartDate.DayNumber;
}

public static class DemoData
{
    public static List<ClientItem> Clients { get; } =
    [
        new(1, "AK", "Anna", "Kowalska", "anna.kowalska@gmail.com", "+48 512 648 921", "Warszawa", 2, new(2024, 4, 12)),
        new(2, "MN", "Michał", "Nowak", "michal.nowak@gmail.com", "+48 698 121 440", "Kraków", 1, new(2024, 3, 28)),
        new(3, "ZL", "Zofia", "Lewandowska", "zofia.lewandowska@gmail.com", "+48 502 377 812", "Gdańsk", 0, new(2024, 3, 15)),
        new(4, "PW", "Piotr", "Wiśniewski", "piotr.wisniewski@gmail.com", "+48 728 905 116", "Poznań", 1, new(2024, 3, 7)),
        new(5, "KM", "Karolina", "Mazur", "karolina.mazur@gmail.com", "+48 606 489 350", "Wrocław", 0, new(2024, 2, 21))
    ];

    public static List<BikeItem> Bikes { get; } =
    [
        new(1, "RB-1042", "Trek", "Marlin 7", "Górski", "Warszawa", true),
        new(2, "RB-1038", "Giant", "Escape 2", "Miejski", "Warszawa", false),
        new(3, "RB-1035", "Cannondale", "Topstone 4", "Gravel", "Kraków", true),
        new(4, "RB-1029", "Specialized", "Sirrus X 3.0", "Crossowy", "Gdańsk", true),
        new(5, "RB-1024", "Kross", "Trans 5.0", "Trekkingowy", "Poznań", false)
    ];

    public static List<RentalItem> Rentals { get; } =
    [
        new(1, "WYP-0842", "Anna Kowalska", "Trek Marlin 7", new(2024, 6, 18), new(2024, 6, 22)),
        new(2, "WYP-0839", "Michał Nowak", "Giant Escape 2", new(2024, 6, 17), new(2024, 6, 20)),
        new(3, "WYP-0833", "Piotr Wiśniewski", "Kross Trans 5.0", new(2024, 6, 15), new(2024, 6, 22))
    ];
}

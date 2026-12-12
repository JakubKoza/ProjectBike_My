namespace ProjectBike.Desktop.Blazor.Models;

public class ClientItem
{
    public int Id { get; set; }
    public string Initials { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string City { get; set; }
    public int ActiveRentals { get; set; }
    public DateOnly Joined { get; set; }

    public string FullName
    {
        get
        {
            return FirstName + " " + LastName;
        }
    }

    public ClientItem(
        int id,
        string initials,
        string firstName,
        string lastName,
        string email,
        string phone,
        string city,
        int activeRentals,
        DateOnly joined)
    {
        Id = id;
        Initials = initials;
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Phone = phone;
        City = city;
        ActiveRentals = activeRentals;
        Joined = joined;
    }
}

public class BikeItem
{
    public int Id { get; set; }
    public string Number { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }
    public string Type { get; set; }
    public string Warehouse { get; set; }
    public bool IsAvailable { get; set; }

    public BikeItem(
        int id,
        string number,
        string brand,
        string model,
        string type,
        string warehouse,
        bool isAvailable)
    {
        Id = id;
        Number = number;
        Brand = brand;
        Model = model;
        Type = type;
        Warehouse = warehouse;
        IsAvailable = isAvailable;
    }
}

public class RentalItem
{
    public int Id { get; set; }
    public string Number { get; set; }
    public string ClientName { get; set; }
    public string BikeName { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }

    public int Days
    {
        get
        {
            return EndDate.DayNumber - StartDate.DayNumber;
        }
    }

    public RentalItem(
        int id,
        string number,
        string clientName,
        string bikeName,
        DateOnly startDate,
        DateOnly endDate)
    {
        Id = id;
        Number = number;
        ClientName = clientName;
        BikeName = bikeName;
        StartDate = startDate;
        EndDate = endDate;
    }
}

public static class DemoData
{
    public static List<ClientItem> Clients { get; } = new List<ClientItem>
    {
        new ClientItem(1, "AK", "Anna", "Kowalska", "anna.kowalska@gmail.com", "+48 512 648 921", "Warszawa", 2, new DateOnly(2024, 4, 12)),
        new ClientItem(2, "MN", "Michał", "Nowak", "michal.nowak@gmail.com", "+48 698 121 440", "Kraków", 1, new DateOnly(2024, 3, 28)),
        new ClientItem(3, "ZL", "Zofia", "Lewandowska", "zofia.lewandowska@gmail.com", "+48 502 377 812", "Gdańsk", 0, new DateOnly(2024, 3, 15)),
        new ClientItem(4, "PW", "Piotr", "Wiśniewski", "piotr.wisniewski@gmail.com", "+48 728 905 116", "Poznań", 1, new DateOnly(2024, 3, 7)),
        new ClientItem(5, "KM", "Karolina", "Mazur", "karolina.mazur@gmail.com", "+48 606 489 350", "Wrocław", 0, new DateOnly(2024, 2, 21)),
        new ClientItem(6, "TW", "Tomasz", "Wójcik", "tomasz.wojcik@gmail.com", "+48 501 234 567", "Warszawa", 1, new DateOnly(2024, 5, 3)),
        new ClientItem(7, "MK", "Magdalena", "Kamińska", "magdalena.kaminska@wp.pl", "+48 602 345 678", "Kraków", 0, new DateOnly(2024, 5, 11)),
        new ClientItem(8, "JZ", "Jakub", "Zieliński", "jakub.zielinski@onet.pl", "+48 513 456 789", "Gdańsk", 2, new DateOnly(2024, 4, 29)),
        new ClientItem(9, "NS", "Natalia", "Szymańska", "natalia.szymanska@gmail.com", "+48 694 567 890", "Poznań", 0, new DateOnly(2024, 4, 18)),
        new ClientItem(10, "KD", "Kamil", "Dąbrowski", "kamil.dabrowski@gmail.com", "+48 725 678 901", "Wrocław", 1, new DateOnly(2024, 4, 5)),
        new ClientItem(11, "WK", "Weronika", "Kozłowska", "weronika.kozlowska@o2.pl", "+48 506 789 012", "Łódź", 0, new DateOnly(2024, 3, 22)),
        new ClientItem(12, "MJ", "Mateusz", "Jankowski", "mateusz.jankowski@gmail.com", "+48 607 890 123", "Katowice", 1, new DateOnly(2024, 3, 19)),
        new ClientItem(13, "AP", "Aleksandra", "Piotrowska", "aleksandra.piotrowska@gmail.com", "+48 518 901 234", "Lublin", 0, new DateOnly(2024, 3, 2)),
        new ClientItem(14, "SG", "Sebastian", "Grabowski", "sebastian.grabowski@wp.pl", "+48 699 012 345", "Szczecin", 2, new DateOnly(2024, 2, 27)),
        new ClientItem(15, "JN", "Julia", "Nowakowska", "julia.nowakowska@gmail.com", "+48 730 123 456", "Bydgoszcz", 0, new DateOnly(2024, 2, 14)),
        new ClientItem(16, "DP", "Dawid", "Pawłowski", "dawid.pawlowski@onet.pl", "+48 504 223 344", "Warszawa", 1, new DateOnly(2024, 2, 8)),
        new ClientItem(17, "MM", "Martyna", "Michalska", "martyna.michalska@gmail.com", "+48 605 334 455", "Kraków", 0, new DateOnly(2024, 1, 29)),
        new ClientItem(18, "ŁK", "Łukasz", "Król", "lukasz.krol@gmail.com", "+48 516 445 566", "Gdynia", 1, new DateOnly(2024, 1, 21)),
        new ClientItem(19, "ZW", "Zuzanna", "Wieczorek", "zuzanna.wieczorek@o2.pl", "+48 697 556 677", "Rzeszów", 0, new DateOnly(2024, 1, 15)),
        new ClientItem(20, "BJ", "Bartosz", "Jabłoński", "bartosz.jablonski@gmail.com", "+48 721 667 788", "Toruń", 0, new DateOnly(2024, 1, 9)),
        new ClientItem(21, "KW", "Klaudia", "Wróbel", "klaudia.wrobel@wp.pl", "+48 509 778 899", "Olsztyn", 1, new DateOnly(2023, 12, 28)),
        new ClientItem(22, "PM", "Patryk", "Malinowski", "patryk.malinowski@gmail.com", "+48 608 889 900", "Kielce", 0, new DateOnly(2023, 12, 19)),
        new ClientItem(23, "SO", "Sylwia", "Olszewska", "sylwia.olszewska@gmail.com", "+48 517 990 011", "Opole", 1, new DateOnly(2023, 12, 10)),
        new ClientItem(24, "MS", "Maciej", "Stępień", "maciej.stepien@onet.pl", "+48 692 101 202", "Białystok", 0, new DateOnly(2023, 12, 3)),
        new ClientItem(25, "EG", "Emilia", "Górska", "emilia.gorska@gmail.com", "+48 733 212 313", "Warszawa", 0, new DateOnly(2023, 11, 24))
    };

    public static List<BikeItem> Bikes { get; } = new List<BikeItem>
    {
        new BikeItem(1, "RB-1001", "Trek", "Marlin 7", "Górski", "Warszawa", false),
        new BikeItem(2, "RB-1002", "Trek", "Marlin 6", "Górski", "Warszawa", true),
        new BikeItem(3, "RB-1003", "Trek", "X-Caliber 8", "Górski", "Warszawa", false),
        new BikeItem(4, "RB-1004", "Kross", "Level 5.0", "Górski", "Warszawa", true),
        new BikeItem(5, "RB-1005", "Kross", "Hexagon 6.0", "Górski", "Warszawa", false),
        new BikeItem(6, "RB-1006", "Giant", "Talon 2", "Górski", "Warszawa", true),
        new BikeItem(7, "RB-1007", "Scott", "Aspect 950", "Górski", "Warszawa", false),
        new BikeItem(8, "RB-1008", "Cube", "Attention Pro", "Górski", "Warszawa", true),
        new BikeItem(9, "RB-1009", "Merida", "Big.Nine 300", "Górski", "Warszawa", false),

        new BikeItem(10, "RB-2001", "Cannondale", "Topstone 4", "Gravel", "Warszawa", false),
        new BikeItem(11, "RB-2002", "Cannondale", "Topstone 3", "Gravel", "Warszawa", true),
        new BikeItem(12, "RB-2003", "Rondo", "Ruut AL2", "Gravel", "Warszawa", false),
        new BikeItem(13, "RB-2004", "Kross", "Esker 2.0", "Gravel", "Warszawa", true),
        new BikeItem(14, "RB-2005", "Kross", "Esker 4.0", "Gravel", "Warszawa", false),
        new BikeItem(15, "RB-2006", "Giant", "Revolt 2", "Gravel", "Warszawa", true),
        new BikeItem(16, "RB-2007", "Trek", "Checkpoint ALR 4", "Gravel", "Warszawa", false),
        new BikeItem(17, "RB-2008", "Specialized", "Diverge E5", "Gravel", "Warszawa", true),

        new BikeItem(18, "RB-3001", "Specialized", "Sirrus X 3.0", "Crossowy", "Warszawa", false),
        new BikeItem(19, "RB-3002", "Giant", "Roam 2", "Crossowy", "Warszawa", false),
        new BikeItem(20, "RB-3003", "Giant", "Escape 2", "Crossowy", "Warszawa", false),
        new BikeItem(21, "RB-3004", "Trek", "Dual Sport 2", "Crossowy", "Warszawa", true),
        new BikeItem(22, "RB-3005", "Kross", "Evado 5.0", "Crossowy", "Warszawa", false),
        new BikeItem(23, "RB-3006", "Unibike", "Crossfire", "Crossowy", "Warszawa", true),
        new BikeItem(24, "RB-3007", "Merida", "Crossway 100", "Crossowy", "Warszawa", false),
        new BikeItem(25, "RB-3008", "Cube", "Nature Pro", "Crossowy", "Warszawa", true)
    };

    public static List<RentalItem> Rentals { get; } = new List<RentalItem>
    {
        new RentalItem(1, "WYP-0842", "Anna Kowalska", "Trek Marlin 7", new DateOnly(2024, 6, 18), new DateOnly(2024, 6, 22)),
        new RentalItem(2, "WYP-0841", "Anna Kowalska", "Cannondale Topstone 4", new DateOnly(2024, 6, 18), new DateOnly(2024, 6, 21)),
        new RentalItem(3, "WYP-0840", "Michał Nowak", "Giant Escape 2", new DateOnly(2024, 6, 17), new DateOnly(2024, 6, 20)),
        new RentalItem(4, "WYP-0839", "Piotr Wiśniewski", "Kross Hexagon 6.0", new DateOnly(2024, 6, 16), new DateOnly(2024, 6, 22)),
        new RentalItem(5, "WYP-0838", "Tomasz Wójcik", "Trek X-Caliber 8", new DateOnly(2024, 6, 16), new DateOnly(2024, 6, 19)),
        new RentalItem(6, "WYP-0837", "Jakub Zieliński", "Rondo Ruut AL2", new DateOnly(2024, 6, 15), new DateOnly(2024, 6, 20)),
        new RentalItem(7, "WYP-0836", "Jakub Zieliński", "Specialized Sirrus X 3.0", new DateOnly(2024, 6, 15), new DateOnly(2024, 6, 18)),
        new RentalItem(8, "WYP-0835", "Kamil Dąbrowski", "Scott Aspect 950", new DateOnly(2024, 6, 14), new DateOnly(2024, 6, 21)),
        new RentalItem(9, "WYP-0834", "Mateusz Jankowski", "Kross Esker 4.0", new DateOnly(2024, 6, 14), new DateOnly(2024, 6, 17)),
        new RentalItem(10, "WYP-0833", "Sebastian Grabowski", "Trek Checkpoint ALR 4", new DateOnly(2024, 6, 13), new DateOnly(2024, 6, 20)),
        new RentalItem(11, "WYP-0832", "Sebastian Grabowski", "Giant Roam 2", new DateOnly(2024, 6, 13), new DateOnly(2024, 6, 19)),
        new RentalItem(12, "WYP-0831", "Dawid Pawłowski", "Merida Big.Nine 300", new DateOnly(2024, 6, 12), new DateOnly(2024, 6, 16)),
        new RentalItem(13, "WYP-0830", "Łukasz Król", "Kross Evado 5.0", new DateOnly(2024, 6, 12), new DateOnly(2024, 6, 18)),
        new RentalItem(14, "WYP-0829", "Klaudia Wróbel", "Merida Crossway 100", new DateOnly(2024, 6, 11), new DateOnly(2024, 6, 15))
    };
}

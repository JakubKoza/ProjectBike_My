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
        new ClientItem(5, "KM", "Karolina", "Mazur", "karolina.mazur@gmail.com", "+48 606 489 350", "Wrocław", 0, new DateOnly(2024, 2, 21))
    };

    public static List<BikeItem> Bikes { get; } = new List<BikeItem>
    {
        new BikeItem(1, "RB-1042", "Trek", "Marlin 7", "Górski", "Warszawa", true),
        new BikeItem(2, "RB-1038", "Giant", "Escape 2", "Miejski", "Warszawa", false),
        new BikeItem(3, "RB-1035", "Cannondale", "Topstone 4", "Gravel", "Kraków", true),
        new BikeItem(4, "RB-1029", "Specialized", "Sirrus X 3.0", "Crossowy", "Gdańsk", true),
        new BikeItem(5, "RB-1024", "Kross", "Trans 5.0", "Trekkingowy", "Poznań", false)
    };

    public static List<RentalItem> Rentals { get; } = new List<RentalItem>
    {
        new RentalItem(1, "WYP-0842", "Anna Kowalska", "Trek Marlin 7", new DateOnly(2024, 6, 18), new DateOnly(2024, 6, 22)),
        new RentalItem(2, "WYP-0839", "Michał Nowak", "Giant Escape 2", new DateOnly(2024, 6, 17), new DateOnly(2024, 6, 20)),
        new RentalItem(3, "WYP-0833", "Piotr Wiśniewski", "Kross Trans 5.0", new DateOnly(2024, 6, 15), new DateOnly(2024, 6, 22))
    };
}

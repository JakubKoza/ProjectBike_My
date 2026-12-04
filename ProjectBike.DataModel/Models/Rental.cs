using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectBike.DataModel.Models
{
    public class Rental // klasa służy do zarządzania wypożyczaniem aut
    {
        public int Id { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public double TotalPrice { get; set; }
        public int ClientId { get; set; }
        public int BikeId { get; set; }
        public int EmployeeId { get; set; }

        //public List<RentalPart> RentalParts { get; set; } = new();// Kompozycja – wypożyczenie zawiera konkretne części
    }
}

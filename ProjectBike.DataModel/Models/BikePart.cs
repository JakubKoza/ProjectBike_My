using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectBike.DataModel.Models
{
    public class BikePart // Części do roweru
    {
        public int ID { get; set; } // numer części
        public int BikeId { get; set; } // id_roweru
        public int PartId { get; set; }  // id_części

    }
}

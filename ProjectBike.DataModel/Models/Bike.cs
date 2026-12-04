using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectBike.DataModel.Models
{
    public class Bike // Rowery
    {
        public int Id { get; set; } // id_roweru
        public string Brand { get; set; } // trek, marin, itp
        public string Model { get; set; } // remedy, slash, jakiś gravel
        public string Type { get; set; } //, downhill, enduro, gravel
        public bool IsAvailable { get; set; } // 0 - free, 1 - zajęty

        //public Warehouse Warehouse { get; set; } // relacja z garażem
        //public List<BikePart> BikeParts { get; set; } = new(); // Kompozycja. Rower ma swoje części
    }
}

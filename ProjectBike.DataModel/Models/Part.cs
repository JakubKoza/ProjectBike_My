using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectBike.DataModel.Models
{
    public class Part // Części rowerowe (wszystkie)
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }

        //public Warehouse Warehouse { get; set; } Relacja z garażem

    }
}

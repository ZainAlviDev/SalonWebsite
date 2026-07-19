using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalonWebsite.Models
{
    public class Packages
    {
        public int PackageID { get; set; }
        public string PackageName { get; set; }
        public int ServiceID { get; set; }
        public string Description { get; set; }
        public string Price { get; set; }


    }
}

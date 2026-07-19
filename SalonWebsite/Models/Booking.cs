using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalonWebsite.Models
{
    public class Booking
    {
        public int BookingID { get; set; }
        public int UserID { get; set; }
        public int DealID { get; set; }

        public int PackageID { get; set; }
        public string BDate { get; set; }
        public string Type { get; set; }

        public string CDate { get; set; }
        public string BTime{ get; set; }
        public string BStatus { get; set; }
        public string BName { get; set; }

        public string BContact { get; set; }





    }
}

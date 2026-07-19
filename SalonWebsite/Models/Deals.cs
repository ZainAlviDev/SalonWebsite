using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SalonWebsite.Models
{
    public class Deals
    {
        public int DealID { get; set; }
        public string DealName { get; set; }
        public string Price { get; set; }
        public string Description { get; set; }
        public string FromDate { get; set; }
        public string ToDate { get; set; }
        public string Photo { get; set; }
        public int SalonID { get; set; }


    }
}

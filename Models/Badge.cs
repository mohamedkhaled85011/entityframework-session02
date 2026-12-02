using EFCore02.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore02.Modles
{
    internal class Badge
    {
        public int Id { get; set; }

        public int BadgeNumber { get; set; }

        public DateTime IssuedDate { get; set; }
        public BadgeTier Tier { get; set; }
        public int AttId { get; set; }
        public Attendee Attendee { get; set; }
    }
}

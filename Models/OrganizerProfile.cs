using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore02.Modles
{
    internal class OrganizerProfile
    {
        public int Id { get; set; }

        public string Bio { get; set; }

        public string Website { get; set; }

        public string Logo { get; set; }
        public int OrgId { get; set; }
        public Organizer Organizer { get; set; }
    }
}

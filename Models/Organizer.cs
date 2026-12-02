using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore02.Modles
{
    //Maximum lengths: organizer name 100 and company name 150; 
    //Required: the organizer name,
    //The table of Organizer is named EventOrganizers.
    [Table("EventOrganizers")]
    internal class Organizer
    {

        public int OrganizerId { get; set; }
        [MaxLength(100)]
        [Required]
        public string OrganizerName { get; set; }
        [MaxLength(150)]
        public string? CompanyName { get; set; }
        public bool IsVerified { get; set; }
        public OrganizerProfile OrganizerProfile { get; set; }

        public ICollection<Event> Events { get; set; }




    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore02.Modles
{
    //Maximum lengths: attendee full name 150, 
    //email 200, street 150, city 100, country 100 and postal code 20.
    //Required: the attendee full name, email, street, city, country 
    //and postal code.The company name is optional
    // The attendee postal code is stored in a column named ZipCode
    /*Attendee has a read-only FullAddress property (street, city, country and postal code 
      in one text) that must NOT become a column*/
    internal class Attendee
    {
        public int AttendeeId { get; set; }
        [MaxLength(150)]
        [Required]
        public string FullName { get; set; }
        [MaxLength(200)]
        [Required]
        public string Email { get; set; }
        [MaxLength(150)]
        [Required]
        public string Street { get; set; }
        [MaxLength(100)]
        [Required]
        public string City { get; set; }
        [MaxLength(100)]
        [Required]
        public string Country { get; set; }
        [MaxLength(20)]
        [Column("ZipCode")]
        public string PostalCode { get; set; }
        [NotMapped]
        public string FullAddress => $"{Street}, {City}, {Country}, {PostalCode}";
   public Badge Badge { get; set; }
    }
}

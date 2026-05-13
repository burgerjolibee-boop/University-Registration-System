using System;

namespace University_Registration_System.Models
{
    public class Registration
    {
        public int RegistrationId { get; set; }
        public int StudentId { get; set; }
        public int OfferingId { get; set; }
        public DateTime DateRegistered { get; set; }
        public string Status { get; set; }
        public string Remarks { get; set; }
    }
}
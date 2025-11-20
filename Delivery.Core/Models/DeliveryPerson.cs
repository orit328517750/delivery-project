using System.ComponentModel.DataAnnotations;

namespace DeliveryProject.Core.Models
{
    public class DeliveryPerson
    {

        public int DeliveryPersonId { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string WorkDays { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }

    }
}

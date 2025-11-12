using System.ComponentModel.DataAnnotations;

namespace DeliveryProject.Classes
{
    public class Package
    {


        public int Id { get; set; }
        public double Weight { get; set; } // משקל
        public string SenderName { get; set; } // שם שולח
        public DateTime SendDate { get; set; } // תאריך שליחה
        public bool IsSentToRecipient { get; set; } // חבילה נשלחה לנמען



    }
}

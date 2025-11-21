namespace WebApp_4_group_proj.Models
{
    public class Booking
    {
            public int id { get; set; }
            public int flightId { get; set; }
            public int passengerId { get; set; }
            public DateTime bookingTime { get; set; }

    }
}

namespace WebApp_4_group_proj.Models
{
    public class Flight
    {
            public int id { get; set; }
            public int flightNumber { get; set; }
            public string origin { get; set; }
            public string destination { get; set; }
            public DateTime departureTime { get; set; }
            public DateTime arrivalTime { get; set; }
    }
}

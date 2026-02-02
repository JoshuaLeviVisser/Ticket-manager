using System;

namespace Ticket_Tracker.Models
{
    // Priority can only be these 3 things. Enums = Pop-up bowling rails
    public enum TicketPriority
    {
        Low,
        Medium,
        High
    }
    
    //Status can also only be these. Enum rails
    public enum TicketStatus
    {
        Open,
        Busy,
        Closed
    }

    public class Ticket
    {
        //ID needs to be readable and writable
        public int Id { get; set; }
        //Title cant be null
        public string Title { get; set; } = string.Empty;
        //Desc. can't be null
        public string Description { get; set; } = string.Empty;
        //Grabs one of the enums but leaves it writable
        public TicketPriority Priority { get; set; }
        //Status is set open at creation by default.
        public TicketStatus Status { get; set; } = TicketStatus.Open;
        //Timestamp
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
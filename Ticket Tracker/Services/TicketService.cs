using System;
using System.Collections.Generic;
using System.Linq;
using Ticket_Tracker.Models;


namespace Ticket_Tracker.Services
{
    public class TicketService
    {
        //Making a new list that stores tickets securely. Stops fuckups.
        private readonly List<Ticket> _tickets = new List<Ticket>();
        // Assigning unique ID to tickets.
        private int _nextId = 1;

        //Ticket creation method. Make, store and give it back.
        public Ticket CreateTicket(string title, string description, TicketPriority priority)
        {
            var ticket = new Ticket
            {
                Id = _nextId++,
                Title = title,
                Description = description,
                Priority = priority
            };

            //ticket now actually exists and can be used.
            _tickets.Add(ticket);
            return ticket;
        }

        //NOTE: This returns the ACTUAL list and not a safe copy
        public List<Ticket> GetAllTickets()
        {
            return _tickets;
        }

        //Makes sure ticket exists before trying to update a ghost. Prevents fuckups (henceforth known as "PFU")
        public bool UpdateTicketStatus(int id, TicketStatus status)
        {
            var ticket = _tickets.FirstOrDefault(t => t.Id == id);
            if (ticket == null)
                return false;

            ticket.Status = status;
            return true;
        }
    }
}
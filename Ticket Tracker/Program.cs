using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ticket_Tracker.Models;
using Ticket_Tracker.Services;

       
namespace Ticket_Tracker
    {
        internal class Program
        {
            static void Main(string[] args)
            {

            //Creating the bouncer instance that keeps everyone in check. 
            var ticketService = new TicketService();

                //Run until I say stop.
                while (true)
                {
                    //User menu. Does nothing yet.
                    Console.WriteLine("\n=== Ticket Tracker ===");
                    Console.WriteLine("1. Create Ticket");
                    Console.WriteLine("2. View Tickets");
                    Console.WriteLine("3. Update Ticket Status");
                    Console.WriteLine("4. Exit");
                    Console.Write("Choose an option: ");

                    //User makes a choice.
                    var choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            CreateTicket(ticketService);
                            break;

                        case "2":
                            ViewTickets(ticketService);
                            break;

                        case "3":
                            UpdateTicket(ticketService);
                            break;

                        case "4":
                        return;

                        default:
                            Console.WriteLine("Invalid option. Try again.");
                            break;
                    }
                }
            }

            //Passing TicketService cuz this method just USES data from somewhere else. Avoids globals.
            static void CreateTicket(TicketService service)
            {
                Console.Write("Title: ");
                var title = Console.ReadLine() ?? "";

                Console.Write("Description: ");
                var description = Console.ReadLine() ?? "";

                Console.Write("Priority (Low / Medium / High): ");
                Enum.TryParse(Console.ReadLine(), true, out TicketPriority priority);

                //THIS IS THE LINE THAT ACTUALLY MAKES THE TICKET! 
                var ticket = service.CreateTicket(title, description, priority);
                Console.WriteLine($"Ticket #{ticket.Id} created.");
            }

            static void ViewTickets(TicketService service)
            {
                var tickets = service.GetAllTickets();

                if (!tickets.Any())
                {
                    Console.WriteLine("No tickets found.");
                    return;
                }

                foreach (var t in tickets)
                {
                    Console.WriteLine(
                        $"[{t.Id}] {t.Title} | {t.Priority} | {t.Status} | {t.CreatedAt:g}");
                }
            }

            static void UpdateTicket(TicketService service)
            {
                Console.Write("Ticket ID: ");
                int.TryParse(Console.ReadLine(), out int id);

                Console.Write("New Status (Open / InProgress / Closed): ");
                Enum.TryParse(Console.ReadLine(), true, out TicketStatus status);

                if (!service.UpdateTicketStatus(id, status))
                    Console.WriteLine("Ticket not found.");
                else
                    Console.WriteLine("Ticket updated.");
            }
        }
}



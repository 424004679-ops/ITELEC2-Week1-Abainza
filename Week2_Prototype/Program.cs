var firstTicket = new QueueTicket("Q001", "2026-001");
var secondTicket = new QueueTicket("Q002", "2026-002");


Console.WriteLine("=== EASY-Q QUEUE SYSTEM ===");

Console.WriteLine("\nFirst Ticket:");
Console.WriteLine("Ticket Number: " + firstTicket.TicketNumber);
Console.WriteLine("Student Number: " + firstTicket.StudentNumber);
Console.WriteLine("Status: " + firstTicket.Status);


Console.WriteLine("\nUpdating first ticket...");
Console.WriteLine("Update to Serving: " + firstTicket.UpdateStatus("Serving"));
Console.WriteLine("Current Status: " + firstTicket.Status);


Console.WriteLine("\nCompleting first ticket...");
Console.WriteLine("Complete: " + firstTicket.CompleteTicket());


Console.WriteLine("\nTesting business rule...");
Console.WriteLine("Update completed ticket to Waiting: " + firstTicket.UpdateStatus("Waiting"));
Console.WriteLine("Current Status: " + firstTicket.Status);


Console.WriteLine("\nSecond Ticket:");
Console.WriteLine("Ticket Number: " + secondTicket.TicketNumber);
Console.WriteLine("Student Number: " + secondTicket.StudentNumber);
Console.WriteLine("Status: " + secondTicket.Status);


Console.WriteLine("\nUpdating second ticket...");
Console.WriteLine("Update to On Hold: " + secondTicket.UpdateStatus("On Hold"));
Console.WriteLine("Current Status: " + secondTicket.Status);

Console.WriteLine("\nTesting invalid status...");
Console.WriteLine("Update to Invalid: " + secondTicket.UpdateStatus("Invalid"));
Console.WriteLine("Current Status: " + secondTicket.Status);
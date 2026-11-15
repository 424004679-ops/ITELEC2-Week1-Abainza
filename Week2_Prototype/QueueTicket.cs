
class QueueTicket
{
    public string TicketNumber { get; }
    public string StudentNumber { get; }
    public string Status { get; private set; }

    public QueueTicket(string ticketNumber, string studentNumber)
    {
        TicketNumber = ticketNumber;
        StudentNumber = studentNumber;
        Status = "Waiting";
    }

    public bool UpdateStatus(string newStatus)
    {
        if (Status == "Completed")
            return false;

        if (newStatus != "Waiting" &&
            newStatus != "Serving" &&
            newStatus != "On Hold" &&
            newStatus != "No-Show")
            return false;

        Status = newStatus;
        return true;
    }

    public bool CompleteTicket()
    {
        if (Status == "Completed")
            return false;

        Status = "Completed";
        return true;
    }
}

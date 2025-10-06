namespace MonApiCore.Model
{
    public class Incident
    {

    public int Id { get; set; }
    public string Description { get; set; }
    public DateTime ReportedAt { get; set; }
    public string Location { get; set; }
    public IncidentStatus Status { get; set; }
    public ICollection<Message> Messages { get; set; }

    }
}
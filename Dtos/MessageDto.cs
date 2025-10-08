using MonApiCore.Model;

namespace MonApiCore.Dtos
{
  public class MessageDto
  {
    public string SenderId { get; set; }
    public string Sender { get; set; }
    public string Text { get; set; }
    public string Type { get; set; }
    public Priority Priority { get; set; }
    public int? IncidentId { get; set; }
    public IFormFile File { get; set; }
    public string ReceiverId { get; set; }
    

  }
}
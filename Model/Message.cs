using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
namespace MonApiCore.Model
{
    public class Message
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public string Text { get; set; }
        public string? SenderId { get; set; }
        public string Sender { get; set; }
        public Priority Priority { get; set; }
        public DateTime Timestamp { get; set; }
        public string Type { get; set; } // "text", "image", "audio"
  
   
        public int? IncidentId { get; set; }
        public string MediaUrl { get; set; } // URL de l'image/audio si présent
             [JsonIgnore]
        public Incident Incident { get; set; }
    }
}
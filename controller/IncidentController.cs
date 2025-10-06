using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using MonApiCore.Model;
using MonApiCore.Service;
using MonApiCore.SinglR;
using System.Threading.Tasks;

namespace MonApiCore.controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class IncidentController : ControllerBase
    {
        private readonly IncidentService _incidentService;
        private readonly IHubContext<TetraHub> _hubContext;

        public IncidentController(IncidentService incidentService, IHubContext<TetraHub> hubContext)
        {
            _incidentService = incidentService;
            _hubContext = hubContext;
        }

        [HttpPost]
        public async Task<IActionResult> ReportIncident([FromBody] Incident incident)
        {
            if (incident == null || string.IsNullOrEmpty(incident.Description) || string.IsNullOrEmpty(incident.Location))
            {
                return BadRequest("Description and location are required.");
            }

            incident.ReportedAt = DateTime.UtcNow;
            incident.Status = IncidentStatus.Reported;

            var savedIncident = await _incidentService.CreateIncidentAsync(incident);

            await _hubContext.Clients.All.SendAsync("IncidentReported", savedIncident);

            return Ok(savedIncident);
        }
    }
}
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using MonApiCore.Model;
using MonApiCore.Service;
using MonApiCore.SinglR;
using System;
using System.Threading.Tasks;

namespace MonApiCore.Controllers // Use PascalCase and plural 'Controllers'
{
    [ApiController]
    [Route("api/[controller]")]
    public class IncidentController : ControllerBase
    {
        private readonly IncidentService _incidentService;
        private readonly IHubContext<TetraHub> _hubContext;
        private readonly ILogger<IncidentController> _logger;

        public IncidentController(
            IncidentService incidentService,
            IHubContext<TetraHub> hubContext,
            ILogger<IncidentController> logger)
        {
            _incidentService = incidentService;
            _hubContext = hubContext;
            _logger = logger;
        }

        [HttpPost("ReportIncident")]
        public async Task<IActionResult> reportIncident([FromBody] Incident incident)
        {
            if (incident == null)
            {
                return BadRequest("Incident data is required.");
            }

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (string.IsNullOrEmpty(incident.Description) || string.IsNullOrEmpty(incident.Location))
            {
                return BadRequest("Description and location are required.");
            }

            incident.ReportedAt = DateTime.UtcNow;
            incident.Status = IncidentStatus.Reported;

            try
            {
                var savedIncident = await _incidentService.CreateIncidentAsync(incident);

                await _hubContext.Clients.All.SendAsync("IncidentReported", savedIncident);

                _logger.LogInformation("Incident reported: {@Incident}", savedIncident);

                return Ok(savedIncident);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to report incident.");
                return StatusCode(500, "Internal server error.");
            }
        }
    }
}
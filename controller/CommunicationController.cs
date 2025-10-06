using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using MonApiCore.Dtos;
using MonApiCore.Interface;
using MonApiCore.Model;
using MonApiCore.Service;
using MonApiCore.SinglR;
using System;
using System.IO;
using System.Threading.Tasks;

namespace MonApiCore.controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class CommunicationController : ControllerBase
    {
        private readonly ICommunicationService _service;
        private readonly IHubContext<TetraHub> _hubContext;

        public CommunicationController(ICommunicationService service, IHubContext<TetraHub> hubContext)
        {
            this._service = service;
            this._hubContext = hubContext;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendMessage([FromForm] MessageDto messageDto)
        {
            if (messageDto == null) return BadRequest("Message est null");
            string mediaUrl = null;
            var file = messageDto.File;
            if (file != null)
            {
                var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");
                if (!Directory.Exists(uploadsFolder))
                    Directory.CreateDirectory(uploadsFolder);
                var fileName = Guid.NewGuid() + Path.GetExtension(file.FileName);
                var filePath = Path.Combine(uploadsFolder, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }
                mediaUrl = "/uploads/" + fileName;
            }
            var message = new Message
            {
                SenderId = messageDto.SenderId,
                Sender = messageDto.Sender,
                Text = messageDto.Text,
                Type = file != null ? messageDto.Type : "text",
                MediaUrl = mediaUrl,
                Timestamp = DateTime.UtcNow,
                Priority = messageDto.Priority,
                IncidentId = messageDto.IncidentId
            };
            _service.Send(message);

            // Envoi via SignalR
            if (message.Priority == Priority.Urgent)
                await _hubContext.Clients.All.SendAsync("ReceiveUrgentMessage", message);
            else
                await _hubContext.Clients.All.SendAsync("ReceiveMessage", message);

            return Ok();
        }

        [HttpGet("history")]
        public IActionResult GetHistory()
        {
            var history = _service.GetHistory();
            return Ok(history);
        }
    }
}
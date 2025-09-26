using Microsoft.AspNetCore.Mvc;
using YourNamespace.Data;
using YourNamespace.Models;

namespace BlogBackend.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TestController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TestController(AppDbContext context)
        {
            _context = context;
        }

        // POST pour ajouter un message
        [HttpPost("add-message")]
        public IActionResult AddMessage([FromBody] Messages message)
        {
            if (string.IsNullOrWhiteSpace(message.Content))
                return BadRequest("Le contenu du message ne peut pas être vide.");

            _context.Messages.Add(message);
            _context.SaveChanges();
            return Ok(message);
        }

        // GET pour récupérer tous les messages
        [HttpGet("messages")]
        public IActionResult GetMessages()
        {
            return Ok(_context.Messages.ToList());
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IssueFeedback_API.Data;

namespace IssueFeedback_API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class StatusesController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public StatusesController(ApplicationDBContext context)
        {
            _context = context;
        }

        // GET: api/statuses
        [HttpGet]
        public async Task<IActionResult> GetStatuses()
        {
            var statuses = await _context.IssueStatuses
                .Select(s => new
                {
                    s.StatusId,
                    s.StatusTitle,
                    s.StatusDescription,
                    s.IsActive
                })
                .ToListAsync();

            return Ok(statuses);
        }
    }
}

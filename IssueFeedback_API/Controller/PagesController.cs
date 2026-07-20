using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using IssueFeedback_API.Data;

namespace IssueFeedback_API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class PagesController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public PagesController(ApplicationDBContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<IActionResult> GetPages()
        {
            var pages = await _context.SolutionComponents
                .Select(p => new
                {
                    p.ComponentId,
                    p.ComponentTitle,
                    p.ComponentUrl,
                    p.ComponentDescription,
                    p.SolutionId
                })
                .ToListAsync();

            return Ok(pages);
        }
    }
}
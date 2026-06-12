using IssueFeedback_API.Data;
using IssueFeedback_API.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace IssueFeedback_API.Controller
{
    [Route("api/[controller]")]
    [ApiController]
    public class IssuesController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public IssuesController(ApplicationDBContext context)
        {
            _context = context;
        }

        
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var issues = await _context.Issues.ToListAsync();
            return Ok(issues);
        }

      
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var issue = await _context.Issues.FindAsync(id);
            if (issue == null)
                return NotFound();
            return Ok(issue);
        }

        
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateIssueDto createDto)
        {
            var issue = new Issue
            {
                IssueTitle = createDto.IssueTitle,
                IssueDescription = createDto.IssueDescription,
                IssueTypeId = createDto.IssueTypeId,
                IssueStatusId = createDto.IssueStatusId,
                IssuePriorityId = createDto.IssuePriorityId,
                IssueCategoryId = createDto.IssueCategoryId,
                SolutionId = createDto.SolutionId,
                SolutionComponentId = createDto.SolutionComponentId,
                CreatedDate = DateTime.Now
            };

            _context.Issues.Add(issue);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = issue.IssueId }, issue);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateIssueDto updateDto)
        {
            
            var issue = await _context.Issues.FindAsync(id);

            if (issue == null)
            {
                return NotFound(new { message = $"Issue with ID {id}  is not found" });
            }

           
            issue.IssueTitle = updateDto.IssueTitle;
            issue.IssueDescription = updateDto.IssueDescription;
            issue.IssueTypeId = updateDto.IssueTypeId;
            issue.IssueStatusId = updateDto.IssueStatusId;
            issue.IssuePriorityId = updateDto.IssuePriorityId;
            issue.IssueCategoryId = updateDto.IssueCategoryId;
            issue.SolutionId = updateDto.SolutionId;
            issue.SolutionComponentId = updateDto.SolutionComponentId;
            issue.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();

            
            return Ok(issue);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var issue = await _context.Issues.FindAsync(id);

            if (issue == null)
            {
                return NotFound(new { message = $"Issue with ID {id} not found" });
            }

            _context.Issues.Remove(issue);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Issue with ID {id} deleted successfully" });
        }

        [HttpGet("reference-data")]
        public async Task<IActionResult> GetReferenceData()
        {
            var categories = await _context.IssueCategories.ToListAsync();
            var priorities = await _context.IssuePriorities.ToListAsync();
            var statuses = await _context.IssueStatuses.ToListAsync();
            var types = await _context.IssueTypes.ToListAsync();

            var referenceData = new
            {
                categories,
                priorities,
                statuses,
                types
            };

            return Ok(referenceData);
        }

        [HttpGet("{id}/comments")]
        public async Task<IActionResult> GetComments(int id)
        {
            
            var issue = await _context.Issues.FindAsync(id);
            if (issue == null)
            {
                return NotFound(new { message = $"Issue with ID {id} not found" });
            }

            
            var comments = await _context.Comments
                .Where(c => c.IssueId == id)
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new CommentResponseDto
                {
                    CommentId = c.CommentId,
                    Text = c.Text,
                    IssueId = c.IssueId,
                    CreatedByName = "User",  
                    CreatedAt = c.CreatedAt,
                    IsPublic = c.IsPublic
                })
                .ToListAsync();

            return Ok(comments);
        }

        // POST: api/Issues/5/comments
        [HttpPost("{id}/comments")]
        public async Task<IActionResult> CreateComment(int id, [FromBody] CreateCommentDto createCommentDto)
        {
            
            var issue = await _context.Issues.FindAsync(id);
            if (issue == null)
            {
                return NotFound(new { message = $"Issue with ID {id} not found" });
            }

           
            var comment = new Comment
            {
                Text = createCommentDto.Text,
                IssueId = id,
                CreatedById = 1,  // 暂时写死，等登录功能完成后再改
                CreatedAt = DateTime.Now,
                IsPublic = createCommentDto.IsPublic
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "Comment added successfully",
                commentId = comment.CommentId,
                comment = new CommentResponseDto
                {
                    CommentId = comment.CommentId,
                    Text = comment.Text,
                    IssueId = comment.IssueId,
                    CreatedByName = "User",
                    CreatedAt = comment.CreatedAt,
                    IsPublic = comment.IsPublic
                }
            });
        }
    }
}

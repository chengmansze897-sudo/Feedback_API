using IssueFeedback_API.Data;
using IssueFeedback_API.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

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

        // ===== GET: api/Issues =====
       
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string domain = null)
        {
            var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value ?? "Client";
            var userIdClaim = User.FindFirst("userId")?.Value;

            IQueryable<Issue> query = _context.Issues;

            // ===== Step 3 & 4: 如果有 domain，按 SolutionId 过滤 =====
            if (!string.IsNullOrEmpty(domain))
            {
                var solution = await _context.Solutions
                    .FirstOrDefaultAsync(s => s.LinkedURL == domain);

                if (solution != null)
                {
                    query = query.Where(i => i.SolutionId == solution.SolutionId);
                }
            }
            Console.WriteLine($"Role: {roleClaim}");
            // ===== System7 员工看到所有 =====
            if (roleClaim == "System7" || roleClaim == "Employee")
            {
                Console.WriteLine("Employee branch reached!");
                var allIssues = await query.ToListAsync();
                return Ok(allIssues);
            }


            // ===== 客户：只看到自己的 + IsPublic = true =====
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized(new { message = "User not authenticated" });
            }

            var userId = int.Parse(userIdClaim);
            query = query.Where(i => i.UserId == userId && i.IsPublic == true);
            var issues = await query.ToListAsync();
            Console.WriteLine($"Role: {roleClaim}");
            return Ok(issues);
        }


        [HttpGet("solution/{solutionId}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetBySolutionId(int id)
        {
            var issue = await _context.Issues.FindAsync(id);
            if (issue == null)
                return NotFound(new { message = $"Issue with ID {id} not found" });
            return Ok(issue);
        }
        [HttpGet("reference-data")]
        [AllowAnonymous]
        public async Task<IActionResult> GetReferenceData()
        {
            var categories = await _context.IssueCategories.ToListAsync();
            var priorities = await _context.IssuePriorities.ToListAsync();
            var statuses = await _context.IssueStatuses.ToListAsync();
            var types = await _context.IssueTypes.ToListAsync();

            return Ok(new
            {
                categories,
                priorities,
                statuses,
                types
            });
        }
        // ===== GET: api/Issues/{id} =====
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var roleClaim = User.FindFirst(ClaimTypes.Role)?.Value ?? "Client";
            var userIdClaim = User.FindFirst("userId")?.Value;

            var issue = await _context.Issues.FindAsync(id);
            if (issue == null)
                return NotFound(new { message = $"Issue with ID {id} not found" });

            // ===== 员工：可以看任何反馈 =====
            if (roleClaim == "System7" || roleClaim == "Employee")
            {
                return Ok(issue);
            }

            // ===== 客户：只能看自己的 + IsPublic = true =====
            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized(new { message = "User not authenticated" });
            }

            var userId = int.Parse(userIdClaim);
            if (issue.UserId != userId || issue.IsPublic != true)
            {
                return Unauthorized(new { message = "You don't have permission to view this issue" });
            }

            return Ok(issue);
        }

        // ===== POST: api/Issues =====
        [HttpPost]

        public async Task<IActionResult> Create([FromBody] CreateIssueDto createDto)
        {
            var userIdClaim = User.FindFirst("userId")?.Value;
            Console.WriteLine($"userIdClaim: {userIdClaim}");
            

            if (string.IsNullOrEmpty(userIdClaim))
            {
                return Unauthorized(new { message = "User not authenticated" });
            }

            var userId = int.Parse(userIdClaim);
            Console.WriteLine($"userId: {userId}");

            var issue = new Issue
            {
                IssueTitle = createDto.IssueTitle,
                IssueDescription = createDto.IssueDescription,
                IssueTypeId = createDto.IssueTypeId ?? 1,
                IssueStatusId = createDto.IssueStatusId ?? 1,
                IssuePriorityId = createDto.IssuePriorityId ?? 3,
                IssueCategoryId = createDto.IssueCategoryId ?? 1,
                SolutionId = createDto.SolutionId,
                IsPublic = createDto.IsPublic,
                PageUrl = createDto.PageUrl ?? "",     
                IssueUrl = createDto.IssueUrl ?? "",
                UserId = userId,
                CreatedDate = DateTime.Now
            };

            _context.Issues.Add(issue);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = issue.IssueId }, issue);
        }


        // ===== PUT: api/Issues/{id} =====
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateIssueDto updateDto)
        {
            var issue = await _context.Issues.FindAsync(id);
            if (issue == null)
                return NotFound(new { message = $"Issue with ID {id} not found" });

            // 只在有值的时候更新
            if (!string.IsNullOrEmpty(updateDto.IssueTitle))
                issue.IssueTitle = updateDto.IssueTitle;
            if (!string.IsNullOrEmpty(updateDto.IssueDescription))
                issue.IssueDescription = updateDto.IssueDescription;
            if (updateDto.IssueTypeId.HasValue)
                issue.IssueTypeId = updateDto.IssueTypeId.Value;
            if (updateDto.IssueStatusId.HasValue)
                issue.IssueStatusId = updateDto.IssueStatusId.Value;
            if (updateDto.IssuePriorityId.HasValue)
                issue.IssuePriorityId = updateDto.IssuePriorityId.Value;
            if (updateDto.IssueCategoryId.HasValue)
                issue.IssueCategoryId = updateDto.IssueCategoryId.Value;
            if (updateDto.SolutionId.HasValue)
                issue.SolutionId = updateDto.SolutionId;
            if (updateDto.IsPublic.HasValue)
                issue.IsPublic = updateDto.IsPublic.Value;

            issue.ModifiedDate = DateTime.Now;

            await _context.SaveChangesAsync();
            return Ok(issue);
        }

        // ===== DELETE: api/Issues/{id} =====
        [HttpDelete("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> Delete(int id)
        {
            var issue = await _context.Issues.FindAsync(id);
            if (issue == null)
                return NotFound(new { message = $"Issue with ID {id} not found" });

            _context.Issues.Remove(issue);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Issue with ID {id} deleted successfully" });
        }

        // ===== GET: api/Issues/reference-data =====
        

        // ===== GET: api/Issues/{id}/comments =====
        [HttpGet("{id}/comments")]
        [AllowAnonymous]
        public async Task<IActionResult> GetComments(int id)
        {
            var issue = await _context.Issues.FindAsync(id);
            if (issue == null)
                return NotFound(new { message = $"Issue with ID {id} not found" });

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

        // ===== POST: api/Issues/{id}/comments =====
        [HttpPost("{id}/comments")]
        [AllowAnonymous]
        public async Task<IActionResult> CreateComment(int id, [FromBody] CreateCommentDto createCommentDto)
        {
            var issue = await _context.Issues.FindAsync(id);
            if (issue == null)
                return NotFound(new { message = $"Issue with ID {id} not found" });

            var comment = new Comment
            {
                Text = createCommentDto.Text,
                IssueId = id,
                CreatedById = 1,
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

        // ===== GET: api/Issues/{id}/attachments =====
        [HttpGet("{id}/attachments")]
        [AllowAnonymous]
        public async Task<IActionResult> GetAttachments(int id)
        {
            var issue = await _context.Issues.FindAsync(id);
            if (issue == null)
                return NotFound(new { message = $"Issue with ID {id} not found" });

            var attachments = await _context.FileAttachments
                .Where(a => a.ItemId == id && a.ObjectTypeId == 1)
                .Select(a => new
                {
                    a.FileId,
                    a.OriginalFileName,
                    a.FileType,
                    a.CreatedDate,
                    a.CreatedById
                })
                .ToListAsync();

            return Ok(attachments);
        }

        // ===== POST: api/Issues/{id}/attachments =====
        [HttpPost("{id}/attachments")]
        [AllowAnonymous]
        public async Task<IActionResult> UploadAttachment(int id, IFormFile file)
        {
            var issue = await _context.Issues.FindAsync(id);
            if (issue == null)
                return NotFound(new { message = $"Issue with ID {id} not found" });

            if (file == null || file.Length == 0)
                return BadRequest(new { message = "No file uploaded" });

            var savedFileName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);

            var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadPath))
                Directory.CreateDirectory(uploadPath);

            var filePath = Path.Combine(uploadPath, savedFileName);
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var attachment = new FileAttachment
            {
                ItemId = id,
                ObjectTypeId = 1,
                OriginalFileName = file.FileName,
                FileType = file.ContentType,
                SavedAsFileName = savedFileName,
                CreatedDate = DateTime.Now,
                CreatedById = 1
            };

            _context.FileAttachments.Add(attachment);
            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "File uploaded successfully",
                fileId = attachment.FileId,
                fileName = file.FileName
            });
        }
    }
}
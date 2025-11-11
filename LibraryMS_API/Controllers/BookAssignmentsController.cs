using Microsoft.AspNetCore.Mvc;
using Service.Repository.BookAssignment;

namespace LibraryMS_API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class BookAssignmentsController : ControllerBase
    {
        private readonly IBookAssignment _bookAssignmentService;
        private readonly ILogger<BookAssignmentsController> _logger;

        public BookAssignmentsController(IBookAssignment bookAssignmentService, ILogger<BookAssignmentsController> logger)
        {
            _bookAssignmentService = bookAssignmentService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DataAccessLayer.Models.BookAssignment>>> GetAll()
        {
            try
            {
                var bookAssignments = await _bookAssignmentService.GetAllAsync();
                return Ok(bookAssignments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all book assignments");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DataAccessLayer.Models.BookAssignment>> GetById(long id)
        {
            try
            {
                var bookAssignment = await _bookAssignmentService.GetByIdAsync(id);
                if (bookAssignment == null)
                    return NotFound($"Book assignment with ID {id} not found");

                return Ok(bookAssignment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting book assignment by ID: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<DataAccessLayer.Models.BookAssignment>>> GetByUserId(int userId)
        {
            try
            {
                var bookAssignments = await _bookAssignmentService.GetByUserIdAsync(userId);
                return Ok(bookAssignments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting book assignments by user ID: {UserId}", userId);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("book/{bookId}")]
        public async Task<ActionResult<IEnumerable<DataAccessLayer.Models.BookAssignment>>> GetByBookId(int bookId)
        {
            try
            {
                var bookAssignments = await _bookAssignmentService.GetByBookIdAsync(bookId);
                return Ok(bookAssignments);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting book assignments by book ID: {BookId}", bookId);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<ActionResult<DataAccessLayer.Models.BookAssignment>> Create([FromBody] DataAccessLayer.Models.BookAssignment bookAssignment)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var createdBookAssignment = await _bookAssignmentService.CreateAsync(bookAssignment);
                return CreatedAtAction(nameof(GetById), new { id = createdBookAssignment.Id }, createdBookAssignment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating book assignment");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, [FromBody] DataAccessLayer.Models.BookAssignment bookAssignment)
        {
            try
            {
                if (id != bookAssignment.Id)
                    return BadRequest("ID mismatch");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existingBookAssignment = await _bookAssignmentService.GetByIdAsync(id);
                if (existingBookAssignment == null)
                    return NotFound($"Book assignment with ID {id} not found");

                await _bookAssignmentService.UpdateAsync(bookAssignment);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating book assignment: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var result = await _bookAssignmentService.DeleteAsync(id);
                if (!result)
                    return NotFound($"Book assignment with ID {id} not found");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting book assignment: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}


using Microsoft.AspNetCore.Mvc;
using Service.Repository.BookEdition;

namespace LibraryMS_API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class BookEditionsController : ControllerBase
    {
        private readonly IBookEdition _bookEditionService;
        private readonly ILogger<BookEditionsController> _logger;

        public BookEditionsController(IBookEdition bookEditionService, ILogger<BookEditionsController> logger)
        {
            _bookEditionService = bookEditionService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DataAccessLayer.Models.BookEdition>>> GetAll()
        {
            try
            {
                var bookEditions = await _bookEditionService.GetAllAsync();
                return Ok(bookEditions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all book editions");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DataAccessLayer.Models.BookEdition>> GetById(int id)
        {
            try
            {
                var bookEdition = await _bookEditionService.GetByIdAsync(id);
                if (bookEdition == null)
                    return NotFound($"Book edition with ID {id} not found");

                return Ok(bookEdition);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting book edition by ID: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("book/{bookId}")]
        public async Task<ActionResult<IEnumerable<DataAccessLayer.Models.BookEdition>>> GetByBookId(int bookId)
        {
            try
            {
                var bookEditions = await _bookEditionService.GetByBookIdAsync(bookId);
                return Ok(bookEditions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting book editions by book ID: {BookId}", bookId);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<ActionResult<DataAccessLayer.Models.BookEdition>> Create([FromBody] DataAccessLayer.Models.BookEdition bookEdition)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var createdBookEdition = await _bookEditionService.CreateAsync(bookEdition);
                return CreatedAtAction(nameof(GetById), new { id = createdBookEdition.EditionId }, createdBookEdition);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating book edition");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DataAccessLayer.Models.BookEdition bookEdition)
        {
            try
            {
                if (id != bookEdition.EditionId)
                    return BadRequest("ID mismatch");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existingBookEdition = await _bookEditionService.GetByIdAsync(id);
                if (existingBookEdition == null)
                    return NotFound($"Book edition with ID {id} not found");

                await _bookEditionService.UpdateAsync(bookEdition);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating book edition: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _bookEditionService.DeleteAsync(id);
                if (!result)
                    return NotFound($"Book edition with ID {id} not found");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting book edition: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}


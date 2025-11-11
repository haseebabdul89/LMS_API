using Microsoft.AspNetCore.Mvc;
using Service.Repository.Book;

namespace LibraryMS_API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly IBook _bookService;
        private readonly ILogger<BooksController> _logger;

        public BooksController(IBook bookService, ILogger<BooksController> logger)
        {
            _bookService = bookService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DataAccessLayer.Models.Book>>> GetAll()
        {
            try
            {
                var books = await _bookService.GetAllAsync();
                return Ok(books);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all books");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DataAccessLayer.Models.Book>> GetById(int id)
        {
            try
            {
                var book = await _bookService.GetByIdAsync(id);
                if (book == null)
                    return NotFound($"Book with ID {id} not found");

                return Ok(book);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting book by ID: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("author/{authorId}")]
        public async Task<ActionResult<IEnumerable<DataAccessLayer.Models.Book>>> GetByAuthorId(int authorId)
        {
            try
            {
                var books = await _bookService.GetByAuthorIdAsync(authorId);
                return Ok(books);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting books by author ID: {AuthorId}", authorId);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("publisher/{publisherId}")]
        public async Task<ActionResult<IEnumerable<DataAccessLayer.Models.Book>>> GetByPublisherId(int publisherId)
        {
            try
            {
                var books = await _bookService.GetByPublisherIdAsync(publisherId);
                return Ok(books);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting books by publisher ID: {PublisherId}", publisherId);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<ActionResult<DataAccessLayer.Models.Book>> Create([FromBody] DataAccessLayer.Models.Book book)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var createdBook = await _bookService.CreateAsync(book);
                return CreatedAtAction(nameof(GetById), new { id = createdBook.BookId }, createdBook);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating book");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DataAccessLayer.Models.Book book)
        {
            try
            {
                if (id != book.BookId)
                    return BadRequest("ID mismatch");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existingBook = await _bookService.GetByIdAsync(id);
                if (existingBook == null)
                    return NotFound($"Book with ID {id} not found");

                await _bookService.UpdateAsync(book);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating book: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _bookService.DeleteAsync(id);
                if (!result)
                    return NotFound($"Book with ID {id} not found");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting book: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}


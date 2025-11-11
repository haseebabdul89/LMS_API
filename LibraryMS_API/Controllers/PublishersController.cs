using Microsoft.AspNetCore.Mvc;
using Service.Repository.Publisher;

namespace LibraryMS_API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class PublishersController : ControllerBase
    {
        private readonly IPublisher _publisherService;
        private readonly ILogger<PublishersController> _logger;

        public PublishersController(IPublisher publisherService, ILogger<PublishersController> logger)
        {
            _publisherService = publisherService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DataAccessLayer.Models.Publisher>>> GetAll()
        {
            try
            {
                var publishers = await _publisherService.GetAllAsync();
                return Ok(publishers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all publishers");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DataAccessLayer.Models.Publisher>> GetById(int id)
        {
            try
            {
                var publisher = await _publisherService.GetByIdAsync(id);
                if (publisher == null)
                    return NotFound($"Publisher with ID {id} not found");

                return Ok(publisher);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting publisher by ID: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<ActionResult<DataAccessLayer.Models.Publisher>> Create([FromBody] DataAccessLayer.Models.Publisher publisher)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var createdPublisher = await _publisherService.CreateAsync(publisher);
                return CreatedAtAction(nameof(GetById), new { id = createdPublisher.PublisherId }, createdPublisher);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating publisher");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DataAccessLayer.Models.Publisher publisher)
        {
            try
            {
                if (id != publisher.PublisherId)
                    return BadRequest("ID mismatch");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existingPublisher = await _publisherService.GetByIdAsync(id);
                if (existingPublisher == null)
                    return NotFound($"Publisher with ID {id} not found");

                await _publisherService.UpdateAsync(publisher);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating publisher: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _publisherService.DeleteAsync(id);
                if (!result)
                    return NotFound($"Publisher with ID {id} not found");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting publisher: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}


using Microsoft.AspNetCore.Mvc;
using Service.Repository.Profile;

namespace LibraryMS_API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class ProfilesController : ControllerBase
    {
        private readonly IProfile _profileService;
        private readonly ILogger<ProfilesController> _logger;

        public ProfilesController(IProfile profileService, ILogger<ProfilesController> logger)
        {
            _profileService = profileService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DataAccessLayer.Models.Profile>>> GetAll()
        {
            try
            {
                var profiles = await _profileService.GetAllAsync();
                return Ok(profiles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all profiles");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DataAccessLayer.Models.Profile>> GetById(int id)
        {
            try
            {
                var profile = await _profileService.GetByIdAsync(id);
                if (profile == null)
                    return NotFound($"Profile with ID {id} not found");

                return Ok(profile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting profile by ID: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<DataAccessLayer.Models.Profile>>> GetByUserId(int userId)
        {
            try
            {
                var profiles = await _profileService.GetByUserIdAsync(userId);
                return Ok(profiles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting profiles by user ID: {UserId}", userId);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<ActionResult<DataAccessLayer.Models.Profile>> Create([FromBody] DataAccessLayer.Models.Profile profile)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var createdProfile = await _profileService.CreateAsync(profile);
                return CreatedAtAction(nameof(GetById), new { id = createdProfile.Id }, createdProfile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating profile");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DataAccessLayer.Models.Profile profile)
        {
            try
            {
                if (id != profile.Id)
                    return BadRequest("ID mismatch");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existingProfile = await _profileService.GetByIdAsync(id);
                if (existingProfile == null)
                    return NotFound($"Profile with ID {id} not found");

                await _profileService.UpdateAsync(profile);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating profile: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _profileService.DeleteAsync(id);
                if (!result)
                    return NotFound($"Profile with ID {id} not found");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting profile: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}


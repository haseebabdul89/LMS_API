using Microsoft.AspNetCore.Mvc;
using Service.Repository.BusinessRule;

namespace LibraryMS_API.Controllers
{
    [ApiController]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class BusinessRulesController : ControllerBase
    {
        private readonly IBusinessRule _businessRuleService;
        private readonly ILogger<BusinessRulesController> _logger;

        public BusinessRulesController(IBusinessRule businessRuleService, ILogger<BusinessRulesController> logger)
        {
            _businessRuleService = businessRuleService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<DataAccessLayer.Models.BusinessRule>>> GetAll()
        {
            try
            {
                var businessRules = await _businessRuleService.GetAllAsync();
                return Ok(businessRules);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all business rules");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("active")]
        public async Task<ActionResult<IEnumerable<DataAccessLayer.Models.BusinessRule>>> GetActiveRules()
        {
            try
            {
                var activeRules = await _businessRuleService.GetActiveRulesAsync();
                return Ok(activeRules);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting active business rules");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DataAccessLayer.Models.BusinessRule>> GetById(int id)
        {
            try
            {
                var businessRule = await _businessRuleService.GetByIdAsync(id);
                if (businessRule == null)
                    return NotFound($"Business rule with ID {id} not found");

                return Ok(businessRule);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting business rule by ID: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        public async Task<ActionResult<DataAccessLayer.Models.BusinessRule>> Create([FromBody] DataAccessLayer.Models.BusinessRule businessRule)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var createdBusinessRule = await _businessRuleService.CreateAsync(businessRule);
                return CreatedAtAction(nameof(GetById), new { id = createdBusinessRule.RuleId }, createdBusinessRule);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating business rule");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DataAccessLayer.Models.BusinessRule businessRule)
        {
            try
            {
                if (id != businessRule.RuleId)
                    return BadRequest("ID mismatch");

                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existingBusinessRule = await _businessRuleService.GetByIdAsync(id);
                if (existingBusinessRule == null)
                    return NotFound($"Business rule with ID {id} not found");

                await _businessRuleService.UpdateAsync(businessRule);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating business rule: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var result = await _businessRuleService.DeleteAsync(id);
                if (!result)
                    return NotFound($"Business rule with ID {id} not found");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting business rule: {Id}", id);
                return StatusCode(500, "Internal server error");
            }
        }
    }
}


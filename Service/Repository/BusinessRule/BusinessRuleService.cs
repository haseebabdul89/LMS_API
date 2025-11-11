using DataAccessLayer.Data;
using Microsoft.EntityFrameworkCore;
using BusinessRuleModel = DataAccessLayer.Models.BusinessRule;

namespace Service.Repository.BusinessRule
{
    public class BusinessRuleService : IBusinessRule
    {
        private readonly LMSDbContext _dbContext;

        public BusinessRuleService(LMSDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<BusinessRuleModel>> GetAllAsync()
        {
            return await _dbContext.BusinessRules.ToListAsync();
        }

        public async Task<BusinessRuleModel?> GetByIdAsync(int id)
        {
            return await _dbContext.BusinessRules.FindAsync(id);
        }

        public async Task<BusinessRuleModel> CreateAsync(BusinessRuleModel businessRule)
        {
            _dbContext.BusinessRules.Add(businessRule);
            await _dbContext.SaveChangesAsync();
            return businessRule;
        }

        public async Task<BusinessRuleModel> UpdateAsync(BusinessRuleModel businessRule)
        {
            _dbContext.BusinessRules.Update(businessRule);
            await _dbContext.SaveChangesAsync();
            return businessRule;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var businessRule = await _dbContext.BusinessRules.FindAsync(id);
            if (businessRule == null)
                return false;

            _dbContext.BusinessRules.Remove(businessRule);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<List<BusinessRuleModel>> GetActiveRulesAsync()
        {
            return await _dbContext.BusinessRules
                .Where(br => br.IsActive && !br.IsDeleted)
                .ToListAsync();
        }
    }
}


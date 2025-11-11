namespace Service.Repository.BusinessRule
{
    public interface IBusinessRule
    {
        Task<List<DataAccessLayer.Models.BusinessRule>> GetAllAsync();
        Task<DataAccessLayer.Models.BusinessRule?> GetByIdAsync(int id);
        Task<DataAccessLayer.Models.BusinessRule> CreateAsync(DataAccessLayer.Models.BusinessRule businessRule);
        Task<DataAccessLayer.Models.BusinessRule> UpdateAsync(DataAccessLayer.Models.BusinessRule businessRule);
        Task<bool> DeleteAsync(int id);
        Task<List<DataAccessLayer.Models.BusinessRule>> GetActiveRulesAsync();
    }
}


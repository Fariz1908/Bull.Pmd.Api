using Bull.Pmd.Business.Interfaces;
using Bull.Pmd.Data;
using Bull.Pmd.Data.Models;
using Microsoft.Extensions.Logging;

namespace Bull.Pmd.Business
{
    public class DomainServices : IDomainServices
    {
        private readonly DataContext _dataContext;
        private readonly ILogger<DomainServices> _logger;

        public DomainServices(DataContext dataContext, ILogger<DomainServices> logger)
        {
            _dataContext = dataContext;
            _logger = logger;
        }

        public IQueryable<MEmployee> GetAllEmployee()
        {
            return _dataContext.MEmployees;
        }

        public IQueryable<RefUser> GetAllRefUsers()
        {
            return _dataContext.RefUsers;
        }

        public void InsertRefUser(RefUser model)
        {
            try
            {
                _dataContext.RefUsers.Add(model);
            }
            catch (Exception ex)
            {
                _logger.LogError($"method: InsertRefUser(), " +
                    $"model: {model}, " +
                    $"message: {ex.Message}");
                throw;
            }
        }

        public void SaveChanges()
        {
            _dataContext.SaveChanges();
        }
    }
}

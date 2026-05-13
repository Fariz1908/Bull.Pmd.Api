using Bull.Pmd.Data.Models;

namespace Bull.Pmd.Business.Interfaces
{
    public interface IDomainServices
    {
        // Read Models
        IQueryable<MEmployee> GetAllEmployee();
        IQueryable<RefUser> GetAllRefUsers();

        // Insert, Update, Delete Models
        void InsertRefUser(RefUser model);

        void SaveChanges();
    }
}

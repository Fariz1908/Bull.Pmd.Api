using Bull.Pmd.Common.AppModels;

namespace Bull.Pmd.Business.Interfaces
{
    public interface IUserServices
    {
        UserAuth? GetUserById(string userId);

        Task<ResultBase> GeneratePassword(string userId, string password);
    }
}

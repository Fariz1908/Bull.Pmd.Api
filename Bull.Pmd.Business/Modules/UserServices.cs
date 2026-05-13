using Bull.Pmd.Business.Interfaces;
using Bull.Pmd.Common.AppModels;
using Bull.Pmd.Common.Constants;
using Bull.Pmd.Data.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Bull.Pmd.Business.Modules
{
    public class UserServices : IUserServices
    {
        private readonly IDomainServices _domainServices;
        private readonly ILogger<UserServices> _logger;
        private readonly AppSettings _appSettings;

        public UserServices(IDomainServices domainService, ILogger<UserServices> logger, IOptions<AppSettings> appSettings)
        {
            _domainServices = domainService;
            _appSettings = appSettings.Value;
            _logger = logger;
        }

        public async Task<ResultBase> GeneratePassword(string userId, string password)
        {
            return await Task.Run(() =>
            {
                var now = DateTime.UtcNow;
                try
                {
                    var result = new ResultBase
                    {
                        Success = false,
                        Message = string.Empty
                    };

                    if (string.IsNullOrEmpty(userId))
                        throw new Exception("Field is empty");

                    var employee = _domainServices.GetAllEmployee().SingleOrDefault(x => x.LoginName.ToLower().Equals(userId.ToLower()));
                    if (employee == null)
                        throw new Exception(MessageConstants.S_DATA_NOT_FOUND);

                    var refUser = _domainServices.GetAllRefUsers().SingleOrDefault(x => x.UserId == userId);
                    if (refUser != null)
                        throw new Exception(MessageConstants.S_DATA_ALREADY_EXISTS);

                    var newRefUser = new RefUser
                    {
                        Id = Guid.NewGuid(),
                        UserId = userId,
                        FullName = employee.Name,
                        Password = BCrypt.Net.BCrypt.HashPassword(password),
                        CreatedBy = "System",
                        CreatedAt = now
                    };

                    _domainServices.InsertRefUser(newRefUser);

                    result.Success = true;
                    result.Message = $"The password has been saved";

                    _domainServices.SaveChanges();

                    return result;
                }
                catch (Exception ex)
                {
                    _logger.LogError($"method: GenerateCrewPassword(), " +
                        $"message: {ex.Message}");
                    throw;
                }
            }).ConfigureAwait(false);
        }

        public UserAuth? GetUserById(string userId)
        {
            UserAuth? userAuth = (from a in _domainServices.GetAllRefUsers()
                                  where a.UserId.ToLower().Equals(userId)
                                  select new UserAuth
                                  {
                                      UserId = a.UserId,
                                      FullName = a.FullName,
                                      PasswordHash = a.Password,
                                      IsPermitToLogin = true,
                                      AppSource = "WebApps"
                                  }).SingleOrDefault();

            return userAuth;
        }
    }
}

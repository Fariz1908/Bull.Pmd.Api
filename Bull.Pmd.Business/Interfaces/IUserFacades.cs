using Bull.Pmd.Common.AppModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bull.Pmd.Business.Interfaces
{
    public interface IUserFacades
    {
        Task<ResultBase> GeneratePassword(string userId, string password);
    }
}

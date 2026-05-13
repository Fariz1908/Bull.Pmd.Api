using Azure.Core;
using Bull.Pmd.Business.Interfaces;
using Bull.Pmd.Common.AppModels;
using System;
using System.Collections.Generic;
using System.Text;

namespace Bull.Pmd.Business.Facades
{
    public class UserFacades : IUserFacades
    {
        private readonly IUserServices _userServices;

        public UserFacades(IUserServices userServices)
        {
            _userServices = userServices;
        }

        public async Task<ResultBase> GeneratePassword(string userId, string password)
        {
            var result = await _userServices.GeneratePassword(userId, password);

            return result;
        }
    }
}

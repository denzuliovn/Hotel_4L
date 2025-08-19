using BusinessObjects.Entities;
using System.Collections.Generic;

namespace Repositories
{
    public interface IAuthenticationRepository
    {
        List<Authentication> GetAuthentications();
        Authentication GetAuthenticationByUsername(string username);
        void SaveAuthentication(Authentication authentication);
        void UpdateAuthentication(Authentication authentication);
        void DeleteAuthentication(Authentication authentication);
    }
}
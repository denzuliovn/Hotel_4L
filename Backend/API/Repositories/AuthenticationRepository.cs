using BusinessObjects.Entities;
using DataAccessObjects;
using System.Collections.Generic;

namespace Repositories
{
    public class AuthenticationRepository : IAuthenticationRepository
    {
        public List<Authentication> GetAuthentications() => AuthenticationDAO.GetAuthentications();
        public Authentication GetAuthenticationByUsername(string username) => AuthenticationDAO.GetAuthenticationByUsername(username);
        public void SaveAuthentication(Authentication authentication) => AuthenticationDAO.SaveAuthentication(authentication);
        public void UpdateAuthentication(Authentication authentication) => AuthenticationDAO.UpdateAuthentication(authentication);
        public void DeleteAuthentication(Authentication authentication) => AuthenticationDAO.DeleteAuthentication(authentication);
    }
}
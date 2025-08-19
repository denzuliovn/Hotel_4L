using BusinessObjects.Entities;
using System.Collections.Generic;
using HotelManagementAPI.Models;

namespace Services
{
    public interface IAuthenticationService
    {
        List<Authentication> GetAuthentications();
        Authentication GetAuthenticationByUsername(string username);
        Authentication Login(string username, string password);
        void SaveAuthentication(Authentication authentication);
        void UpdateAuthentication(Authentication authentication);
        void DeleteAuthentication(Authentication authentication);
        void Register(RegisterRequestDTO request); // Added
    }
}
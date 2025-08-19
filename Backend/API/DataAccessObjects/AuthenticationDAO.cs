using BusinessObjects.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace DataAccessObjects
{
    public class AuthenticationDAO
    {
        public static List<Authentication> GetAuthentications()
        {
            try
            {
                using var db = new HotelDbContext();
                return db.Authentications.ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static Authentication GetAuthenticationByUsername(string username)
        {
            try
            {
                using var db = new HotelDbContext();
                return db.Authentications.FirstOrDefault(a => a.Username == username);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void SaveAuthentication(Authentication authentication)
        {
            try
            {
                using var context = new HotelDbContext();
                context.Authentications.Add(authentication);
                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void UpdateAuthentication(Authentication authentication)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingAuth = context.Authentications.FirstOrDefault(a => a.Username == authentication.Username);
                if (existingAuth == null)
                {
                    throw new Exception($"Authentication with Username '{authentication.Username}' not found.");
                }

                existingAuth.PasswordHash = authentication.PasswordHash;
                existingAuth.RoleName = authentication.RoleName;
                existingAuth.Status = authentication.Status;

                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void DeleteAuthentication(Authentication authentication)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingAuth = context.Authentications.SingleOrDefault(a => a.Username == authentication.Username);
                if (existingAuth != null)
                {
                    context.Authentications.Remove(existingAuth);
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}
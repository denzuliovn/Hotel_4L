using BusinessObjects.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects
{
    public class GuestDAO
    {
        public static List<Guest> GetGuests()
        {
            try
            {
                using var context = new HotelDbContext();
                return context.Guests.ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static Guest GetGuestById(string id)
        {
            try
            {
                using var context = new HotelDbContext();
                return context.Guests.FirstOrDefault(g => g.GuestID == id);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void SaveGuest(Guest guest)
        {
            try
            {
                using var context = new HotelDbContext();
                context.Guests.Add(guest);
                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void UpdateGuest(Guest guest)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingGuest = context.Guests.FirstOrDefault(g => g.GuestID == guest.GuestID);
                if (existingGuest != null)
                {
                    existingGuest.GName = guest.GName;
                    existingGuest.DOB = guest.DOB;
                    existingGuest.Guardian = guest.Guardian;
                    context.SaveChanges();
                }
                else
                {
                    throw new Exception($"Guest with ID '{guest.GuestID}' not found.");
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void DeleteGuest(Guest guest)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingGuest = context.Guests.FirstOrDefault(g => g.GuestID == guest.GuestID);
                if (existingGuest != null)
                {
                    context.Guests.Remove(existingGuest);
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
using BusinessObjects.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace DataAccessObjects
{
    public class GuestBDetailDAO
    {
        public static List<Guest_BDetail> GetGuest_BDetails()
        {
            try
            {
                using var db = new HotelDbContext();
                return db.Guest_BDetails
                    .Include(gbd => gbd.BookingDetail)
                    .Include(gbd => gbd.Guest)
                    .ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static Guest_BDetail GetGuestBDetailById(string detailId, string guestId)
        {
            try
            {
                using var db = new HotelDbContext();
                return db.Guest_BDetails
                    .Include(gbd => gbd.BookingDetail)
                    .Include(gbd => gbd.Guest)
                    .FirstOrDefault(gbd => gbd.DetailID == detailId && gbd.GuestID == guestId);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void SaveGuestBDetail(Guest_BDetail guestBDetail)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingBookingDetail = context.BookingDetails.Find(guestBDetail.DetailID);
                if (existingBookingDetail == null)
                {
                    throw new Exception("Invalid DetailID.");
                }
                var existingGuest = context.Guests.Find(guestBDetail.GuestID);
                if (existingGuest == null)
                {
                    throw new Exception("Invalid GuestID.");
                }
                guestBDetail.BookingDetail = existingBookingDetail;
                guestBDetail.Guest = existingGuest;
                context.Guest_BDetails.Add(guestBDetail);
                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void UpdateGuestBDetail(Guest_BDetail guestBDetail)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingGuestBDetail = context.Guest_BDetails
                    .Include(gbd => gbd.BookingDetail)
                    .Include(gbd => gbd.Guest)
                    .FirstOrDefault(gbd => gbd.DetailID == guestBDetail.DetailID && gbd.GuestID == guestBDetail.GuestID);

                if (existingGuestBDetail == null)
                {
                    throw new Exception($"Guest_BDetail with DetailID '{guestBDetail.DetailID}' and GuestID '{guestBDetail.GuestID}' not found.");
                }

                // Since DetailID and GuestID are the primary key, updating them requires a delete-and-insert
                if (guestBDetail.DetailID != existingGuestBDetail.DetailID || guestBDetail.GuestID != existingGuestBDetail.GuestID)
                {
                    var newBookingDetail = context.BookingDetails.Find(guestBDetail.DetailID);
                    if (newBookingDetail == null)
                    {
                        throw new Exception("Invalid DetailID.");
                    }
                    var newGuest = context.Guests.Find(guestBDetail.GuestID);
                    if (newGuest == null)
                    {
                        throw new Exception("Invalid GuestID.");
                    }
                    existingGuestBDetail.DetailID = guestBDetail.DetailID;
                    existingGuestBDetail.GuestID = guestBDetail.GuestID;
                    existingGuestBDetail.BookingDetail = newBookingDetail;
                    existingGuestBDetail.Guest = newGuest;
                }

                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void DeleteGuestBDetail(Guest_BDetail guestBDetail)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingGuestBDetail = context.Guest_BDetails
                    .SingleOrDefault(gbd => gbd.DetailID == guestBDetail.DetailID && gbd.GuestID == guestBDetail.GuestID);
                if (existingGuestBDetail != null)
                {
                    context.Guest_BDetails.Remove(existingGuestBDetail);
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
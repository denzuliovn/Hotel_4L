using BusinessObjects.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects
{
    public class AmenitiesDAO
    {
        public static List<Amenities> GetAmenities()
        {
            try
            {
                using var context = new HotelDbContext();
                return context.Amenities.Include(a => a.RoomType).ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static Amenities GetAmenityById(string rTypeId, string amenityName)
        {
            try
            {
                using var context = new HotelDbContext();
                return context.Amenities.Include(a => a.RoomType)
                    .FirstOrDefault(a => a.RTypeID == rTypeId && a.AmenityName == amenityName);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void SaveAmenity(Amenities amenity)
        {
            try
            {
                using var context = new HotelDbContext();
                var roomType = context.RoomTypes.Find(amenity.RTypeID);
                if (roomType == null)
                {
                    throw new Exception($"RoomType with ID '{amenity.RTypeID}' not found.");
                }
                amenity.RoomType = roomType;
                context.Amenities.Add(amenity);
                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void UpdateAmenity(Amenities amenity)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingAmenity = context.Amenities.FirstOrDefault(a => a.RTypeID == amenity.RTypeID && a.AmenityName == amenity.AmenityName);
                if (existingAmenity != null)
                {
                    // Only RTypeID can be updated since AmenityName is part of the key
                    if (existingAmenity.RTypeID != amenity.RTypeID)
                    {
                        var roomType = context.RoomTypes.Find(amenity.RTypeID);
                        if (roomType == null)
                        {
                            throw new Exception($"RoomType with ID '{amenity.RTypeID}' not found.");
                        }
                        existingAmenity.RTypeID = amenity.RTypeID;
                        existingAmenity.RoomType = roomType;
                    }
                    context.SaveChanges();
                }
                else
                {
                    throw new Exception($"Amenity with RTypeID '{amenity.RTypeID}' and AmenityName '{amenity.AmenityName}' not found.");
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void DeleteAmenity(Amenities amenity)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingAmenity = context.Amenities.FirstOrDefault(a => a.RTypeID == amenity.RTypeID && a.AmenityName == amenity.AmenityName);
                if (existingAmenity != null)
                {
                    context.Amenities.Remove(existingAmenity);
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static List<Amenities> GetAmenitiesByRoomType(string rTypeId)
        {
            try
            {
                using var context = new HotelDbContext();
                return context.Amenities
                    .Include(a => a.RoomType)
                    .Where(a => a.RTypeID == rTypeId)
                    .ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}
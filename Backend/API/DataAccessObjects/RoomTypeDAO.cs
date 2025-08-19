using BusinessObjects.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects
{
    public class RoomTypeDAO
    {
        public static List<RoomType> GetRoomTypes()
        {
            try
            {
                using var context = new HotelDbContext();
                return context.RoomTypes.ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static RoomType GetRoomTypeById(string id)
        {
            try
            {
                using var context = new HotelDbContext();
                return context.RoomTypes
                    .FirstOrDefault(rt => rt.RTypeID == id);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void SaveRoomType(RoomType roomType)
        {
            try
            {
                using var context = new HotelDbContext();
                context.RoomTypes.Add(roomType);
                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void UpdateRoomType(RoomType roomType)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingRoomType = context.RoomTypes
                    .FirstOrDefault(rt => rt.RTypeID == roomType.RTypeID);
                if (existingRoomType != null)
                {
                    existingRoomType.TypeName = roomType.TypeName;
                    existingRoomType.Price = roomType.Price;
                    existingRoomType.MaxGuests = roomType.MaxGuests;
                    existingRoomType.Area = roomType.Area;
                    context.SaveChanges();
                }
                else
                {
                    throw new Exception($"RoomType with ID '{roomType.RTypeID}' not found.");
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void DeleteRoomType(RoomType roomType)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingRoomType = context.RoomTypes
                    .SingleOrDefault(rt => rt.RTypeID == roomType.RTypeID);
                if (existingRoomType != null)
                {
                    context.RoomTypes.Remove(existingRoomType);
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
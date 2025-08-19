using BusinessObjects.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects
{
    public class RoomDAO
    {
        public static List<Room> GetRooms()
        {
            var listRooms = new List<Room>();
            try
            {
                using var db = new HotelDbContext();
                listRooms = db.Rooms
                    .Include(r => r.RoomType)
                    .ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
            return listRooms;
        }

        public static Room GetRoomById(string id)
        {
            using var db = new HotelDbContext();
            return db.Rooms
                .Include(r => r.RoomType)
                .FirstOrDefault(r => r.RoomID == id);
        }

        public static void SaveRoom(Room room)
        {
            try
            {
                using var context = new HotelDbContext();
                if (room.RoomType != null && room.RoomType.RTypeID != null)
                {
                    var existingRoomType = context.RoomTypes.Find(room.RoomType.RTypeID);
                    if (existingRoomType == null)
                    {
                        throw new Exception("Invalid RoomType ID.");
                    }
                    room.RoomType = existingRoomType;
                }
                context.Rooms.Add(room);
                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void UpdateRoom(Room room)
        {
            try
            {
                using var context = new HotelDbContext();
                // Fetch the existing room from the context
                var existingRoom = context.Rooms
                    .Include(r => r.RoomType) // Include RoomType if needed
                    .FirstOrDefault(r => r.RoomID == room.RoomID);

                if (existingRoom == null)
                {
                    throw new Exception($"Room with ID '{room.RoomID}' not found.");
                }

                // Update only the fields provided
                existingRoom.RoomStatus = room.RoomStatus;
                if (room.RTypeID != existingRoom.RTypeID)
                {
                    var roomType = context.RoomTypes.Find(room.RTypeID);
                    if (roomType == null)
                    {
                        throw new Exception("Invalid RoomType ID.");
                    }
                    existingRoom.RTypeID = room.RTypeID;
                    existingRoom.RoomType = roomType;
                }

                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void DeleteRoom(Room room)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingRoom = context.Rooms
                    .SingleOrDefault(r => r.RoomID == room.RoomID);
                if (existingRoom != null)
                {
                    context.Rooms.Remove(existingRoom);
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
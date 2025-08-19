using BusinessObjects.Entities;
using DataAccessObjects;

namespace Repositories
{
    public class RoomRepository : IRoomRepository
    {
        public List<Room> GetRooms() => RoomDAO.GetRooms();

        public Room GetRoomById(string id) => RoomDAO.GetRoomById(id);

        public void SaveRoom(Room room) => RoomDAO.SaveRoom(room);

        public void UpdateRoom(Room room) => RoomDAO.UpdateRoom(room);

        public void DeleteRoom(Room room) => RoomDAO.DeleteRoom(room);
    }
}
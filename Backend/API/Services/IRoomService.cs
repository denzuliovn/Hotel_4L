using BusinessObjects.Entities;

namespace Services
{
    public interface IRoomService
    {
        List<Room> GetRooms();
        Room GetRoomById(string id);
        void SaveRoom(Room room);
        void UpdateRoom(Room room);
        void DeleteRoom(Room room);
    }
}
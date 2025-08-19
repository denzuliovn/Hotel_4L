using BusinessObjects.Entities;

namespace Repositories
{
    public interface IRoomRepository
    {
        List<Room> GetRooms();
        Room GetRoomById(string id);
        void SaveRoom(Room room);
        void UpdateRoom(Room room);
        void DeleteRoom(Room room);
    }
}
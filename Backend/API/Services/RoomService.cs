using BusinessObjects.Entities;
using Repositories;

namespace Services
{
    public class RoomService : IRoomService
    {
        private readonly IRoomRepository _roomRepository;

        public RoomService()
        {
            _roomRepository = new RoomRepository();
        }

        public List<Room> GetRooms() => _roomRepository.GetRooms();

        public Room GetRoomById(string id) => _roomRepository.GetRoomById(id);

        public void SaveRoom(Room room) => _roomRepository.SaveRoom(room);

        public void UpdateRoom(Room room) => _roomRepository.UpdateRoom(room);

        public void DeleteRoom(Room room) => _roomRepository.DeleteRoom(room);
    }
}
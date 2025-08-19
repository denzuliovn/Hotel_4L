using BusinessObjects.Entities;
using Repositories;

namespace Services
{
    public class RoomTypeService : IRoomTypeService
    {
        private readonly IRoomTypeRepository _roomTypeRepository;

        public RoomTypeService()
        {
            _roomTypeRepository = new RoomTypeRepository();
        }

        public List<RoomType> GetRoomTypes() => _roomTypeRepository.GetRoomTypes();

        public RoomType GetRoomTypeById(string id) => _roomTypeRepository.GetRoomTypeById(id);

        public void SaveRoomType(RoomType roomType) => _roomTypeRepository.SaveRoomType(roomType);

        public void UpdateRoomType(RoomType roomType) => _roomTypeRepository.UpdateRoomType(roomType);

        public void DeleteRoomType(RoomType roomType) => _roomTypeRepository.DeleteRoomType(roomType);
    }
}
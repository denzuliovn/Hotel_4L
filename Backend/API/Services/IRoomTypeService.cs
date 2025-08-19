using BusinessObjects.Entities;

namespace Services
{
    public interface IRoomTypeService
    {
        List<RoomType> GetRoomTypes();
        RoomType GetRoomTypeById(string id);
        void SaveRoomType(RoomType roomType);
        void UpdateRoomType(RoomType roomType);
        void DeleteRoomType(RoomType roomType);
    }
}
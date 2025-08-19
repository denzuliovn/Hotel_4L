using BusinessObjects.Entities;
using DataAccessObjects;

namespace Repositories
{
    public class RoomTypeRepository : IRoomTypeRepository
    {
        public List<RoomType> GetRoomTypes() => RoomTypeDAO.GetRoomTypes();

        public RoomType GetRoomTypeById(string id) => RoomTypeDAO.GetRoomTypeById(id);

        public void SaveRoomType(RoomType roomType) => RoomTypeDAO.SaveRoomType(roomType);

        public void UpdateRoomType(RoomType roomType) => RoomTypeDAO.UpdateRoomType(roomType);

        public void DeleteRoomType(RoomType roomType) => RoomTypeDAO.DeleteRoomType(roomType);
    }
}
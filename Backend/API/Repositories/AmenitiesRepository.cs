using BusinessObjects.Entities;
using DataAccessObjects;

namespace Repositories
{
    public class AmenitiesRepository : IAmenitiesRepository
    {
        public List<Amenities> GetAmenities() => AmenitiesDAO.GetAmenities();

        public Amenities GetAmenityById(string rTypeId, string amenityName) => AmenitiesDAO.GetAmenityById(rTypeId, amenityName);

        public void SaveAmenity(Amenities amenity) => AmenitiesDAO.SaveAmenity(amenity);

        public void UpdateAmenity(Amenities amenity) => AmenitiesDAO.UpdateAmenity(amenity);

        public void DeleteAmenity(Amenities amenity) => AmenitiesDAO.DeleteAmenity(amenity);

        public List<Amenities> GetAmenitiesByRoomType(string rTypeId) => AmenitiesDAO.GetAmenitiesByRoomType(rTypeId);
    }
}
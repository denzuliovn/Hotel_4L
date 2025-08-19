using BusinessObjects.Entities;

namespace Repositories
{
    public interface IAmenitiesRepository
    {
        List<Amenities> GetAmenities();
        Amenities GetAmenityById(string rTypeId, string amenityName);
        void SaveAmenity(Amenities amenity);
        void UpdateAmenity(Amenities amenity);
        void DeleteAmenity(Amenities amenity);
        List<Amenities> GetAmenitiesByRoomType(string rTypeId); // New method
    }
}
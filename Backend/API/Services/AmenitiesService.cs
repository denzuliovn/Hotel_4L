using BusinessObjects.Entities;
using Repositories;

namespace Services
{
    public class AmenitiesService : IAmenitiesService
    {
        private readonly IAmenitiesRepository _amenitiesRepository;

        public AmenitiesService(IAmenitiesRepository amenitiesRepository)
        {
            _amenitiesRepository = amenitiesRepository;
        }

        public List<Amenities> GetAmenities() => _amenitiesRepository.GetAmenities();

        public Amenities GetAmenityById(string rTypeId, string amenityName) => _amenitiesRepository.GetAmenityById(rTypeId, amenityName);

        public void SaveAmenity(Amenities amenity) => _amenitiesRepository.SaveAmenity(amenity);

        public void UpdateAmenity(Amenities amenity) => _amenitiesRepository.UpdateAmenity(amenity);

        public void DeleteAmenity(Amenities amenity) => _amenitiesRepository.DeleteAmenity(amenity);

        public List<Amenities> GetAmenitiesByRoomType(string rTypeId) => _amenitiesRepository.GetAmenitiesByRoomType(rTypeId);
    }
}
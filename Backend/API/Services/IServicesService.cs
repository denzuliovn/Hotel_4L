using BusinessObjects.Entities;

namespace Services
{
    public interface IServicesService
    {
        List<BusinessObjects.Entities.Services> GetServices();
        BusinessObjects.Entities.Services GetServiceById(string rTypeId, string serviceName);
        void SaveService(BusinessObjects.Entities.Services service);
        void UpdateService(BusinessObjects.Entities.Services service);
        void DeleteService(BusinessObjects.Entities.Services service);
        List<BusinessObjects.Entities.Services> GetServicesByRoomType(string rTypeId); // New method
    }
}
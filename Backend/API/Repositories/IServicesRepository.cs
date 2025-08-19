using BusinessObjects.Entities;

namespace Repositories
{
    public interface IServicesRepository
    {
        List<BusinessObjects.Entities.Services> GetServices();
        BusinessObjects.Entities.Services GetServiceById(string rTypeId, string serviceName);
        void SaveService(BusinessObjects.Entities.Services service);
        void UpdateService(BusinessObjects.Entities.Services service);
        void DeleteService(BusinessObjects.Entities.Services service);
        List<BusinessObjects.Entities.Services> GetServicesByRoomType(string rTypeId); // New method
    }
}
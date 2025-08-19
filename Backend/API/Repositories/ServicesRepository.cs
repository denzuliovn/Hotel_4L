using BusinessObjects.Entities;
using DataAccessObjects;

namespace Repositories
{
    public class ServicesRepository : IServicesRepository
    {
        public List<BusinessObjects.Entities.Services> GetServices() => ServicesDAO.GetServices();

        public BusinessObjects.Entities.Services GetServiceById(string rTypeId, string serviceName) => ServicesDAO.GetServiceById(rTypeId, serviceName);

        public void SaveService(BusinessObjects.Entities.Services service) => ServicesDAO.SaveService(service);

        public void UpdateService(BusinessObjects.Entities.Services service) => ServicesDAO.UpdateService(service);

        public void DeleteService(BusinessObjects.Entities.Services service) => ServicesDAO.DeleteService(service);

        public List<BusinessObjects.Entities.Services> GetServicesByRoomType(string rTypeId) => ServicesDAO.GetServicesByRoomType(rTypeId);
    }
}
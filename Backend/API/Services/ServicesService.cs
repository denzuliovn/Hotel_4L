using BusinessObjects.Entities;
using Repositories;

namespace Services
{
    public class ServicesService : IServicesService
    {
        private readonly IServicesRepository _servicesRepository;

        public ServicesService(IServicesRepository servicesRepository)
        {
            _servicesRepository = servicesRepository;
        }

        public List<BusinessObjects.Entities.Services> GetServices() => _servicesRepository.GetServices();

        public BusinessObjects.Entities.Services GetServiceById(string rTypeId, string serviceName) => _servicesRepository.GetServiceById(rTypeId, serviceName);

        public void SaveService(BusinessObjects.Entities.Services service) => _servicesRepository.SaveService(service);

        public void UpdateService(BusinessObjects.Entities.Services service) => _servicesRepository.UpdateService(service);

        public void DeleteService(BusinessObjects.Entities.Services service) => _servicesRepository.DeleteService(service);

        public List<BusinessObjects.Entities.Services> GetServicesByRoomType(string rTypeId) => _servicesRepository.GetServicesByRoomType(rTypeId);
    }
}
using BusinessObjects.Entities;
using Repositories;

namespace Services
{
    public class ExtraServiceService : IExtraServiceService
    {
        private readonly IExtraServiceRepository _extraServiceRepository;

        public ExtraServiceService(IExtraServiceRepository extraServiceRepository)
        {
            _extraServiceRepository = extraServiceRepository;
        }

        public List<ExtraService> GetExtraServices() => _extraServiceRepository.GetExtraServices();

        public ExtraService GetExtraServiceById(string id) => _extraServiceRepository.GetExtraServiceById(id);

        public void SaveExtraService(ExtraService extraService) => _extraServiceRepository.SaveExtraService(extraService);

        public void UpdateExtraService(ExtraService extraService) => _extraServiceRepository.UpdateExtraService(extraService);

        public void DeleteExtraService(ExtraService extraService) => _extraServiceRepository.DeleteExtraService(extraService);
    }
}
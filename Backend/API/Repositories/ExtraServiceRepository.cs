using BusinessObjects.Entities;
using DataAccessObjects;

namespace Repositories
{
    public class ExtraServiceRepository : IExtraServiceRepository
    {
        public List<ExtraService> GetExtraServices() => ExtraServiceDAO.GetExtraServices();

        public ExtraService GetExtraServiceById(string id) => ExtraServiceDAO.GetExtraServiceById(id);

        public void SaveExtraService(ExtraService extraService) => ExtraServiceDAO.SaveExtraService(extraService);

        public void UpdateExtraService(ExtraService extraService) => ExtraServiceDAO.UpdateExtraService(extraService);

        public void DeleteExtraService(ExtraService extraService) => ExtraServiceDAO.DeleteExtraService(extraService);
    }
}
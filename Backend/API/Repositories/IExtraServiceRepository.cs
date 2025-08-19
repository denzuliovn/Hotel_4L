using BusinessObjects.Entities;

namespace Repositories
{
    public interface IExtraServiceRepository
    {
        List<ExtraService> GetExtraServices();
        ExtraService GetExtraServiceById(string id);
        void SaveExtraService(ExtraService extraService);
        void UpdateExtraService(ExtraService extraService);
        void DeleteExtraService(ExtraService extraService);
    }
}
using BusinessObjects.Entities;

namespace Services
{
    public interface IExtraServiceService
    {
        List<ExtraService> GetExtraServices();
        ExtraService GetExtraServiceById(string id);
        void SaveExtraService(ExtraService extraService);
        void UpdateExtraService(ExtraService extraService);
        void DeleteExtraService(ExtraService extraService);
    }
}
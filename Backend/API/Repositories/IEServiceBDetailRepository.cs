using BusinessObjects.Entities;
using System.Collections.Generic;

namespace Repositories
{
    public interface IEServiceBDetailRepository
    {
        List<EService_BDetail> GetEServiceBDetails();
        EService_BDetail GetEServiceBDetailById(string detailId, string eServiceId);
        void SaveEServiceBDetail(EService_BDetail eServiceBDetail);
        void UpdateEServiceBDetail(EService_BDetail eServiceBDetail);
        void DeleteEServiceBDetail(EService_BDetail eServiceBDetail);
    }
}   
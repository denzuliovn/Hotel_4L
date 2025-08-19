using BusinessObjects.Entities;
using DataAccessObjects;
using System.Collections.Generic;

namespace Repositories
{
    public class EServiceBDetailRepository : IEServiceBDetailRepository
    {
        public List<EService_BDetail> GetEServiceBDetails() => EServiceBDetailDAO.GetEServiceBDetails();
        public EService_BDetail GetEServiceBDetailById(string detailId, string eServiceId) => EServiceBDetailDAO.GetEServiceBDetailById(detailId, eServiceId);
        public void SaveEServiceBDetail(EService_BDetail eServiceBDetail) => EServiceBDetailDAO.SaveEServiceBDetail(eServiceBDetail);
        public void UpdateEServiceBDetail(EService_BDetail eServiceBDetail) => EServiceBDetailDAO.UpdateEServiceBDetail(eServiceBDetail);
        public void DeleteEServiceBDetail(EService_BDetail eServiceBDetail) => EServiceBDetailDAO.DeleteEServiceBDetail(eServiceBDetail);
    }
}
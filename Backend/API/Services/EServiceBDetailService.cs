using BusinessObjects.Entities;
using Repositories;
using System.Collections.Generic;

namespace Services
{
    public class EServiceBDetailService : IEServiceBDetailService
    {
        private readonly IEServiceBDetailRepository _eServiceBDetailRepository;

        public EServiceBDetailService(IEServiceBDetailRepository eServiceBDetailRepository)
        {
            _eServiceBDetailRepository = eServiceBDetailRepository;
        }

        public List<EService_BDetail> GetEServiceBDetails() => _eServiceBDetailRepository.GetEServiceBDetails();
        public EService_BDetail GetEServiceBDetailById(string detailId, string eServiceId) => _eServiceBDetailRepository.GetEServiceBDetailById(detailId, eServiceId);
        public void SaveEServiceBDetail(EService_BDetail eServiceBDetail) => _eServiceBDetailRepository.SaveEServiceBDetail(eServiceBDetail);
        public void UpdateEServiceBDetail(EService_BDetail eServiceBDetail) => _eServiceBDetailRepository.UpdateEServiceBDetail(eServiceBDetail);
        public void DeleteEServiceBDetail(EService_BDetail eServiceBDetail) => _eServiceBDetailRepository.DeleteEServiceBDetail(eServiceBDetail);
    }
}
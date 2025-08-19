using BusinessObjects.Entities;
using Repositories;
using System.Collections.Generic;

namespace Services
{
    public class GuestBDetailService : IGuestBDetailService
    {
        private readonly IGuestBDetailRepository _guestBDetailRepository;

        public GuestBDetailService(IGuestBDetailRepository guestBDetailRepository)
        {
            _guestBDetailRepository = guestBDetailRepository;
        }

        public List<Guest_BDetail> GetGuestBDetails() => _guestBDetailRepository.GetGuestBDetails();
        public Guest_BDetail GetGuestBDetailById(string detailId, string guestId) => _guestBDetailRepository.GetGuestBDetailById(detailId, guestId);
        public void SaveGuestBDetail(Guest_BDetail guestBDetail) => _guestBDetailRepository.SaveGuestBDetail(guestBDetail);
        public void UpdateGuestBDetail(Guest_BDetail guestBDetail) => _guestBDetailRepository.UpdateGuestBDetail(guestBDetail);
        public void DeleteGuestBDetail(Guest_BDetail guestBDetail) => _guestBDetailRepository.DeleteGuestBDetail(guestBDetail);
    }
}
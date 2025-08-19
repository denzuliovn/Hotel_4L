using BusinessObjects.Entities;
using DataAccessObjects;
using System.Collections.Generic;

namespace Repositories
{
    public class GuestBDetailRepository : IGuestBDetailRepository
    {
        public List<Guest_BDetail> GetGuestBDetails() => GuestBDetailDAO.GetGuest_BDetails();
        public Guest_BDetail GetGuestBDetailById(string detailId, string guestId) => GuestBDetailDAO.GetGuestBDetailById(detailId, guestId);
        public void SaveGuestBDetail(Guest_BDetail guestBDetail) => GuestBDetailDAO.SaveGuestBDetail(guestBDetail);
        public void UpdateGuestBDetail(Guest_BDetail guestBDetail) => GuestBDetailDAO.UpdateGuestBDetail(guestBDetail);
        public void DeleteGuestBDetail(Guest_BDetail guestBDetail) => GuestBDetailDAO.DeleteGuestBDetail(guestBDetail);
    }
}
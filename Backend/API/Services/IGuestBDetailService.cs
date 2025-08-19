using BusinessObjects.Entities;
using System.Collections.Generic;

namespace Services
{
    public interface IGuestBDetailService
    {
        List<Guest_BDetail> GetGuestBDetails();
        Guest_BDetail GetGuestBDetailById(string detailId, string guestId);
        void SaveGuestBDetail(Guest_BDetail guestBDetail);
        void UpdateGuestBDetail(Guest_BDetail guestBDetail);
        void DeleteGuestBDetail(Guest_BDetail guestBDetail);
    }
}
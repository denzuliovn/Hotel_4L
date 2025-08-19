using BusinessObjects.Entities;
using DataAccessObjects;

namespace Repositories
{
    public class GuestRepository : IGuestRepository
    {
        public List<Guest> GetGuests() => GuestDAO.GetGuests();

        public Guest GetGuestById(string id) => GuestDAO.GetGuestById(id);

        public void SaveGuest(Guest guest) => GuestDAO.SaveGuest(guest);

        public void UpdateGuest(Guest guest) => GuestDAO.UpdateGuest(guest);

        public void DeleteGuest(Guest guest) => GuestDAO.DeleteGuest(guest);
    }
}
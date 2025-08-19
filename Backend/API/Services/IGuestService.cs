using BusinessObjects.Entities;

namespace Services
{
    public interface IGuestService
    {
        List<Guest> GetGuests();
        Guest GetGuestById(string id);
        void SaveGuest(Guest guest);
        void UpdateGuest(Guest guest);
        void DeleteGuest(Guest guest);
    }
}
using BusinessObjects.Entities;

namespace Repositories
{
    public interface IGuestRepository
    {
        List<Guest> GetGuests();
        Guest GetGuestById(string id);
        void SaveGuest(Guest guest);
        void UpdateGuest(Guest guest);
        void DeleteGuest(Guest guest);
    }
}
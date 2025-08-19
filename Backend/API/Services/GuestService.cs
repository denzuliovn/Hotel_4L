using BusinessObjects.Entities;
using Repositories;

namespace Services
{
    public class GuestService : IGuestService
    {
        private readonly IGuestRepository _guestRepository;

        public GuestService(IGuestRepository guestRepository)
        {
            _guestRepository = guestRepository;
        }

        public List<Guest> GetGuests() => _guestRepository.GetGuests();

        public Guest GetGuestById(string id) => _guestRepository.GetGuestById(id);

        public void SaveGuest(Guest guest) => _guestRepository.SaveGuest(guest);

        public void UpdateGuest(Guest guest) => _guestRepository.UpdateGuest(guest);

        public void DeleteGuest(Guest guest) => _guestRepository.DeleteGuest(guest);
    }
}
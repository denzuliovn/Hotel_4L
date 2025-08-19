using BusinessObjects.Entities;
using Repositories;

namespace Services
{
    public class PriceHistoryService : IPriceHistoryService
    {
        private readonly IPriceHistoryRepository _priceHistoryRepository;

        public PriceHistoryService(IPriceHistoryRepository priceHistoryRepository)
        {
            _priceHistoryRepository = priceHistoryRepository;
        }

        public List<PriceHistory> GetPriceHistories() => _priceHistoryRepository.GetPriceHistories();
        public PriceHistory GetPriceHistoryById(int id) => _priceHistoryRepository.GetPriceHistoryById(id);
        public List<PriceHistory> GetPriceHistoriesByRoomId(string roomId) => _priceHistoryRepository.GetPriceHistoriesByRoomId(roomId); // New method
        public void SavePriceHistory(PriceHistory priceHistory) => _priceHistoryRepository.SavePriceHistory(priceHistory);
        public void UpdatePriceHistory(PriceHistory priceHistory) => _priceHistoryRepository.UpdatePriceHistory(priceHistory);
        public void DeletePriceHistory(PriceHistory priceHistory) => _priceHistoryRepository.DeletePriceHistory(priceHistory);
    }
}
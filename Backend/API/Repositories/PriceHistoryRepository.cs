using BusinessObjects.Entities;
using DataAccessObjects;

namespace Repositories
{
    public class PriceHistoryRepository : IPriceHistoryRepository
    {
        public List<PriceHistory> GetPriceHistories() => PriceHistoryDAO.GetPriceHistories();
        public PriceHistory GetPriceHistoryById(int id) => PriceHistoryDAO.GetPriceHistoryById(id);
        public List<PriceHistory> GetPriceHistoriesByRoomId(string roomId) => PriceHistoryDAO.GetPriceHistoriesByRoomId(roomId); // New method
        public void SavePriceHistory(PriceHistory priceHistory) => PriceHistoryDAO.SavePriceHistory(priceHistory);
        public void UpdatePriceHistory(PriceHistory priceHistory) => PriceHistoryDAO.UpdatePriceHistory(priceHistory);
        public void DeletePriceHistory(PriceHistory priceHistory) => PriceHistoryDAO.DeletePriceHistory(priceHistory);
    }
}
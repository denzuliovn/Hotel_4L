using BusinessObjects.Entities;

namespace Services
{
    public interface IPriceHistoryService
    {
        List<PriceHistory> GetPriceHistories();
        PriceHistory GetPriceHistoryById(int id);
        List<PriceHistory> GetPriceHistoriesByRoomId(string roomId); // New method
        void SavePriceHistory(PriceHistory priceHistory);
        void UpdatePriceHistory(PriceHistory priceHistory);
        void DeletePriceHistory(PriceHistory priceHistory);
    }
}
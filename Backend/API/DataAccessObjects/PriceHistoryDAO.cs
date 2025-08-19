using BusinessObjects.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects
{
    public class PriceHistoryDAO
    {
        public static List<PriceHistory> GetPriceHistories()
        {
            try
            {
                using var context = new HotelDbContext();
                return context.PriceHistories
                    .Include(ph => ph.Room)
                    .ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static PriceHistory GetPriceHistoryById(int id)
        {
            try
            {
                using var context = new HotelDbContext();
                return context.PriceHistories
                    .Include(ph => ph.Room)
                    .FirstOrDefault(ph => ph.ID == id);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void SavePriceHistory(PriceHistory priceHistory)
        {
            try
            {
                using var context = new HotelDbContext();
                var room = context.Rooms.Find(priceHistory.RoomID);
                if (room == null)
                    throw new Exception($"Room with ID '{priceHistory.RoomID}' not found.");
                priceHistory.Room = room;
                context.PriceHistories.Add(priceHistory);
                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void UpdatePriceHistory(PriceHistory priceHistory)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingPriceHistory = context.PriceHistories.FirstOrDefault(ph => ph.ID == priceHistory.ID);
                if (existingPriceHistory != null)
                {
                    existingPriceHistory.Date = priceHistory.Date;
                    existingPriceHistory.Price = priceHistory.Price;

                    if (priceHistory.RoomID != existingPriceHistory.RoomID)
                    {
                        var room = context.Rooms.Find(priceHistory.RoomID);
                        if (room == null)
                            throw new Exception($"Room with ID '{priceHistory.RoomID}' not found.");
                        existingPriceHistory.RoomID = priceHistory.RoomID;
                        existingPriceHistory.Room = room;
                    }

                    context.SaveChanges();
                }
                else
                {
                    throw new Exception($"PriceHistory with ID '{priceHistory.ID}' not found.");
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void DeletePriceHistory(PriceHistory priceHistory)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingPriceHistory = context.PriceHistories.FirstOrDefault(ph => ph.ID == priceHistory.ID);
                if (existingPriceHistory != null)
                {
                    context.PriceHistories.Remove(existingPriceHistory);
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static List<PriceHistory> GetPriceHistoriesByRoomId(string roomId)
        {
            try
            {
                using var context = new HotelDbContext();
                return context.PriceHistories
                    .Include(ph => ph.Room)
                    .Where(ph => ph.RoomID == roomId)
                    .ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}
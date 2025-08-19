using BusinessObjects.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccessObjects
{
    public class FiguresDAO
    {
        public static List<Figures> GetFigures()
        {
            try
            {
                using var context = new HotelDbContext();
                return context.Figures.Include(f => f.RoomType).ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static Figures GetFigureById(string rTypeId, string figureUrl)
        {
            try
            {
                using var context = new HotelDbContext();
                return context.Figures.Include(f => f.RoomType)
                    .FirstOrDefault(f => f.RTypeID == rTypeId && f.FigureURL == figureUrl);
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void SaveFigure(Figures figure)
        {
            try
            {
                using var context = new HotelDbContext();
                var roomType = context.RoomTypes.Find(figure.RTypeID);
                if (roomType == null)
                {
                    throw new Exception($"RoomType with ID '{figure.RTypeID}' not found.");
                }
                figure.RoomType = roomType;
                context.Figures.Add(figure);
                context.SaveChanges();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void UpdateFigure(Figures figure)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingFigure = context.Figures.FirstOrDefault(f => f.RTypeID == figure.RTypeID && f.FigureURL == figure.FigureURL);
                if (existingFigure != null)
                {
                    if (existingFigure.RTypeID != figure.RTypeID)
                    {
                        var roomType = context.RoomTypes.Find(figure.RTypeID);
                        if (roomType == null)
                        {
                            throw new Exception($"RoomType with ID '{figure.RTypeID}' not found.");
                        }
                        existingFigure.RTypeID = figure.RTypeID;
                        existingFigure.RoomType = roomType;
                    }
                    context.SaveChanges();
                }
                else
                {
                    throw new Exception($"Figure with RTypeID '{figure.RTypeID}' and FigureURL '{figure.FigureURL}' not found.");
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static void DeleteFigure(Figures figure)
        {
            try
            {
                using var context = new HotelDbContext();
                var existingFigure = context.Figures.FirstOrDefault(f => f.RTypeID == figure.RTypeID && f.FigureURL == figure.FigureURL);
                if (existingFigure != null)
                {
                    context.Figures.Remove(existingFigure);
                    context.SaveChanges();
                }
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }

        public static List<Figures> GetFiguresByRoomType(string rTypeId)
        {
            try
            {
                using var context = new HotelDbContext();
                return context.Figures
                    .Include(f => f.RoomType)
                    .Where(f => f.RTypeID == rTypeId)
                    .ToList();
            }
            catch (Exception e)
            {
                throw new Exception(e.Message);
            }
        }
    }
}
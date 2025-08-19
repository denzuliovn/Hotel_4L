using BusinessObjects.Entities;

namespace Repositories
{
    public interface IFiguresRepository
    {
        List<Figures> GetFigures();
        Figures GetFigureById(string rTypeId, string figureUrl);
        void SaveFigure(Figures figure);
        void UpdateFigure(Figures figure);
        void DeleteFigure(Figures figure);
        List<Figures> GetFiguresByRoomType(string rTypeId); // New method
    }
}
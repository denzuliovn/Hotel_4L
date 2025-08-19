using BusinessObjects.Entities;
using DataAccessObjects;

namespace Repositories
{
    public class FiguresRepository : IFiguresRepository
    {
        public List<Figures> GetFigures() => FiguresDAO.GetFigures();

        public Figures GetFigureById(string rTypeId, string figureUrl) => FiguresDAO.GetFigureById(rTypeId, figureUrl);

        public void SaveFigure(Figures figure) => FiguresDAO.SaveFigure(figure);

        public void UpdateFigure(Figures figure) => FiguresDAO.UpdateFigure(figure);

        public void DeleteFigure(Figures figure) => FiguresDAO.DeleteFigure(figure);

        public List<Figures> GetFiguresByRoomType(string rTypeId) => FiguresDAO.GetFiguresByRoomType(rTypeId);
    }
}
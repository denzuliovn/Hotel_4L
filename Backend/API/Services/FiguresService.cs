using BusinessObjects.Entities;
using Repositories;

namespace Services
{
    public class FiguresService : IFiguresService
    {
        private readonly IFiguresRepository _figuresRepository;

        public FiguresService(IFiguresRepository figuresRepository)
        {
            _figuresRepository = figuresRepository;
        }

        public List<Figures> GetFigures() => _figuresRepository.GetFigures();

        public Figures GetFigureById(string rTypeId, string figureUrl) => _figuresRepository.GetFigureById(rTypeId, figureUrl);

        public void SaveFigure(Figures figure) => _figuresRepository.SaveFigure(figure);

        public void UpdateFigure(Figures figure) => _figuresRepository.UpdateFigure(figure);

        public void DeleteFigure(Figures figure) => _figuresRepository.DeleteFigure(figure);

        public List<Figures> GetFiguresByRoomType(string rTypeId) => _figuresRepository.GetFiguresByRoomType(rTypeId);
    }
}
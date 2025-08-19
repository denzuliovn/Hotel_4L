using BusinessObjects.Entities;
using Microsoft.AspNetCore.Mvc;
using Services;
using HotelManagementAPI.Models;

namespace HotelManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FiguresController : ControllerBase
    {
        private readonly IFiguresService _figuresService;

        public FiguresController(IFiguresService figuresService)
        {
            _figuresService = figuresService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Figures>>> GetFigures()
        {
            var figures = _figuresService.GetFigures();
            return Ok(figures);
        }

        [HttpGet("{rTypeId}/{figureUrl}")]
        public async Task<ActionResult<Figures>> GetFigure(string rTypeId, string figureUrl)
        {
            var figure = _figuresService.GetFigureById(rTypeId, figureUrl);
            if (figure == null)
            {
                return NotFound();
            }
            return Ok(figure);
        }

        [HttpPost]
        public async Task<ActionResult<Figures>> PostFigure([FromBody] FiguresDTO figureDto)
        {
            if (figureDto == null || string.IsNullOrEmpty(figureDto.RTypeID) || string.IsNullOrEmpty(figureDto.FigureURL))
            {
                return BadRequest("RTypeID and FigureURL are required.");
            }

            var figure = new Figures
            {
                RTypeID = figureDto.RTypeID,
                FigureURL = figureDto.FigureURL
            };

            try
            {
                _figuresService.SaveFigure(figure);
                return CreatedAtAction(nameof(GetFigure), new { rTypeId = figure.RTypeID, figureUrl = figure.FigureURL }, figure);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to save Figure: {ex.Message}");
            }
        }

        // [HttpPut("{rTypeId}/{figureUrl}")]
        // public async Task<IActionResult> PutFigure(string rTypeId, string figureUrl, [FromBody] FiguresDTO figureDto)
        // {
        //     if (figureDto == null || string.IsNullOrEmpty(figureDto.RTypeID) || string.IsNullOrEmpty(figureDto.FigureURL))
        //     {
        //         return BadRequest("RTypeID and FigureURL are required in the body.");
        //     }

        //     var existingFigure = _figuresService.GetFigureById(rTypeId, figureUrl);
        //     if (existingFigure == null)
        //     {
        //         return NotFound($"Figure with RTypeID '{rTypeId}' and FigureURL '{figureUrl}' not found.");
        //     }

        //     try
        //     {
        //         // If either key differs, delete and recreate
        //         if (figureDto.RTypeID != rTypeId || figureDto.FigureURL != figureUrl)
        //         {
        //             _figuresService.DeleteFigure(existingFigure);
        //             var newFigure = new Figures
        //             {
        //                 RTypeID = figureDto.RTypeID,
        //                 FigureURL = figureDto.FigureURL
        //             };
        //             _figuresService.SaveFigure(newFigure);
        //         }
        //         // If keys match, no update needed
        //         return NoContent();
        //     }
        //     catch (Exception ex)
        //     {
        //         return StatusCode(500, $"Failed to update Figure: {ex.Message}");
        //     }
        // }

        [HttpDelete("{rTypeId}/{figureUrl}")]
        public async Task<IActionResult> DeleteFigure(string rTypeId, string figureUrl)
        {
            var figure = _figuresService.GetFigureById(rTypeId, figureUrl);
            if (figure == null)
            {
                return NotFound($"Figure with RTypeID '{rTypeId}' and FigureURL '{figureUrl}' not found.");
            }

            try
            {
                _figuresService.DeleteFigure(figure);
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Failed to delete Figure: {ex.Message}");
            }
        }

        [HttpGet("{rTypeId}")]
        public async Task<ActionResult<IEnumerable<Figures>>> GetFiguresByRoomType(string rTypeId)
        {
            var figures = _figuresService.GetFiguresByRoomType(rTypeId);
            if (figures == null || !figures.Any())
            {
                return NotFound($"No Figures found for RoomType '{rTypeId}'.");
            }
            return Ok(figures);
        }
    }
}
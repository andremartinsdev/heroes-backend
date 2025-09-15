using Dtos;
using Heroes.Dtos;
using Heroes.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Services.Interfaces;

namespace Heroes.Controllers
{
    [ApiController]
    [Route("hero")]
    public class HeroesController : ControllerBase
    {
        private readonly ICreateHeroService _createHeroService;
        private readonly IGetHeroService _getHeroService;
        private readonly IDeleteHeroService _deleteHeroService;
        private readonly IGetHeroByIdService _getHeroByIdService;
        private readonly IUpdateHeroService _updateHeroService;

        public HeroesController(ICreateHeroService createHeroService, IGetHeroService getHeroService,
            IDeleteHeroService deleteHeroService, IGetHeroByIdService getHeroByIdService,
            IUpdateHeroService updateHeroService)
        {
            _createHeroService = createHeroService;
            _getHeroService = getHeroService;
            _deleteHeroService = deleteHeroService;
            _getHeroByIdService = getHeroByIdService;
            _updateHeroService = updateHeroService;
        }

        [HttpPost]
        public async Task Create(CreateHeroDto hero)
        {
           await _createHeroService.Perform(hero);
        }

        [HttpGet]
        public async Task<IEnumerable<GetHeroDto>> GetHeroes()
        {
            return await _getHeroService.Perform();
        }

        [HttpDelete]
        public async Task Delete(int id)
        {
            await _deleteHeroService.Perform(id);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetHeroById(int id)
        {
            var hero = await _getHeroByIdService.Perform(id);

            if(hero == null)
            {
                return NotFound();
            }

            return Ok(hero);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateHero(int id, UpdateHeroDto hero)
        {
            try
            {
                await _updateHeroService.Perform(id, hero);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}

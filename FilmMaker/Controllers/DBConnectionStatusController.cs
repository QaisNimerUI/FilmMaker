using FilmMaker.Application.Abstractions.Persistence;
using FilmMaker.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FilmMaker.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DBConnectionStatusController : ControllerBase
    {
        private readonly IFilmMakerDbContext _context;

        public DBConnectionStatusController(IFilmMakerDbContext context)
        {
            _context = context;
        }

        [HttpGet("DBConnectionStatus")]
        public async Task<IActionResult> DBConnectionStatus(
            CancellationToken cancellationToken)
        {
            var country = await _context.Countries
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);

            return Ok(new
            {
                Message = "Database connection is working.",
                ImplementationType = _context.GetType().FullName,
                CountryFound = country is not null,
                Country = country
            });
        }
    }
}

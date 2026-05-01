using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Podcast.Data;
using Podcast.Modals;
using Podcast.Modals.DTO;
using Podcast.Repository.IRepository;

namespace Podcast.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PodcastController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly AppDbContext _context;

        public PodcastController(IUnitOfWork unitOfWork, AppDbContext context)
        {
            _unitOfWork = unitOfWork;
            _context = context;
        }

        //private static readonly List<PodcastModal> podcasts = new()
        //{
        //    new PodcastModal
        //    {
        //        Id= 1,
        //        Title="DotNet Talks",
        //        HostName="Ravi",
        //        Duration=40,
        //    },

        //    new PodcastModal
        //    {
        //        Id= 2,
        //        Title="Tech Bytes",
        //        HostName="Arun",
        //        Duration=30,
        //    },

        //    new PodcastModal
        //    {
        //        Id= 3,
        //        Title="Technology Variants",
        //        HostName="Mani",
        //        Duration=50,
        //    }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<PodcastReadDto>>> GetPodcasts()
        {
            var podcasts = await _context.Podcast.Include(p => p.Episodes).ToListAsync();
            var data = podcasts.Select(p => new PodcastReadDto
            {
                Id = p.Id,
                Title = p.Title,
                Episodes = p.Episodes.Select(e => new EpisodeReadDto
                {
                    Id = e.Id,
                    EpisodeTitle = e.EpisodeTitle,
                    Duration = e.Duration
                }).ToList()
            });

            return Ok(data);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<PodcastReadDto>> GetPodcast(int id)
        {
            var podcast = await _context.Podcast.Include(p => p.Episodes).FirstOrDefaultAsync(p => p.Id == id);

            if (podcast == null)
                return NotFound();

            PodcastReadDto dto = new PodcastReadDto
            {
                Id = podcast.Id,
                Title = podcast.Title
            };

            return Ok(dto);

            //return Ok(podcast);

        }

        [HttpPost]
        public async Task<ActionResult> CreatePodcast(PodcastCreateDto dto)
        {
            //await _context.Podcast.AddAsync(podcast);
            //await _context.SaveChangesAsync();
            
            PodcastModal podcast = new PodcastModal
            {
                Title = dto.Title,
                HostName = dto.HostName,
                Duration = dto.Duration
            };

            await _unitOfWork.Podcast.AddAsync(podcast);
            await _unitOfWork.SaveChangesAsync();
            return Ok(podcast);
        }



        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdatePodcast(int id, PodcastUpdateDto dto)
        {
            var podcast = await _unitOfWork.Podcast.GetById(id);

            if (podcast == null)
                return NotFound();


            podcast.Title = dto.Title;
            podcast.HostName = dto.HostName;
            podcast.Duration = dto.Duration;


            _unitOfWork.Podcast.Update(podcast);
            await _unitOfWork.SaveChangesAsync();

            return Ok(podcast);
        }


        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeletePodcast(int id)
        {
            var podcast = await _unitOfWork.Podcast.GetById(id);

            if (podcast == null)
                return NotFound();

            _unitOfWork.Podcast.Delete(podcast);
            await _unitOfWork.SaveChangesAsync();

            return Ok("Deleted Successfully");
        }


    }
}

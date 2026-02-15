using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Podcast.Data;
using Podcast.Modals;
using Podcast.Repository.IRepository;

namespace Podcast.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PodcastController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public PodcastController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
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
        public async Task<ActionResult<IEnumerable<PodcastModal>>> GetPodcasts()
        {
            var podcasts = await _unitOfWork.Podcast.GetAll();
            return Ok(podcasts);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<PodcastModal>> GetPodcast(int id)
        {
            var podcast = await _unitOfWork.Podcast.GetAll();

            if (podcast == null)
                return NotFound();


            return Ok(podcast);

        }

        [HttpPost]
        public async Task<ActionResult<PodcastModal>> CreatePodcast(PodcastModal podcast)
        {
            //await _context.Podcast.AddAsync(podcast);
            //await _context.SaveChangesAsync();
            await _unitOfWork.Podcast.AddAsync(podcast);
            await _unitOfWork.SaveChangesAsync();
            return Ok(podcast);
        }



        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdatePodcast(int id, PodcastModal updatedPodcast)
        {
            var podcast = await _unitOfWork.Podcast.GetById(id);

            if (podcast == null)
                return NotFound();

            podcast.Title = updatedPodcast.Title;
            podcast.HostName = updatedPodcast.HostName;
            podcast.Duration = updatedPodcast.Duration;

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

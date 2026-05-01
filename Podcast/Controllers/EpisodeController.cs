using Microsoft.AspNetCore.Mvc;
using Podcast.Modals;
using Podcast.Modals.DTO;
using Podcast.Repository.IRepository;

namespace Podcast.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EpisodeController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public EpisodeController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<EpisodeReadDto>>> GetEpisodes()
        {
            var episodes = await _unitOfWork.Episode.GetAll();

            var data = episodes.Select(e => new EpisodeReadDto
            {
                Id = e.Id,
                EpisodeTitle = e.EpisodeTitle,
                Duration = e.Duration,
                PodcastId = e.PodcastId
            });

            return Ok(data);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EpisodeReadDto>> GetEpisode(int id)
        {
            var episode = await _unitOfWork.Episode.GetById(id);

            if (episode == null)
                return NotFound();

            EpisodeReadDto dto = new EpisodeReadDto
            {
                Id = episode.Id,
                EpisodeTitle = episode.EpisodeTitle,
                Duration = episode.Duration,
                PodcastId = episode.PodcastId
            };

            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult> CreateEpisode(EpisodeCreateDto dto)
        {
            EpisodeModal episode = new EpisodeModal
            {
                EpisodeTitle = dto.EpisodeTitle,
                Duration = dto.Duration,
                PodcastId = dto.PodcastId
            };

            await _unitOfWork.Episode.AddAsync(episode);
            await _unitOfWork.SaveChangesAsync();

            return Ok(episode);
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult> UpdateEpisode(int id, EpisodeUpdateDto dto)
        {
            var episode = await _unitOfWork.Episode.GetById(id);

            if (episode == null)
                return NotFound();

            episode.EpisodeTitle = dto.EpisodeTitle;
            episode.Duration = dto.Duration;
            episode.PodcastId = dto.PodcastId;

            _unitOfWork.Episode.Update(episode);
            await _unitOfWork.SaveChangesAsync();

            return Ok(episode);
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> DeleteEpisode(int id)
        {
            var episode = await _unitOfWork.Episode.GetById(id);

            if (episode == null)
                return NotFound();

            _unitOfWork.Episode.Delete(episode);
            await _unitOfWork.SaveChangesAsync();

            return Ok("Deleted Successfully");
        }
    }
}
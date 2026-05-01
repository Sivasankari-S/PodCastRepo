namespace Podcast.Modals.DTO
{
    public class EpisodeCreateDto
    {
        public string EpisodeTitle { get; set; }

        public int Duration { get; set; }

        public int PodcastId { get; set; }
    }
}

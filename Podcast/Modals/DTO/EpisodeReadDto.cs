namespace Podcast.Modals.DTO
{
    public class EpisodeReadDto
    {
        public int Id { get; set; }

        public string EpisodeTitle { get; set; }

        public int Duration { get; set; }

        public int PodcastId { get; set; }
    }
}

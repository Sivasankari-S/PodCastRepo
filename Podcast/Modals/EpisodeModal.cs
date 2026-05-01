namespace Podcast.Modals
{
    public class EpisodeModal
    {
        public int Id { get; set; }

        public string EpisodeTitle { get; set; } = string.Empty;

        public int Duration { get; set; }

        public int PodcastId { get; set; }

        public PodcastModal Podcast { get; set; }
    }
}

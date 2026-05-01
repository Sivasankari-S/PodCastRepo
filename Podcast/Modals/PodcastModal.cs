namespace Podcast.Modals
{
    public class PodcastModal
    {
        public int Id { get; set; }
        public string Title { get; set; }= string.Empty;

        public string HostName { get; set; } = string.Empty;

        public int Duration { get; set; }

        public ICollection<EpisodeModal> Episodes { get; set; } = new List<EpisodeModal>();

    }
}

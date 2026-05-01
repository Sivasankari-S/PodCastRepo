namespace Podcast.Modals.DTO
{
    public class PodcastReadDto
    {
        public int Id { get; set; }

        public string Title { get; set; }
        public List<EpisodeReadDto> Episodes { get; set; }
    }
}

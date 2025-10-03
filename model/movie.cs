using Newtonsoft.Json;

namespace flixdio.model
{
    public class Movie
    {
        public string id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; }
        public int Year { get; set; }
        public string Video { get; set; }
        public string Thumbnail { get; set; }
    }
}

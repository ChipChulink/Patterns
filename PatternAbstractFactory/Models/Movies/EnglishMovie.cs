using PatternAbstractFact.Models.Interfaces;


namespace PatternAbstractFact.Models.Movies
{
    public class EnglishMovie : IMovie
    {
        public string title { get; private set; }

        public EnglishMovie(string title)
        {
            this.title = title;
        }

        public void Play()
        {
            Console.WriteLine($"Playing Movie: {title}");
        }
    }
}

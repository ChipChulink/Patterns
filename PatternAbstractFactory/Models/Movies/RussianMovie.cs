using PatternAbstractFact.Models.Interfaces;


namespace PatternAbstractFact.Models.Movies
{
    public class RussianMovie : IMovie
    {
        public string title { get; private set; }

        public RussianMovie(string title)
        {
            this.title = title;
        }

        public void Play()
        {
            Console.WriteLine($"Воспроизведение фильма: {title}");
        }
    }
}

using PatternAbstractFact.Models.Interfaces;


namespace PatternAbstractFact.Models.Movies
{
    public class GermanMovie : IMovie
    {
        public string title { get; private set; }

        public GermanMovie(string title)
        {
            this.title = title;
        }

        public void Play()
        {
            Console.WriteLine($"Film abspielen: {title} (Deutsche Version)");
        }
    }
}

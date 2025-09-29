using PatternAbstractFact.Factories.Interfaces;
using PatternAbstractFact.Models.Audio;
using PatternAbstractFact.Models.Interfaces;
using PatternAbstractFact.Models.Movies;


namespace PatternAbstractFact.Factories
{
    public class GermanMovieFactory : IMovieFactory
    {
        public IMovie CreateMovie(string title) => new GermanMovie(title);
        public IAudio CreateAudio() => new GermanAudio();
        public ISubtitles CreateSubtitles() => new GermanSubtitles();
        public Language GetLanguage() => Language.German;
    }
}

using PatternAbstractFact.Factories.Interfaces;
using PatternAbstractFact.Models.Audio;
using PatternAbstractFact.Models.Interfaces;
using PatternAbstractFact.Models.Movies;


namespace PatternAbstractFact.Factories
{
    public class RussianMovieFactory : IMovieFactory
    {
        public IMovie CreateMovie(string title) => new RussianMovie(title);
        public IAudio CreateAudio() => new RussianAudio();
        public ISubtitles CreateSubtitles() => new RussianSubtitles();
        public Language GetLanguage() => Language.Russian;
    }
}

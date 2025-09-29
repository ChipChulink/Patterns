using PatternAbstractFact.Models.Interfaces;

namespace PatternAbstractFact.Factories.Interfaces
{
    public interface IMovieFactory
    {
        IMovie CreateMovie(string title);
        IAudio CreateAudio();
        ISubtitles CreateSubtitles();
        Language GetLanguage();
    }
}

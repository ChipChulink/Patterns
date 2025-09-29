using PatternAbstractFact.Factories.Interfaces;
using PatternAbstractFact.Models.Audio;
using PatternAbstractFact.Models.Interfaces;
using PatternAbstractFact.Models.Movies;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatternAbstractFact.Factories
{
    public class EnglishMovieFactory : IMovieFactory
    {
        public IMovie CreateMovie(string title) => new EnglishMovie(title);
        public IAudio CreateAudio() => new EnglishAudio();
        public ISubtitles CreateSubtitles() => new EnglishSubtitles();
        public Language GetLanguage() => Language.English;
    }
}

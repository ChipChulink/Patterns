using PatternAbstractFact.Factories.Interfaces;
using PatternAbstractFact.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatternAbstractFact.Service
{
    public class MoviePackage
    {
        public IMovie movie { get; private set; }
        public IAudio audio { get; private set; }
        public ISubtitles subtitles { get; private set; }
        public Language language { get; private set; }

        public MoviePackage(IMovieFactory factory, string title)
        {
            movie = factory.CreateMovie(title);
            audio = factory.CreateAudio();
            subtitles = factory.CreateSubtitles();
            language = factory.GetLanguage();
        }

        public void Play()
        {
            Console.WriteLine($"\n--Now playing in {language}--");
            movie.Play();
            audio.PlayAudio();
            subtitles.DisplaySubtitles();
        }

        public void ChangeLanguage(MovieRentSystem system, Language newLanguage)
        {
            MoviePackage newPackage = system.RentMovie(movie.title, newLanguage);
            if (newPackage == null) return;

            movie = newPackage.movie;
            audio = newPackage.audio;
            subtitles = newPackage.subtitles;
            language = newPackage.language;
            Console.WriteLine($"\nLanguage changed to {newLanguage}");
        }
    }
}

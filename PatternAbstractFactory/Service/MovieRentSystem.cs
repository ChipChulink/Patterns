using PatternAbstractFact.Factories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatternAbstractFact.Service
{
    public class MovieRentSystem
    {
        private Dictionary<Language, IMovieFactory> factories;

        public MovieRentSystem()
        {
            factories = new Dictionary<Language, IMovieFactory>();


        }

        public void RegisterFactory(Language language, IMovieFactory factory)
        {
            factories[language] = factory;
        }

        public MoviePackage RentMovie(string title, Language language)
        {
            if (!factories.ContainsKey(language))
            {
                Console.WriteLine($"Language '{language}' is not supported");
                return null;
            }

            var factory = factories[language];
            return new MoviePackage(factory, title);
        }

        public List<Language> GetAvailableLanguages()
        {
            return factories.Keys.ToList();
        }
    }
}
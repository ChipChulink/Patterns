using PatternAbstractFact.Factories;
using PatternAbstractFact.Models.Interfaces;
using PatternAbstractFact.Service;

public class Program
{
    public static void Main(string[] args)
    {
        MovieRentSystem rentSystem = new MovieRentSystem();

        rentSystem.RegisterFactory(Language.Russian, new RussianMovieFactory());
        rentSystem.RegisterFactory(Language.German, new GermanMovieFactory());

        MoviePackage spiderMovie = rentSystem.RentMovie("Spider-Man", Language.Russian);

        spiderMovie.Play();
        spiderMovie.ChangeLanguage(rentSystem, Language.German);
        spiderMovie.Play();
    }
}

public enum Language {
    English,
    Russian,
    German,
    French
}





























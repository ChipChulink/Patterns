using PatternAbstractFact.Models.Interfaces;


namespace PatternAbstractFact.Models.Audio
{
    public class EnglishSubtitles : ISubtitles
    {
        public Language language => Language.English;

        public void DisplaySubtitles()
        {
            Console.WriteLine("Displaying English subtitles");
        }
    }
}

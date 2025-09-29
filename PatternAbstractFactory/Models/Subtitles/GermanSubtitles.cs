using PatternAbstractFact.Models.Interfaces;


namespace PatternAbstractFact.Models.Audio
{
    public class GermanSubtitles : ISubtitles
    {
        public Language language => Language.German;

        public void DisplaySubtitles()
        {
            Console.WriteLine("Deutsche Untertitel werden angezeigt");
        }
    }
}

using PatternAbstractFact.Models.Interfaces;


namespace PatternAbstractFact.Models.Audio
{
    public class RussianSubtitles : ISubtitles
    {
        public Language language => Language.Russian;

        public void DisplaySubtitles()
        {
            Console.WriteLine("Отображение русских субтитров");
        }
    }
}

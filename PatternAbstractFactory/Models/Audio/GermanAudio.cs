using PatternAbstractFact.Models.Interfaces;


namespace PatternAbstractFact.Models.Audio
{
    public class GermanAudio : IAudio
    {
        public Language language => Language.German;

        public void PlayAudio()
        {
            Console.WriteLine("Deutsche Tonspur wird abgespielt");
        }
    }
}

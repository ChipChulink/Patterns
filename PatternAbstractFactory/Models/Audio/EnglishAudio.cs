using PatternAbstractFact.Models.Interfaces;


namespace PatternAbstractFact.Models.Audio
{
    public class EnglishAudio : IAudio
    {
        public Language language => Language.English;

        public void PlayAudio()
        {
            Console.WriteLine("Playing English audio");
        }
    }
}

using PatternAbstractFact.Models.Interfaces;


namespace PatternAbstractFact.Models.Audio
{
    public class RussianAudio : IAudio
    {
        public Language language => Language.Russian;

        public void PlayAudio()
        {
            Console.WriteLine("Воспроизведение русской звуковой дорожки");
        }
    }
}

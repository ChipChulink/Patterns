using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PatternAbstractFact.Models.Interfaces
{
    public interface IAudio
    {
        Language language { get; }
        void PlayAudio();
    }
}

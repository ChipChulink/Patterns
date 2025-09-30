using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod.Shapes
{
    public interface IShape : ICloneable
    {
        string name { get; }
        int cellCount { get; }
        public void Show();

        public IShape Clone();
    }
}

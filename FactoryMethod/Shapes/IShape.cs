using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod.Shapes
{
    public interface IShape : ICloneable
    {
        string name { get; set; }
        int cellCount { get; set; }
        public void Show();

        public IShape Clone();
    }
}

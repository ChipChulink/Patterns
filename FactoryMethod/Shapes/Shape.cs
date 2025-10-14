using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod.Shapes
{
    public abstract class Shape : IShape
    {
        public string name { get; set; }

        public int cellCount { get; set; }


        public abstract IShape Clone();

        public void Show()
        {
            Console.WriteLine($"Shape - {name}, cells - {cellCount}");
        }
        object ICloneable.Clone() => Clone();

    }
}

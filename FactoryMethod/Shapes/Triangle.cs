using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod.Shapes
{
    public class Triangle : Shape
    {
        public override string name => "Triangle";

        public override int cellCount => 2;

        public override IShape Clone()
        {
            return new Triangle();
        }
    }
}

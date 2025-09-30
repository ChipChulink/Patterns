using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod.Shapes
{
    public class Square : Shape
    {
        public override string name => "Square";

        public override int cellCount => 1;

        public override IShape Clone()
        {
            return new Square();
        }
    }
}

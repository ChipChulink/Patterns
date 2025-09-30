using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod.Shapes
{
    public class SuperTriangle : Shape
    {
        public override string name => "SuperTriangle";

        public override int cellCount => 8;

        public override IShape Clone()
        {
            return new SuperTriangle();
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod.Shapes
{
    public class SuperSquare : Square
    {
        public override string name => "SuperSquare";

        public override int cellCount => 16;

        public override IShape Clone()
        {
            return new SuperSquare();
        }
    }
}

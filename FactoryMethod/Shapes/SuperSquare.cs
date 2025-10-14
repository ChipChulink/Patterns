using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod.Shapes
{
    public class SuperSquare : Square
    {
        public SuperSquare()
        {
            name = "SuperSquare";
            cellCount = 16;
        }

        public override IShape Clone()
        {
            return new SuperSquare() {
                name = this.name,
                cellCount = this.cellCount
            };
        }
    }
}

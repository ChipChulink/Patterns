using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod.Shapes
{
    public class SuperTriangle : Shape
    {
        public SuperTriangle() {
            name = "SuperTriangle";
            cellCount = 8;
        }

        public override IShape Clone()
        {
            return new SuperTriangle()
            {
                name = this.name,
                cellCount = this.cellCount,
            };
        }
    }
}

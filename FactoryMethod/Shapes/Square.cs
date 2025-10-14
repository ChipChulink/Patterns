using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod.Shapes
{
    public class Square : Shape
    {
        public Square() {
            name = "Square";
            cellCount = 4;
        }

        public override IShape Clone()
        {
            return new Square()
            {
                name = this.name,
                cellCount = this.cellCount,
            };
        }
    }
}

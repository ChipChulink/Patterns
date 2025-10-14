using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod.Shapes
{
    public class Triangle : Shape
    {
        public Triangle() {
            name = "Triangle";
            cellCount = 1;
        }
        public override IShape Clone()
        {
            return new Triangle()
            {
                name = name,
                cellCount = cellCount
            };
        }
    }
}

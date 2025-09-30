using FactoryMethod.Shapes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod.Factories
{
    public class SuperShapeFactory : IShapeFactory
    {
        private Random random = new();
        private List<IShape> shapes = new List<IShape>{ new SuperSquare(), new SuperTriangle()};

        public IShape CreateRandomShape()
        {
            return shapes[random.Next(shapes.Count)];
        }

    }
}

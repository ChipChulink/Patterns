using FactoryMethod.Shapes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod.Factories
{
    public class ShapeFactory : IShapeFactory
    {
        private Random random = new();
        private List<IShape> shapes = new List<IShape>{ new Square(), new Triangle()};

        public IShape CreateRandomShape()
        {
            return shapes[random.Next(shapes.Count)];
        }

    }
}

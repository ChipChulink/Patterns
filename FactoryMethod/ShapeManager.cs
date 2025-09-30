using FactoryMethod.Factories;
using FactoryMethod.Shapes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactoryMethod
{
    public class ShapeManager
    {
        private IShape currentShape;
        private Random random = new();

        public IShape CreateRandomShape()
        {
            SuperShapeFactory superFactory = new SuperShapeFactory();
            ShapeFactory shapeFactory = new ShapeFactory();

            currentShape = random.Next(100) < 90 ? shapeFactory.CreateRandomShape() : superFactory.CreateRandomShape(); 
            return currentShape;
        }

        public IShape CloneShape(IShape shape)
        {
            return shape.Clone();
        }
    }
}

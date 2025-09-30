using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FactoryMethod.Shapes;

namespace FactoryMethod.Factories
{
    public interface IShapeFactory
    {
        public IShape CreateRandomShape();
    }
}

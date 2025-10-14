using FactoryMethod;
using FactoryMethod.Shapes;

public class Program
{
    public static void Main(string[] args)
    {
        ShapeManager shapeManager = new ShapeManager();

        
        IShape shape = shapeManager.CreateRandomShape();
        shape.Show();

        shape.cellCount += 1;

        IShape shapeClone = shape.Clone();
        shapeClone.Show();
    }
}
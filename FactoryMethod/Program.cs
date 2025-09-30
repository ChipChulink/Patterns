using FactoryMethod;
using FactoryMethod.Shapes;

public class Program
{
    public static void Main(string[] args)
    {
        ShapeManager shapeManager = new ShapeManager();

        IShape shape = shapeManager.CreateRandomShape();
        shape.Show();


        IShape shapeClone = shape.Clone();
        shapeClone.Show();

        
    }
}
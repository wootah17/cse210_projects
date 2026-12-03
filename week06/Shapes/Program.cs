using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello World! This is the Shapes Project.");

        List<Shape> shapes = new List<Shape>();

        Square s1 = new Square("Pink", 4);
        shapes.Add(s1);

        Rectangle s2 = new Rectangle("Yellow", 6, 7);
        shapes.Add(s2);

        Circle s3 = new Circle("Brown", 8);
        shapes.Add(s3);

        foreach(Shape s in shapes)
        {
            string color = s.GetColor();
            double area = s.GetArea();

            Console.WriteLine($"The {color} shape has an area of {area}.");
        }
    }
}
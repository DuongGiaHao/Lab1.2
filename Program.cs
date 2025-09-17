using System;

namespace Lab1._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Test Triangle
            var triangle = new Triangle(3, 4); // base=3, height=4
            Console.WriteLine($"Triangle area: {triangle.Area()}");

            // Test Circle
            var circle = new Circle(5); // radius=5
            Console.WriteLine($"Circle area: {circle.Area()}");

            // Test Rectangle
            var rectangle = new Rectangle(6, 7); // width=6, height=7
            Console.WriteLine($"Rectangle area: {rectangle.Area()}");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Circle : Shape, IDrawable
    {
        public void Draw()
        {
            Console.WriteLine("Drawing a circle");
            Console.WriteLine("   ***   ");
            Console.WriteLine(" *     * ");
            Console.WriteLine(" *     * ");
            Console.WriteLine("   ***   ");
        }
        public override double Area()
        {
            Console.WriteLine("Enter the radius of the circle:");
            double radius = double.Parse(Console.ReadLine());
            return Math.PI * radius * radius;
        }
    }
}

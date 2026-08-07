using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Rectangle : Shape, IDrawable
    {
        public void Draw()
        {
            Console.WriteLine("Drawing a rectangle");
            Console.WriteLine(" +---------+ ");
            Console.WriteLine(" |         | ");
            Console.WriteLine(" |         | ");
            Console.WriteLine(" +---------+ ");
        }
        public override double Area()
        {
            Console.WriteLine("Enter the length of the rectangle:");
            double length = double.Parse(Console.ReadLine());
            Console.WriteLine("Enter the width of the rectangle:");
            double width = double.Parse(Console.ReadLine());
            return length * width;
        }


        }
}
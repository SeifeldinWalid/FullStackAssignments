using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal abstract class Shape
    {
        public abstract double Area();
        public void Describe()
        {
            Console.WriteLine($"Shape: {Area() }");
        }
    }
}

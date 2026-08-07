using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Shape[] s = new Shape[3];
            s[0] = new Circle();
            s[1] = new Rectangle();
            s[2] = new Rectangle();
            foreach (Shape currentShape in s)
            {
                currentShape.Describe();

                if (currentShape is IDrawable d)
                {
                    d.Draw();
                }
            
            }

        }
    }
}

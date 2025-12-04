using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_1
{
    public class Rectangle
    {
        public double Length { get; set; }
        public double Width { get; set; }

        // Expression-bodied properties
        public double Area => Length * Width;

        // Expression-bodied method
        public double Perimeter() => 2 * (Length + Width);

        public Rectangle(double length, double width)
        {
            Length = length;
            Width = width;
        }
    }
}
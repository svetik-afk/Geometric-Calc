using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryCalc.Classes
{
    public class Rectangle
    {
        private double length;
        private double width;

        public Rectangle(double length, double width)
        {
            if (length <= 0 || width <= 0)
                throw new ArgumentException("Длина и ширина должны быть положительными числами");

            this.length = length;
            this.width = width;
        }

        // 1 коммит на ветке: периметр прямоугольника
        public double CalculatePerimeter()
        {
            return 2 * (length + width);
        }

        // 2 коммит на ветке: площадь прямоугольника
        public double CalculateArea()
        {
            return length * width;
        }
    }
}

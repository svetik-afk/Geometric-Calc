using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeometryCalc.Classes
{
    public class Circle
    {
        private double radius;

        public Circle(double radius)
        {
            if (radius <= 0)
                throw new ArgumentException("Радиус должен быть положительным числом");

            this.radius = radius;
        }

        // 1 коммит: длина окружности
        public double CalculateCircumference()
        {
            return 2 * Math.PI * radius;
        }

        // 2 коммит: площадь круга
        public double CalculateArea()
        {
            return Math.PI * radius * radius;
        }

        // 3 коммит: объем шара
        public double CalculateSphereVolume()
        {
            return (4.0 / 3.0) * Math.PI * Math.Pow(radius, 3);
        }


    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GeometryCalc.Classes;

namespace GeometryCalc
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите радиус круга: ");
            double radius = Convert.ToDouble(Console.ReadLine());

            Circle circle = new Circle(radius);
            Console.WriteLine($"Длина окружности: {circle.CalculateCircumference():F2}");
            Console.WriteLine($"Площадь круга: {circle.CalculateArea():F2}");
            Console.WriteLine($"Объем шара: {circle.CalculateSphereVolume():F2}");
        }
    }
}

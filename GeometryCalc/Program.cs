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
            Console.Write("Введите длину прямоугольника: ");
            double length = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введите ширину прямоугольника: ");
            double width = Convert.ToDouble(Console.ReadLine());

            Rectangle rectangle = new Rectangle(length, width);
            Console.WriteLine($"Периметр прямоугольника: {rectangle.CalculatePerimeter():F2}");
            Console.WriteLine($"Площадь прямоугольника: {rectangle.CalculateArea():F2}");
        }
    }
}

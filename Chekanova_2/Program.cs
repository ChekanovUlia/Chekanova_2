using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Chekanova_2
{

    class Point
    {
        public double X { get; set; }
        public double Y { get; set; }

        public Point(double x, double y)
        {
            X = x;
            Y = y;
        }

        public virtual void Show()
        {
            Console.WriteLine($"Точка: X={X}, Y={Y}");
        }

        public virtual void Draw()
        {
            Console.WriteLine("рисуем точку");
        }
    }

    class ColoredPoint : Point
    {
        public string Color { get; set; }

        public ColoredPoint(double x, double y, string color) : base(x, y)
        {
            Color = color;
        }

        public override void Show()
        {
            Console.WriteLine($"Цветная точка: X={X}, Y={Y}, Цвет={Color}");
        }

        public override void Draw()
        {
            Console.WriteLine($"Рисуем точку");
        }
    }

    class ThreeDPoint : Point
    {
        public double Z { get; set; }

        public ThreeDPoint(double x, double y, double Z) : base(x, y)
        {
            Z = Z;
        }

        public override void Show()
        {
            Console.WriteLine($"Трехмерная точка: X={X}, Y={Y}, Z={Z}");
        }

        public override void Draw()
        {
            Console.WriteLine($"Координаты точки {X}, {Y}, {Z}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Point> points = new List<Point>();
            points.Add(new Point(1, 2));
            points.Add(new ColoredPoint(3, 4, "Красный"));
            points.Add(new ThreeDPoint(5, 6, 7));

            foreach (Point p in points)
            {
                p.Show();
                p.Draw();
                Console.WriteLine();
                Console.ReadKey();
            }
        }

    }
}
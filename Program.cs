using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace cs_homework10
{
    public interface IFigure
    {
        void MoveHorizontal(double dx);
        void MoveVertical(double dy);
        void ChangeColor(string newColor);
        void PrintInfo();
    }

    public abstract class Figure : IFigure
    {
        public string Color { get; protected set; }
        public bool IsVisible { get; protected set; }
        public double X { get; protected set; }
        public double Y { get; protected set; }

        protected Figure()
        {
            Color = "Чёрный";
            IsVisible = true;
            X = 0;
            Y = 0;
        }

        protected Figure(string color, bool isVisible, double x, double y)
        {
            Color = color;
            IsVisible = isVisible;
            X = x;
            Y = y;
        }

        public void MoveHorizontal(double dx)
        {
            X += dx;
        }

        public void MoveVertical(double dy)
        {
            Y += dy;
        }

        public void Move(double dx, double dy)
        {
            MoveHorizontal(dx);
            MoveVertical(dy);
        }

        public void Move(double step)
        {
            MoveHorizontal(step);
            MoveVertical(step);
        }

        public void ChangeColor(string newColor)
        {
            Color = newColor;
        }

        public string GetVisibilityStatus()
        {
            return IsVisible ? "Видимая" : "Невидимая";
        }

        public void SetVisibility(bool visible)
        {
            IsVisible = visible;
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine($"Цвет: {Color} Состояние: {GetVisibilityStatus()}  Координаты: ({X}; {Y})");
        }
    }

    public class Point : Figure
    {
        public Point(string color, bool isVisible, double x, double y)
            : base(color, isVisible, x, y)
        {
        }

        public override void PrintInfo()
        {
            Console.Write("[Точка] ");
            base.PrintInfo();
        }
    }

    public class Circle : Point
    {
        public double Radius { get; set; }

        public Circle(string color, bool isVisible, double x, double y, double radius)
            : base(color, isVisible, x, y)
        {
            Radius = radius;
        }

        public double CalculateArea()
        {
            return Math.PI * Radius * Radius;
        }

        public override void PrintInfo()
        {
            Console.WriteLine($"[Окружность] Цвет: {Color} Состояние: {GetVisibilityStatus()} Центр: ({X}; {Y}) Радиус: {Radius} Площадь: {CalculateArea():F2}");
        }
    }

    public class Rectangle : Point
    {
        public double Width { get; set; }
        public double Height { get; set; }

        public Rectangle(string color, bool isVisible, double x, double y, double width, double height)
            : base(color, isVisible, x, y)
        {
            Width = width;
            Height = height;
        }

        public double CalculateArea()
        {
            return Width * Height;
        }

        public override void PrintInfo()
        {
            Console.WriteLine($"[Прямоугольник] Цвет: {Color} Состояние: {GetVisibilityStatus()} Позиция: ({X}; {Y}) Размер: {Width}x{Height} Площадь: {CalculateArea():F2}");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Point point = new Point("Красный", true, 1, 2);
            Circle circle = new Circle("Синий", true, 0, 0, 5);
            Rectangle rectangle = new Rectangle("Зелёный", false, 3, 4, 6, 8);

            Figure[] figures = { point, circle, rectangle };

            Console.WriteLine("Исходное состояние:");
            foreach (Figure fig in figures)
            {
                fig.PrintInfo();
            }

            point.MoveHorizontal(4);
            point.MoveVertical(-1);
            point.ChangeColor("Белый");

            circle.Move(2, 3);
            circle.ChangeColor("Жёлтый");

            rectangle.Move(5);
            rectangle.SetVisibility(true);
            rectangle.ChangeColor("Фиолетовый");

            Console.WriteLine("\nПосле изменений:");
            foreach (Figure fig in figures)
            {
                fig.PrintInfo();
            }

            Console.ReadLine();
        }
    }
}

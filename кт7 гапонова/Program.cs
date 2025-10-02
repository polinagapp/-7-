using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace кт7_гапонова
{
    internal class Program
    {
        static void Main(string[] args)
        { //1 уровень
            Console.WriteLine("УРОВЕНЬ 1: БАЗОВЫЕ ЗАДАНИЯ");

            //точка на плоскости
            Console.WriteLine("\n1. точки на плоскости:");

            // создаем две точки
            Point point1 = new Point(3, 2);
            Point point2 = new Point(2, 1);

            //выводим их координаты
            Console.Write("точка 1: ");
            point1.PrintCoordinates();

            Console.Write("точка 2: ");
            point2.PrintCoordinates();

            //выводим расстояние
            Console.WriteLine($"расстояние по X: {point2.X - point1.X}");
            Console.WriteLine($"расстояние по Y: {point2.Y - point1.Y}");

            // 2. прямоугольник
            Console.WriteLine("\n2. прямоугольник:");

            //создаем прямоугольник
            Rectangle rectangle = new Rectangle(5, 2);

            //выводим площадь и периметр
            Console.WriteLine($"прямоугольник: ширина={rectangle.Width}, высота={rectangle.Height}");
            Console.WriteLine($"площадь: {rectangle.CalculateArea()}");
            Console.WriteLine($"периметр: {rectangle.CalculatePerimeter()}");

            // 3.книга
            Console.WriteLine("\n3.книга:");

            // создаем книгу
            Book book = new Book("война и мир", "Лев Толстой", 1869);

            //выводим информацию о книге
            book.PrintBookInfo();
            //уровень 2.
            Console.WriteLine("УРОВЕНЬ 2: СРЕДНИЕ ЗАДАНИЯ");

            // 4. комплексные числа
            Console.WriteLine("\n4. комплексные числа:");

            // создаем два комплексных числа
            ComplexNumber num1 = new ComplexNumber(2, 3); // 2 + 3i
            ComplexNumber num2 = new ComplexNumber(1, 4); // 1 + 4i

            Console.WriteLine($"число 1: {num1}");
            Console.WriteLine($"число 2: {num2}");

            // выполняем операции
            ComplexNumber sum = num1.Add(num2);
            ComplexNumber difference = num1.Subtract(num2);
            ComplexNumber product = num1.Multiply(num2);

            Console.WriteLine($"Сложение: {num1} + {num2} = {sum}");
            Console.WriteLine($"Вычитание: {num1} - {num2} = {difference}");
            Console.WriteLine($"Умножение: {num1} * {num2} = {product}");

            // 5. цвет RGB
            Console.WriteLine("\n5. Цвет RGB:");

            // создаем рандом цвета
            Color red = new Color(255, 0, 0);     // красный
            Color green = new Color(0, 255, 0);   // зеленый
            Color blue = new Color(0, 0, 255);    // синий
            Color purple = new Color(128, 0, 128); // фиолетовый

            Console.WriteLine("цвета:");
            Console.WriteLine($"красный: {red.ToHex()}");
            Console.WriteLine($"зеленый: {green.ToHex()}");
            Console.WriteLine($"синий: {blue.ToHex()}");
            Console.WriteLine($"фиолетовый: {purple.ToHex()}");

            // RGB значения
            Console.WriteLine("\nRGB значения:");
            red.PrintRGB();
            green.PrintRGB();

            // 6. дата
            Console.WriteLine("\n6. дата и високосные годы:");

            //несколько дат с разными годами
            SimpleDate date1 = new SimpleDate(15, 2, 2021);
            SimpleDate date2 = new SimpleDate(15, 2, 2025);
            SimpleDate date3 = new SimpleDate(15, 2, 2000);
            SimpleDate date4 = new SimpleDate(15, 2, 1996);

            // какие годы високосные
            Console.WriteLine($"{date1} - високосный: {date1.IsLeapYear()}");
            Console.WriteLine($"{date2} - високосный: {date2.IsLeapYear()}");
            Console.WriteLine($"{date3} - високосный: {date3.IsLeapYear()}");
            Console.WriteLine($"{date4} - високосный: {date4.IsLeapYear()}");

            //уровень 3
            Console.WriteLine("УРОВЕНЬ 3: ПРОДВИНУТЫЕ ЗАДАНИЯ");

            // 7. вектор в 2D
            Console.WriteLine("\n7. вектор в 2D:");

            Vector2D vector = new Vector2D(3, 4);
            Vector2D vector2 = new Vector2D(1, 2);

            Console.WriteLine($"вектор 1: {vector}");
            Console.WriteLine($"вектор 2: {vector2}");
            Console.WriteLine($"длина вектора 1: {vector.Length():F2}");
            Console.WriteLine($"нормализованный вектор 1: {vector.Normalize()}");
            Console.WriteLine($"скалярное произведение: {vector.Dot(vector2)}");

            // 8. деньги
            Console.WriteLine("\n8. деньги:");

            Money money1 = new Money(5, 96);
            Money money2 = new Money(3, 150); // 150 копеек автоматически станут 4 рублями 50 копейками
            Money money3 = new Money(7, 23);

            Console.WriteLine($"деньги 1: {money1}");
            Console.WriteLine($"деньги 2: {money2} (автоматическая нормализация)");
            Console.WriteLine($"деньги 3: {money3}");
            Console.WriteLine($"сумма 1 + 2: {money1.Add(money2)}");
            Console.WriteLine($"разница 1 - 3: {money1.Subtract(money3)}");
            Console.WriteLine($"деньги 1 > деньги 3: {money1.IsGreaterThan(money3)}");
            Console.WriteLine($"деньги 3 < деньги 2: {money3.IsLessThan(money2)}");

            // 9. треугольник
            Console.WriteLine("\n9. треугольник:");

            Point pointA = new Point(0, 0);
            Point pointB = new Point(4, 0);
            Point pointC = new Point(0, 3);

            Triangle triangle = new Triangle(pointA, pointB, pointC);

            var sides = triangle.GetSideLengths();
            Console.WriteLine($"Вершины: A{pointA}, B{pointB}, C{pointC}");
            Console.WriteLine($"Стороны: AB={sides.ab:F2}, BC={sides.bc:F2}, CA={sides.ca:F2}");
            Console.WriteLine($"Периметр: {triangle.GetPerimeter():F2}");
            Console.WriteLine($"Площадь: {triangle.GetArea():F2}");
            //показать число с 2 знаками после запятой

            // 10. 3D-геометрия
            Console.WriteLine("\n10. 3D-геометрия:");

            Point3D point3D1 = new Point3D(1, 2, 3);
            Point3D point3D2 = new Point3D(4, 6, 8);
            Point3D point3D3 = new Point3D(0, 0, 0);

            Console.WriteLine($"Точка 1: {point3D1}");
            Console.WriteLine($"Точка 2: {point3D2}");
            Console.WriteLine($"Точка 3: {point3D3}");
            Console.WriteLine($"Расстояние 1-2: {point3D1.DistanceTo(point3D2):F2}");
            Console.WriteLine($"Расстояние 1-3: {point3D1.DistanceTo(point3D3):F2}");

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
    //уровень 1. базовые задания
    //1. точка на плоскости
    public struct Point
    {
        public int X;
        public int Y;
        //конструктор для создания точки
        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }

        //2.вывод координат
        public void PrintCoordinates()
        {
            Console.WriteLine($"координаты: X={X}, Y={Y}");
        }
    }
    // 2. прямоугольник
    public struct Rectangle
    {
        public int Width;  //ширина
        public int Height; //высота

        public Rectangle(int width, int height)
        {
            Width = width;
            Height = height;
        }

        // площадь прямоугольника : a на b
        public int CalculateArea()
        {
            return Width * Height;
        }

        // периметр : сложить и домножить на 2
        public int CalculatePerimeter()
        {
            return 2 * (Width + Height);
        }
    }
    // 3.книга
    public struct Book
    {
        public string Title;
        public string Author;
        public int Year;

        public Book(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
        }

        //вывод информации о книге
        public void PrintBookInfo()
        {
            Console.WriteLine($"{Title} — {Author} ({Year})");
        }
    }
    // уровень 2. средние задания
    //4.комплексное число
    public struct ComplexNumber
    {
        public double Real; //действительная часть числа
        public double Imag; //часть числа (с i)
        public ComplexNumber(double real, double imag)
        {
            Real = real;
            Imag = imag;
        }
        //сложение двух комплексных чисел
        public ComplexNumber Add(ComplexNumber other)
        {
            //метод позволяет складывать одно комплексное число с другим.
            //и возвращает результат в виде нового комплексного числа.
            //складываем действительные и другие части отдельно
            double newReal = Real + other.Real;
            double newImag = Imag + other.Imag;
            return new ComplexNumber(newReal, newImag);
        }

        //вычитание комплексных чисел
        public ComplexNumber Subtract(ComplexNumber other)
        {
            //вычитаем также отдельно
            double newReal = Real - other.Real;
            double newImag = Imag - other.Imag;
            return new ComplexNumber(newReal, newImag);
        }

        // умножение комплексных чисел
        public ComplexNumber Multiply(ComplexNumber other)
        {
            //формула: (a+bi) * (c+di) = (a*c - b*d) + (a*d + b*c)i
            double newReal = Real * other.Real - Imag * other.Imag;
            double newImag = Real * other.Imag + Imag * other.Real;
            return new ComplexNumber(newReal, newImag);
        }

        //вывод комплексного числа
        public override string ToString()
        {
            return $"{Real} + {Imag}i";
        }
    }
    //5. цвет RGB
    public struct Color
    {
        public byte R; // красный цвет
        public byte G; // зеленый цвет
        public byte B; // синий цвет

        public Color(byte r, byte g, byte b)
        {
            R = r;
            G = g;
            B = b;
        }
        public string ToHex()
        {
            //вывести число в 16-ричном формате, 2 символа
            return $"#{R:X2}{G:X2}{B:X2}";
        }
        //вывод RGB значений
        public void PrintRGB()
        {
            Console.WriteLine($"RGB: ({R}, {G}, {B})");
        }
    }
    // 6.дата
    public struct SimpleDate
    {
        public int Day;
        public int Month;
        public int Year;

        public SimpleDate(int day, int month, int year)
        {
            Day = day;
            Month = month;
            Year = year;
        }

        // проверка, является ли год високосным
        public bool IsLeapYear()
        {
            // год високосный если:
            //делится на 4 И не делится на 100, ЛИБО
            //делится на 400
            if (Year % 400 == 0)
                return true;
            if (Year % 100 == 0)
                return false;
            if (Year % 4 == 0)
                return true;
            return false;
        }

        // вывод даты
        public override string ToString()
        {
            return $"{Day:00}.{Month:00}.{Year}";
        }
    }
    // уровень 3. продвинутые задания
    // 7. вектор в 2D
    public struct Vector2D
    {
        public double X;
        public double Y;

        public Vector2D(double x, double y)
        {
            X = x;
            Y = y;
        }

        // длина вектора (расстояние от начала координат до точки)
        public double Length()
        {
            // теорема Пифагора. квадрат длины = X^2 + Y^2
            return Math.Sqrt(X * X + Y * Y);
        }

        //делаем длину вектора равной 1
        public Vector2D Normalize()
        {
            double length = Length();

            // нельзя делить на ноль
            // проверяем длину
            if (length == 0)
                return new Vector2D(0, 0);

            //делим каждую координату на длину
            return new Vector2D(X / length, Y / length);
        }

        // скалярное произведение двух векторов
        public double Dot(Vector2D other)
        {
            // умножаем координаты и складываем
            return X * other.X + Y * other.Y;
        }

        // вывод вектора
        public override string ToString()
        {
            return $"({X}, {Y})";
        }
    }

    // 8. деньги
    public struct Money
    {
        public int Rubles;
        public int Kopecks; // копейки типа

        public Money(int rubles, int kopecks)
        {
            Rubles = rubles;
            Kopecks = kopecks;
            Normalize(); // убеждаемся ,что копейки в верном диапазоне (0-99)
        }

        //если копеек >= 100
        private void Normalize()
        {
            if (Kopecks >= 100)
            {
                // делаем каждые 100 копеек в 1 рубль
                Rubles += Kopecks / 100;
                Kopecks = Kopecks % 100;
            }

            //отрицательные копейки
            if (Kopecks < 0 && Rubles > 0)
            {
                Rubles -= 1;
                Kopecks += 100;
            }
        }

        // сложение сумм
        public Money Add(Money other)
        {
            int totalRubles = Rubles + other.Rubles;
            int totalKopecks = Kopecks + other.Kopecks;
            return new Money(totalRubles, totalKopecks);
        }

        // вычитание
        public Money Subtract(Money other)
        {
            int totalRubles = Rubles - other.Rubles;
            int totalKopecks = Kopecks - other.Kopecks;
            return new Money(totalRubles, totalKopecks);
        }

        // теперь проверка,  сумма больше ли другой
        public bool IsGreaterThan(Money other)
        {
            // переводим все в копейки для сравнения
            int thisTotal = Rubles * 100 + Kopecks;
            int otherTotal = other.Rubles * 100 + other.Kopecks;
            return thisTotal > otherTotal;
        }

        // проверка
        public bool IsLessThan(Money other)
        {
            int thisTotal = Rubles * 100 + Kopecks;
            int otherTotal = other.Rubles * 100 + other.Kopecks;
            return thisTotal < otherTotal;
        }

        // вывод денег
        public override string ToString()
        {
            return $"{Rubles} руб. {Kopecks:00} коп.";
        }
    }

    // 9. треугольник
    public struct Triangle
    {
        public Point A; // треугольник ABC
        public Point B;
        public Point C;

        public Triangle(Point a, Point b, Point c)
        {
            A = a;
            B = b;
            C = c;
        }

        // вычисление длин всех 3 сторон
        public (double ab, double bc, double ca) GetSideLengths()
        {
            double sideAB = Distance(A, B); // AB
            double sideBC = Distance(B, C); // BC
            double sideCA = Distance(C, A); // CA

            return (sideAB, sideBC, sideCA);
        }

        // метод для вычисления расстояния между двумя точками
        private double Distance(Point p1, Point p2)
        {
            double dx = p1.X - p2.X;
            double dy = p1.Y - p2.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        // периметр
        public double GetPerimeter()
        {
            var sides = GetSideLengths();
            return sides.ab + sides.bc + sides.ca;
        }

        // площадь по формуле Герона
        public double GetArea()
        {
            var sides = GetSideLengths();
            double p = GetPerimeter() / 2; // полупериметр

            // Формула Герона = корень(p(p-a)(p-b)(p-c))
            return Math.Sqrt(p * (p - sides.ab) * (p - sides.bc) * (p - sides.ca));
        }
    }

    // 10. 3D-точка
    public struct Point3D
    {
        public double X;
        public double Y;
        public double Z;

        public Point3D(double x, double y, double z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        // вычисление расстояния между двумя точками
        public double DistanceTo(Point3D other)
        {
            double dx = X - other.X;
            double dy = Y - other.Y;
            double dz = Z - other.Z;

            // 3D-версия теоремы Пифагора
            return Math.Sqrt(dx * dx + dy * dy + dz * dz);
        }

        //вывод 3D-точки
        public override string ToString()
        {
            return $"({X}, {Y}, {Z})";
        }
    }
}
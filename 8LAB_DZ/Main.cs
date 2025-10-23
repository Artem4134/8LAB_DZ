//using System;
//using MyApp.Models;

//class Main
//{
//    static void Main()
//    {
//        User user = new User
//        {
//            Name = "Артём",
//            Email = "artem.ponomarencko2018@yandex.ru",
//            IsActive = true
//        };

//        Console.WriteLine($"Name: {user.Name}");
//        Console.WriteLine($"Email: {user.Email}");
//        Console.WriteLine($"IsActive: {user.IsActive}");

//        Car car1 = new Car("Lada", "Priora", 2017, 136000);
//        Car car2 = new Car("Toyota", "Mark2", 2021, 30000);
//        car1.PrintInfo();
//        Console.WriteLine("________________");
//        car2.PrintInfo();
//        Console.ReadLine();

//        global::System.Console.WriteLine("Hello World!");

//        Point position = new Point(10, 10);
//        Rectangle rectangle = new Rectangle(20, 15, position);

//        Point point1 = new Point(15, 15);
//        Point point2 = new Point(5, 5);
//        Point point3 = new Point(25, 20);

//        Console.WriteLine($"Прямоугольник: позиция ({rectangle.Position.X},{rectangle.Position.Y}), ширина {rectangle.Width}, высота {rectangle.Height}");
//        Console.WriteLine($"Площадь: {rectangle.CalculateArea()}");
//        Console.WriteLine($"Периметр: {rectangle.CalculatePerimeter()}");
//        Console.WriteLine();

//        Console.WriteLine($"Точка ({point1.X},{point1.Y}) внутри прямоугольника: {rectangle.ContainsPoint(point1)}");
//        Console.WriteLine($"Точка ({point2.X},{point2.Y}) внутри прямоугольника: {rectangle.ContainsPoint(point2)}");
//        Console.WriteLine($"Точка ({point3.X},{point3.Y}) внутри прямоугольника: {rectangle.ContainsPoint(point3)}");
//    }
//}

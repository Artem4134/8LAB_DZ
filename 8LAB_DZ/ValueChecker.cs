//using System;

//internal class ValueChecker
//{
//    public void CheckType(object input)
//    {
//        if (input == null)
//        {
//            Console.WriteLine("Ссылочный тип: null");
//            return;
//        }

//        if (input is int || input is float || input is double || input is decimal ||
//            input is byte || input is char || input is short || input is ushort ||
//            input is long || input is bool)
//        {
//            Console.WriteLine($"Значимый тип ({input.GetType().Name})");
//        }
//        else if (input.GetType() == typeof(string))
//        {
//            Console.WriteLine($"Ссылочный тип ({input.GetType().Name})");
//        }
//    }
//}


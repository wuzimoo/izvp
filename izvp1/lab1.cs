// using System;
// using System.Collections.Generic;
//
// struct Car
// {
//     public string Brand;
//     public string Model;
//     public int Year;
//
//     public Car(string brand, string model, int year)
//     {
//         Brand = brand;
//         Model = model;
//         Year = year;
//     }
//
//     public void PrintInfo()
//     {
//         Console.WriteLine($"{Brand} {Model}, {Year} р.");
//     }
// }
//
// class Program
// {
//     static void Main()
//     {
//         // Створюємо список автомобілів
//         List<Car> cars = new List<Car>();
//
//         // Додаємо автомобілі до списку
//         cars.Add(new Car("Toyota", "Camry", 2020));
//         cars.Add(new Car("BMW", "X5", 2018));
//         cars.Add(new Car("Tesla", "Model 3", 2023));
//
//         // Виводимо інформацію про всі авто
//         Console.WriteLine("Список автомобілів:");
//         foreach (var car in cars)
//         {
//             car.PrintInfo();
//         }
//
//         // Приклад взаємодії з користувачем (опціонально)
//         Console.WriteLine("\nДодайте своє авто:");
//         Console.Write("Марка: ");
//         string brand = Console.ReadLine();
//         Console.Write("Модель: ");
//         string model = Console.ReadLine();
//         Console.Write("Рік випуску: ");
//         int year = int.Parse(Console.ReadLine());
//
//         cars.Add(new Car(brand, model, year));
//
//         Console.WriteLine("\nОновлений список автомобілів:");
//         foreach (var car in cars)
//         {
//             car.PrintInfo();
//         }
//     }
// }
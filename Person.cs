using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    internal class Person
    {
        //обявляем поля класса
        /*public string? fio { get; set; }
        public string? Addres { get; set; }
        public int age { get; set; }
        public string? schoolClass { get; set; }
        public Student(string fio, string Addres, int age, string schoolClass) //создадим конструктор
        {
            this.fio = fio;
            this.Addres = Addres;
            this.age = age;
            this.schoolClass = schoolClass;
        }*/

        public string? Fio { get; set; }
        public string? Addres { get; set; }
        public int Age { get; set; }
        public int AccessLevelId { get; set; }

        //public void CreatePerson()//метод вывода ученика
        //{
        //    Console.WriteLine("Введите фио пользоввателя: ");
        //    Fio = Console.ReadLine();
        //    Console.WriteLine("Введите адрес пользоввателя: ");
        //    Addres = Console.ReadLine();
        //    //проверка что введён корректный возраст
        //    while (true)
        //    {
        //        Console.WriteLine("Введите возраст пользоввателя: ");
        //        if (int.TryParse(Console.ReadLine(), out int ageValue))
        //        {
        //            Age = ageValue;
        //            break;
        //        }
        //        Console.WriteLine("Ошибка! Введите число.");
        //    }

            //Console.WriteLine("Введите уровень доступа (подсказка с уровнями доступа ниже): ");
            //Access access = new Access();
            //nameAccessLevel = Console.ReadLine();
            //Console.Clear();

        //}

        public void PrintPerson()//метод вывода ученика
        {
           // Console.WriteLine($"Указан пользователь:\r\n Пользователь {Fio}\r\n Адрес - {Addres}\r\n Уровень доступа {nameAccessLevel} ");
        }

        

    }
}

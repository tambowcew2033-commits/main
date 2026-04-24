using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static School.ConsoleHelper;

namespace School
{

    internal class Access
    {
        public string? NameAccess { get; set; } = string.Empty;

        public string? AccessLevel { get; set; } = string.Empty;

        public int AccessLevelId { get; }

        public Access()
        {
            DBconnect dBconnect = new DBconnect();
            dBconnect.GetAccessLevel();
        }
        public Access(string nameAccess)
        {
            NameAccess = nameAccess;
            DBconnect dBconnect = new DBconnect();
            AccessLevelId = dBconnect.GetAccessLevel(NameAccess);
        }



        public void CreateAccessLevel()
        {
            Console.Clear();
            Console.WriteLine($"Создание уровня доступа{lineWithNewlines}доступные уровни доступа ниже");

            DBconnect dBconnect = new DBconnect();
            dBconnect.GetAccessLevel();

            Console.WriteLine($"Укажите наименование уровня доступа{lineWithNewlines}");
            NameAccess = Console.ReadLine();
            if (string.IsNullOrEmpty(NameAccess))
            {
                Console.WriteLine("Роль доступа не может быть пустой");
            }

            Console.WriteLine("Укажите AccessLevel (системное именование)");
            AccessLevel = Console.ReadLine();
            if (string.IsNullOrEmpty(AccessLevel))
            {
                Console.WriteLine("AccessLevel не может быть не указан");
            }

            Console.WriteLine($"Указан новый уровень доступа - Наименование:{NameAccess}, AccessLevel:{AccessLevel}");
            Console.WriteLine("Сохраняем его? (укажите y(yes) или n(no))");



        }

    }
}

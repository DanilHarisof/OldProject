using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace Задание_1
{
    internal class Data
    {
        public string[] Name { get; init; } = { "Чухан", "Иванович" };
        public string LastName { get; set; } = "Отсутствует";
        public int Birthyear
        {
            get => field;
            set
            {
                if (Birthyear >= 2011 && Birthyear <= DateTime.Now.Year)
                    field = value;
                else
                    Console.WriteLine("Неправильная дата!");
            }
        }

        private string mail = "123@nail.ru";
        public string Mail
        { 
            get => Mail;
            set
            {
                if (Mail.EndsWith("@mail.ru") || Mail.EndsWith("@google.com") || Mail.EndsWith("@yandex.ru"))
                    this.mail = Mail;
            }
        }

        public int age { get => DateTime.Now.Year - Birthyear; }

        private double Rate { get => Marks.Average(); set; }


        public void Info ()
        {
            Console.WriteLine($"\nИмя: {Name[0]} \nФамилия: {Name[1]} \nОтчество: {LastName} \nГод рождения: {Birthyear} " +
                              $"\nПочта: {Mail} \nВозраст: {age} \nСредний бал: {Rate}\n");
        }

        private List<int> Marks { get; set; }
        public void MarksAdd(int mark)
        {
            if (mark >= 1 && mark <= 5)
            {
                Marks.Append(mark);
            }
            else
            {
                Console.WriteLine("Неправильная оценка!");
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Задание_1
{
    internal class Data
    {
        public string[] Name { get; init } = new string[] { "Чухан", "Иванович" };
        public string LastName { get; set; } = "Отсутствует";
        public int Birthyear
        { 
            get
            {
                return Birthyear;
            }
        }
        public string Mail
        { 
            get
            {
                return Mail;
            }
            set
            {
                if (mail.EndsWith("@mail.ru") || mail.EndsWith("@google.com") || mail.EndsWith("@yandex.ru"))
                    Mail = mail;
            }
        }

    }
}

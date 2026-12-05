using System;
using System.Collections.Generic;
using System.Text;

namespace ListSheet.MyData
{
    
    public static class UserDataContent
    {
        public static List<User> users = new List<User>()
        {
            new User(){FIO = "Иванов Иван Иванович", Age = 45, DayOfBirth = new DateTime(1981,06,06), Role = Role.Директор},
            new User(){FIO = "Семенов Семен Семенович", Age = 25, DayOfBirth = new DateTime(2001,04,03), Role = Role.Менеджер},
            new User(){FIO = "Дмитриев Дмитрий Дмитриевич", Age = 57, DayOfBirth = new DateTime(1999,05,01), Role = Role.Риелтор},
            new User(){FIO = "Дунаев Леонид Дмитриевич", Age = 48, DayOfBirth = new DateTime(1978,02,01), Role = Role.Риелтор},
            new User(){FIO = "Максимов Максим Максимович", Age = 37, DayOfBirth = new DateTime(1989,12,17), Role = Role.Менеджер}
        };

        public static void Add(User newUser)
        {
            users.Add(newUser);
        }

        public static List<User> GetUser()
        {
            return users;
        }
    }
}

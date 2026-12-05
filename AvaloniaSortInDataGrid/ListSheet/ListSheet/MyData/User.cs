using System;
using System.Collections.Generic;
using System.Text;

namespace ListSheet.MyData
{
    public class User
    {
        static int generateId = 0;
        public int Id { get; private set; }
        public string FIO {  get; set; }
        public required DateTime DayOfBirth { get; init; }
        public int Age { get; set; }
        public Role Role { get; set; }

        public User() 
        {
            generateId++;
            this.Id = generateId;
        }
        
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace праткика_11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Dictionary <string, string> transletor = new Dictionary<string, string>()
            {
                { "I", "Я" }, {"the", "этот/тот"}, {"be", "быть"},{"and", "и"},{"of", "из"},{"to", "к"},{"in", "в"},{"have", "иметь"},
                {"it", "оно"},{"you", "ты/вы"},{"he", "он"},{"for", "для"},{"with", "с"},{"on", "на"},{"do", "делать"},{"say", "говорить"},
                {"this", "этот"},{"they", "они"},{"at", "на/в"},{"but", "но"},{"we", "мы"},{"from", "от/из"},{"not", "не"},{"by", "к"},
                {"she", "она"},{"or", "или"},{"as", "как"},{"what", "что"},{"go", "идти"},{"their", "их"},{"can", "мочь"},{"who", "кто"},
                {"get", "получать"},{"if", "если"}
            };

            while (true)
            {
                Console.WriteLine("\nВВЕДИТЕ СЛОВОВ ДЛЯ ПЕРЕВОДА:");
                string word = Console.ReadLine();
                if (transletor.ContainsKey(word))
                {
                    Console.WriteLine($"ПЕРЕВОД: '{transletor[word]}'");
                }
                else
                {
                    Console.WriteLine("ПЕРЕВОД НЕДОСТУПЕН!");
                }
            }
        }
    }
}

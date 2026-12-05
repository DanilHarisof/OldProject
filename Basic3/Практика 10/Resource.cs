using System;
using System.Collections.Generic;
using System.Text;

namespace Практика_10
{
    internal struct Resource
    {
        public enum ResourceType       //?????
        {
            Energy,
            Fuel,
            Food,
        }

        int Count { get; set; }

        void Show(ResourceType resource)
        {
            Console.WriteLine($"Количесвто единиц {resource}: {Count}");
        }
    }
}

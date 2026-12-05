using System;
using System.Collections.Generic;
using System.Text;

namespace Практика_10
{
    internal interface IActive
    {
        (double result, Resource resourceUsed) DoAction(ActivityLevel level);
    }
}

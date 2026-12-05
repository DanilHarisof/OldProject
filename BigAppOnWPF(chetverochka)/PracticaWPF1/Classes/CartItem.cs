using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PracticaWPF1.Classes
{
    public class CartItem
    {
        public Tovars Tovar { get; set; }
        public int Quantity { get; set; }
        public string DisplayText => $"{Tovar.Name_tovar}\tx{Quantity} = {(Tovar.Cost * Quantity).ToString()}";
    }
}

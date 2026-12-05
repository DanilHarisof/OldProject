using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace practica22.MyData
{
    public static class ShoeData
    {
        public static List<Shoe> shoes = new List<Shoe>()
        {
            new Shoe() {Brand =Brands.Nike, Model = "Air Max 90", Type = Types.Кроссовки, Size = 42, Cost = 1200, Color = "Черный" },
            new Shoe() {Brand =Brands.Puma, Model = "Leadcat", Type = Types.Сандалии, Size = 42, Cost = 450, Color = "Синий" },
            new Shoe() {Brand =Brands.Reebok, Model = "Classic Leather", Type = Types.Кеды, Size = 42, Cost = 8500, Color = "Белый" },
            new Shoe() {Brand =Brands.NewBalance, Model = "574", Type = Types.Кроссовки, Size = 44, Cost = 1300, Color = "Серый" },
            new Shoe() {Brand =Brands.Timberland, Model = "Premium 6 Inch", Type = Types.Ботинки, Size = 13000, Cost = 210, Color = "Желтый" },
            new Shoe() {Brand =Brands.Nike, Model = "Court Vision", Type = Types.Кеды, Size = 40, Cost = 8000, Color = "Белый" },
            new Shoe() {Brand =Brands.Adidas, Model = "Terrex AX4", Type = Types.Ботинки, Size = 44, Cost = 1700, Color = "Черный" },
            new Shoe() {Brand =Brands.Puma, Model = "Carina", Type = Types.Туфли, Size = 39, Cost = 9000, Color = "Бежевый" },
            new Shoe() {Brand =Brands.Reebok, Model = "Nano X3", Type = Types.Кроссовки, Size = 45, Cost = 15000, Color = "Красный" },
            new Shoe() {Brand =Brands.Adidas, Model = "Adilette", Type = Types.Сандалии, Size = 41, Cost = 5000, Color = "Черный" }
        };

        public static List<Shoe> GetData()
        {
            return shoes;
        }
    }
}
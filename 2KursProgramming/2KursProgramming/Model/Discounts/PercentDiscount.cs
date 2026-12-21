using _2KursProgramming.Model.Enums;
using _2KursProgramming.Services;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace _2KursProgramming.Model.Discounts
{
    public class PercentDiscount: IDiscount
    {
        private uint _procent = 1;
        private Category _discountcategory;
        public uint Procent
        {
            get { return _procent; }
            private set
            {
                _procent = value;
            }
        }
        public Category DiscountCategory
        {
            get { return _discountcategory; }
            set { _discountcategory = value; }
        }
        public string Info
        {
            get { return $"Процентная «{DiscountCategory}» - {Procent}%"; }
        }
        public double Calculate(List<Item> items)
        {
            double DiscountPrice = 0;
            foreach (Item item in items)
            {
                if (item.Category == DiscountCategory)
                    DiscountPrice += item.Cost;
            }
            return DiscountPrice*Procent*0.01;
        }
        public double Apply(List<Item> items)
        {
            double DiscountPrice = 0;
            double OverPrice = 0;
            foreach (Item item in items)
            {
                if (item.Category == DiscountCategory)
                    DiscountPrice += item.Cost;
                else
                    OverPrice += item.Cost;
            }
            DiscountPrice = DiscountPrice * Procent * 0.01;
            return OverPrice+DiscountPrice;
        }
        public void Update(List<Item> items)
        {
            double OverPrice = 0;
            foreach (Item item in items)
            {
                if (item.Category == DiscountCategory)
                    OverPrice += item.Cost;
            }
            if (OverPrice >= 9000)
            {
                Procent = 10;
            }
            else if (OverPrice >= 1000)
            {
                Procent = (uint)Math.Floor(OverPrice / 1000) + 1;
            }
        }
    }
}

using _2KursProgramming.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace _2KursProgramming.Model.Discounts
{
    public class PointsDiscount: IDiscount
    {
        private uint _points;
        public uint Points
        {
            get { return _points; }
            private set
            {
                _points = value;
            }
        }
        public string Info
        {
            get { return $"Накопительная - {Points} баллов"; }
        }
        public double Calculate(List<Item> items)
        {
            double OverPrice = 0;
            double discount = 0;
            foreach (Item item in items)
            {
                OverPrice += item.Cost;
            }
            if (Points > OverPrice * 0.3)
            {
                discount = OverPrice * 0.3;
            }
            else
            {
                discount = Points;
            }
            return discount;
        }
        public double Apply(List<Item> items)
        {
            double OverPrice = 0;
            double discount = Calculate(items);
            foreach (Item item in items)
            {
                OverPrice += item.Cost;
            }
            Points -= (uint)Math.Ceiling(discount);
            return OverPrice - discount;
        }
        public void Update(List<Item> items)
        {
            double OverPrice = 0;
            double discount = Calculate(items);
            foreach (Item item in items)
            {
                OverPrice += item.Cost;
            }
            Points += (uint)Math.Ceiling(OverPrice * 0.1);
        }
    }
}

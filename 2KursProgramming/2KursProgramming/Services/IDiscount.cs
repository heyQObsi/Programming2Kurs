using System;
using System.Collections.Generic;
using System.Text;
using _2KursProgramming.Model;

namespace _2KursProgramming.Services
{
    public interface IDiscount
    {
        string Info { get; }
        double Calculate(List<Item> items);
        double Apply(List<Item> items);
        void Update(List<Item> items);
    }
}

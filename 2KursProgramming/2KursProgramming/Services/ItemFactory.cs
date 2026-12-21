using _2KursProgramming.Model.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace _2KursProgramming.Services
{
    internal class ItemFactory
    {
        /// <summary>
        /// Создаёт случайный товар на основе переданного массива строк
        /// </summary>
        /// <param name="lines">Массив строк, содержащий наименования и описания товаров</param>
        /// <returns>Кортеж, содержащий наименование, описание, стоимость и категорию случайного товара</returns>
        public static (string FactoryItemName, string FactoryInfo, double FactoryCost, Category category) RandomItem(string[] lines)
        {
            // Создаём генератор случайных чисел
            Random rand = new Random();
            // Определяем случайный индекс строки в массиве
            int Rand1 = rand.Next(lines.Length);
            // Генерируем случайную стоимость товара в диапазоне от 0 до 99999
            double Rand2 = rand.Next(100000);
            // Выбираем случайную категорию товара
            Category Rand3 = (Category)rand.Next(7);
            // Получаем наименование и описание товара в зависимости от чётности выбранного индекса
            if (Rand1 % 2 == 0)
            {
                return (lines[Rand1], lines[Rand1 + 1], Rand2, Rand3);
            }
            else
            {
                return (lines[Rand1 - 1], lines[Rand1], Rand2, Rand3);
            }
        }
    }
}

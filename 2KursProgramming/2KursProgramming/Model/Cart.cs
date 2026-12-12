using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace _2KursProgramming.Model
{
    public class Cart
    {
        /// <summary>
        /// Поле для хранения количества товаров в корзине.
        /// </summary>
        private int _amount = 0;
        /// <summary>
        /// Список товаров, добавленных в корзину.
        /// </summary>
        private List<Item> _cartitems = [];
        /// <summary>
        /// Возвращает общую стоимость всех товаров в корзине.
        /// Вычисляет сумму стоимостей товаров при каждом обращении к свойству.
        /// </summary>
        public double Amount
        {
            get
            {
                double x = 0;
                // Проверка наличия списка товаров.
                if (_cartitems != null)
                {
                    // Суммирование стоимости каждого товара в корзине.
                    foreach (Item item in _cartitems)
                    {
                        x += item.Cost;
                    }
                    return x;
                }
                else
                {
                    // Возвращение нулевой стоимости, если список товаров отсутствует.
                    return 0.0;
                }
            }
        }
        /// <summary>
        /// Предоставляет доступ к списку товаров в корзине.
        /// Позволяет получить или заменить весь список.
        /// </summary>
        public List<Item> CartItems
        {
            get { return _cartitems; }
            set
            {
                _cartitems = value;
            }
        }
        /// <summary>
        /// Создаёт пустую корзину покупателя.
        /// </summary>
        public Cart()
        {

        }
    }
}

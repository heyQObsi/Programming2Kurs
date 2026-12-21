using _2KursProgramming.Model.Enums;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace _2KursProgramming.Model.Orders
{
    class PriorityOrder : Order
    {
        /// <summary>
        /// Возвращает или задаёт дату доставки приоритетного заказа.
        /// </summary>
        public DateTime DeliveryDate { get; set; }
        /// <summary>
        /// Возвращает или задаёт временной интервал доставки приоритетного заказа.
        /// </summary>
        public string DeliveryTime { get; set; }
        /// <summary>
        /// Создаёт приоритетный заказ на основе указанного адреса доставки и списка товаров.
        /// Использует конструктор базового класса для инициализации основных данных заказа.
        /// </summary>
        /// <param name="address">Адрес доставки заказа.</param>
        /// <param name="items">Список товаров, входящих в заказ.</param>
        public PriorityOrder(Address address, List<Item> items, double totalcolumn) : base(address, items, totalcolumn)
        {
            // Установка адреса доставки и копирование списка товаров.
            OrderAddress = address;
            OrderItemList = new List<Item>(items);
            // Установка начального статуса приоритетного заказа.
            OrderStatus = OrderStatus.New;
            TotalColumnCost = totalcolumn;
            // Расчёт общей стоимости заказа путём суммирования стоимости всех товаров.
        }
    }
}

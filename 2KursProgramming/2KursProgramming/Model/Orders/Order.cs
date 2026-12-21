using _2KursProgramming.Model.Enums;
using _2KursProgramming.Services;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace _2KursProgramming.Model.Orders
{
    public class Order
    {
        /// <summary>
        /// Уникальный идентификатор заказа. Доступен для чтения в производных классах.
        /// </summary>
        protected readonly int _id = 0;
        /// <summary>
        /// Дата и время создания заказа. Доступны для чтения в производных классах.
        /// </summary>
        protected readonly string _data = "";
        /// <summary>
        /// Текущий статус заказа.
        /// </summary>
        private OrderStatus _orderStatus;
        /// <summary>
        /// Адрес доставки заказа.
        /// </summary>
        private Address _address;
        /// <summary>
        /// Список товаров, входящих в заказ.
        /// </summary>
        private List<Item> _itemlist = [];
        /// <summary>
        /// Общая стоимость всех товаров в заказе.
        /// </summary>
        private double _totalycost = 0;
        private double _total = 0;
        /// <summary>
        /// Возвращает уникальный идентификатор заказа.
        /// </summary>
        public int OrderId { get { return _id; }}
        /// <summary>
        /// Возвращает дату и время создания заказа.
        /// </summary>
        public string OrderData { get { return _data; }}
        /// <summary>
        /// Возвращает или задаёт текущий статус заказа.
        /// </summary>
        public OrderStatus OrderStatus { get { return _orderStatus; } set { _orderStatus = value; } }
        /// <summary>
        /// Возвращает или задаёт адрес доставки заказа.
        /// </summary>
        public Address OrderAddress { get { return _address; } set { _address = value; } }
        /// <summary>
        /// Возвращает или задаёт список товаров, входящих в заказ.
        /// </summary>
        public List<Item> OrderItemList { get { return _itemlist; } set { _itemlist = value; } }
        /// <summary>
        /// Возвращает или задаёт общую стоимость заказа.
        /// </summary>
        public double TotalyCost { get { return _totalycost; } set { _totalycost = value; } }
        public double TotalColumnCost { get { return _total; } set { _total = value; } }
        /// <summary>
        /// Создаёт пустой объект заказа.
        /// </summary>
        public Order() { }
        /// <summary>
        /// Создаёт заказ на основе указанного адреса доставки и списка товаров.
        /// Автоматически присваивает заказу идентификатор, фиксирует дату создания,
        /// устанавливает начальный статус и рассчитывает общую стоимость.
        /// </summary>
        /// <param name="address">Адрес доставки заказа.</param>
        /// <param name="items">Список товаров, добавляемых в заказ.</param>
        public Order(Address address, List<Item> items, double totalcolumn)
        {
            // Получение следующего свободного идентификатора заказа.
            _id = IdGenerator.GetNextId();
            // Сохранение текущей даты и времени создания заказа.
            _data = DateTime.Now.ToString();
            // Установка адреса доставки и копирование списка товаров.
            OrderAddress = address;
            // Установка начального статуса заказа.
            OrderItemList = new List<Item>(items);
            OrderStatus = OrderStatus.New;
            TotalColumnCost = totalcolumn;
            // Расчёт общей стоимости заказа путём суммирования стоимости всех товаров.
            foreach (Item item in OrderItemList)
            {
                TotalyCost += item.Cost;
            }
        }
    }
}

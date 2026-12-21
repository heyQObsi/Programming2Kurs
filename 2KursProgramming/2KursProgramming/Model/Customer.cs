using _2KursProgramming.Model.Discounts;
using _2KursProgramming.Model.Orders;
using _2KursProgramming.Services;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace _2KursProgramming.Model
{
    public class Customer
    {
        /// <summary>
        /// Уникальный номер клиента в БД
        /// </summary>
        private readonly int _id;
        /// <summary>
        /// Полное имя клиента
        /// </summary>
        private string _fullname = null;
        /// <summary>
        /// Фактический адрес проживания клиента
        /// </summary>
        private Address? _address;
        /// <summary>
        /// Корзина клиента, содержащая выбранные товары.
        /// </summary>
        private Cart _cart = new Cart();
        /// <summary>
        /// Объект заказа клиента.
        /// </summary>
        private Order _order = new Order();
        /// <summary>
        /// Список заказов, оформленных клиентом.
        /// </summary>
        private List<Order> _cartitems = [];
        /// <summary>
        /// Признак наличия у клиента приоритетного обслуживания.
        /// </summary>
        private bool _ispriorety = false;
        private List<IDiscount> _discounts = [];
        /// <summary>
        /// Возвращает и задаёт полное имя клиента. Длина имени не должна превыщать 200 символов.
        /// </summary>
        public string Fullname
        {
            get { return _fullname; }
            set
            {
                ValueValidator.AssertStringOnLength(value, 200, "Fullname");
                _fullname = value;
            }
        }
        /// <summary>
        /// Возвращает уникальный идентификатор клиента.
        /// </summary>
        public int Id => _id;
        /// <summary>
        /// Возвращает и задёт адрес проживания клиента. Длина адреса не должна превыщать 500 символов.
        /// </summary>
        public Address? Address
        {
            get { return _address; }
            set
            {
                _address = value;
            }
        }
        /// <summary>
        /// Предоставляет доступ к корзине клиента.
        /// Позволяет получить или заменить объект корзины.
        /// </summary>
        public Cart CustomerCart
        {
            get { return _cart; }
            set
            {
                _cart = value;
            }
        }
        /// <summary>
        /// Предоставляет доступ к списку заказов клиента.
        /// Позволяет получить или заменить список заказов.
        /// </summary>
        public List<Order> CartItems
        {
            get { return _cartitems; }
            set
            {
                _cartitems = value;
            }
        }
        /// <summary>
        /// Возвращает или задаёт признак приоритетного обслуживания клиента.
        /// </summary>
        public bool IsPriorety
        {
            get => _ispriorety;
            set => _ispriorety = value;
        }
        public List<IDiscount> Discounts
        {
            get => _discounts;
            set => _discounts = value;
        }
        /// <summary>
        /// Создаёт пустой объект клиента.
        /// </summary>
        public Customer() { }
        /// <summary>
        /// Создаёт экземляр класса <see cref="Customer"/>
        /// </summary>
        /// <param name="fullname">Полное имя клиента</param>
        /// <param name="address">Фактический адрес проживания клиента</param>
        public Customer(string fullname, Address address)
        {
            Fullname = fullname;
            Address = address;
            _id = IdGenerator.GetNextId();
            Discounts.Add(new PointsDiscount());
        }
        /// <summary>
        /// Создаёт клиента с указанными личными данными и списком заказов.
        /// Автоматически присваивает клиенту уникальный идентификатор.
        /// </summary>
        /// <param name="fullname">Полное имя клиента.</param>
        /// <param name="address">Фактический адрес проживания клиента.</param>
        /// <param name="cartitems">Список заказов клиента.</param>
        public Customer(string fullname, Address address, List<Order> cartitems)
        {
            Fullname = fullname;
            Address = address;
            _id = IdGenerator.GetNextId();
            CartItems = cartitems;
            Discounts.Add(new PointsDiscount());
        }
        /// <summary>
        /// Возвращает строковое представление клиента с информацией,
        /// предназначенной для отображения в ListBox.
        /// </summary>
        /// <returns>Строка с данными клиента и его адресом.</returns>
        public override string ToString()
        {
            // Возвращаем строку в том виде, в каком хотим видеть её в Листбоксе
            return $"Приоритет: {_ispriorety} ID: {_id} Имя: {_fullname} Адресс: Индекс: {Address?.Index} Страна:{Address?.Country} Город: {Address?.City} Улица: {Address?.Street} Дом: {Address?.Building} Квартира: {Address?.Apartment}";
        }
    }
}
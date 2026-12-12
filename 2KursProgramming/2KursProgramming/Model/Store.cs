using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace _2KursProgramming.Model
{
    public class Store
    {
        /// <summary>
        /// Список всех товаров магазина.
        /// </summary>
        private BindingList<Item> _items = new();
        /// <summary>
        /// Список всех клиентов магазина.
        /// </summary>
        private BindingList<Customer> _customers = new();
        /// <summary>
        /// Возвращает или задаёт список товаров магазина.
        /// </summary>
        public BindingList<Item> Items
        {
            get { return _items; }
            set { _items = value; }
        }
        /// <summary>
        /// Возвращает или задаёт список клиентов магазина.
        /// </summary>
        public BindingList<Customer> Cutomers
        {
            get { return _customers; }
            set { _customers = value; }
        }
        /// <summary>
        /// Создаёт новое хранилище данных магазина с пустыми списками товаров и клиентов.
        /// </summary>
        public Store() { }
    }
}
